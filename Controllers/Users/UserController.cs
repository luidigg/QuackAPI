using Microsoft.AspNetCore.Authorization;
using Quack.Authenticate;
using Microsoft.AspNetCore.Mvc;


namespace Quack.Controllers
{
    // Classe controladora de autenticação do usuário
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly UserServices _services;

        public UserController(DataContext context)
        {
            _context = context;
            _services = new UserServices(context);
        }

        [HttpGet("get-user")]
        [Authorize]
        public IActionResult GetUser()
        {
            // Obtém o ID do usuário atualmente autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o usuário existe
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Obtém a imagem de perfil do usuário
            var profilePic = _services.GetProfileImage(user.Id);

            // Retorna os dados do usuário
            return Ok(new
            {
                user.Nome,
                user.Email,
                FotoPerfil = profilePic,
                user.Torneios
            });
        }



        [HttpPut("change-password")]
        [Authorize]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
        {
            // Obtém o ID do usuário atualmente autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o usuário existe
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Verifica se a senha atual fornecida é válida
            bool validPass = HashTool.ValidateArgon2Hash(request.senhaAtual, user.Senha);
            if (!validPass)
            {
                _services.RegistarAtividade(user.Id, "Falha na atualização de senha", "Tentativa de atualização de senha com senha atual inválida", HttpContext);
                return Unauthorized("Senha atual inválida.");
            }

            // Gera um novo hash de senha para a nova senha fornecida
            string newSalt = HashTool.GerarSalt();
            string novoHashSenha = HashTool.GenerateArgon2Hash(request.novaSenha, newSalt);

            // Atualiza a senha do usuário
            user.Senha = newSalt + novoHashSenha;
            _context.SaveChanges();

            _services.RegistarAtividade(user.Id, "Atualização de Senha", "Senha atualizada com sucesso", HttpContext);

            return Ok("Senha atualizada com sucesso.");
        }





        [HttpPut("profile-update")]
        [Authorize]
        public IActionResult UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            bool fotoAlter = false;
            if (!string.IsNullOrEmpty(request.fotoPerfil) && IsValidBase64String(request.fotoPerfil))
            {
                fotoAlter = true; // Foto de perfil alterada
            }

            // Verifica se o usuário existe no banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            if (fotoAlter)
            {
                user.FotoPerfil = request.fotoPerfil;
            }

            // Atualiza os dados do perfil do usuário
            user.Nome = request.Nome;
            user.Email = request.Email;
            _context.SaveChanges();

            _services.RegistarAtividade(userId, "Atualização de perfil", "O usuário atualizou o registro de suas informações pessoais na plataforma", HttpContext);
            if (fotoAlter)
            {
                _services.RegistarAtividade(userId, "Atualização de foto de perfil", "O usuário alterou sua foto de perfil", HttpContext);
            }


            // Recupera o usuário recém salvo
            int userIDR = _services.ObterIdUsuarioAtual(HttpContext);
            var userA = _context.usuarios.FirstOrDefault(u => u.Id == user.Id);

            // Gera o token do usuário
            var token = TokenService.GerarToken(userA);

            // Adicione o token como um cookie na resposta
            var cookieOptions = new CookieOptions
            {
                // é interessante que a data de expiração do cookie seja inferior à do token
                Expires = DateTime.UtcNow.AddDays(3),
                HttpOnly = true,
                Secure = false
            };

            Response.Cookies.Append("authToken", token, cookieOptions);

            return Ok("Perfil atualizado com sucesso.");
        }





        [HttpPatch("delete-userphoto")]
        [Authorize]
        public IActionResult DeleteProfilePic()
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o usuário existe no banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Verifica se o usuário já não possui uma foto de perfil
            if (string.IsNullOrEmpty(user.FotoPerfil))
            {
                return BadRequest("O usuário não possui uma foto de perfil.");
            }

            // Remove a foto de perfil do usuário
            user.FotoPerfil = "";
            _context.SaveChanges();

            _services.RegistarAtividade(userId, "Remoção de foto de perfil", "O usuário removeu sua foto de perfil", HttpContext);

            return Ok("Foto de perfil removida com sucesso.");
        }




        // api/users/delete-user
        [HttpDelete("delete-user")]
        [Authorize]
        public IActionResult DeleteUser()
        {
            var userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o usuário existe no banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Excluir as equipes associadas aos torneios do usuário
            var torneiosDoUsuario = _context.torneios.Where(t => t.UsuarioId == userId);
            var torneiosIds = torneiosDoUsuario.Select(t => t.Id).ToList();

            foreach (var torneioId in torneiosIds)
            {
                var equipesDoTorneio = _context.equipes.Where(e => e.Chave.TorneioId == torneioId);
                _context.equipes.RemoveRange(equipesDoTorneio);

                var chavesDoTorneio = _context.chaves.Where(c => c.TorneioId == torneioId);
                _context.chaves.RemoveRange(chavesDoTorneio);
            }

            // Excluir os torneios do usuário
            _context.torneios.RemoveRange(torneiosDoUsuario);

            // Excluir os registros de atividade do usuário
            var registrosAtividade = _context.registroatividade.Where(r => r.UsuarioId == userId);
            if (registrosAtividade.Any())
            {
                _context.registroatividade.RemoveRange(registrosAtividade);
                _context.SaveChanges();
            }

            _context.usuarios.Remove(user);
            _context.SaveChanges();

            // Remove o cookie com o token no lado do cliente
            Response.Cookies.Delete(CookieTokenName.title);

            return Ok("Usuário deletado com sucesso");
        }



        private bool IsValidBase64String(string base64String)
        {
            try
            {
                Convert.FromBase64String(base64String);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

    }

}