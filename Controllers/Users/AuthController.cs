using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Drawing;
using System.Drawing.Imaging;
using Quack.Authenticate;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;
using System.Security.Claims;


namespace Quack.Controllers
{
    // Classe controladora de autenticação do usuário
    [ApiController]
    [Route("api/account")]
    public class AuthenticationController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly UserServices _services;

        public AuthenticationController(DataContext context)
        {
            _context = context;
            _services = new UserServices(context);
        }


        [HttpPost("register")]
        public IActionResult Register(Usuario user)
        {
            // Verifique se o e-mail já está registrado
            var existingUser = _context.usuarios.FirstOrDefault(u => u.Email == user.Email);
            if (existingUser != null)
            {
                return BadRequest("O e-mail já está registrado.");
            }

            string password = user.Senha;
            string salt = HashTool.GerarSalt();

            // Gera o hash da senha
            string hash = HashTool.GenerateArgon2Hash(password, salt);

            // Concatena o hash com o salt > formato = [SALT_HASH]
            user.Senha = salt + hash;

            // Salve o novo usuário no banco de dados
            _context.usuarios.Add(user);
            _context.SaveChanges();
            _services.RegistarAtividade(user.Id, "Novo usuário", "Um novo usuário da plataforma foi registrado", HttpContext);

            // Recupera o usuário recém salvo
            var userA = _context.usuarios.FirstOrDefault(u => u.Email == user.Email);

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

            var response = new
            {
                Message = "Registro concluído com sucesso.",
                user.Nome,
                user.Email,
                user.FotoPerfil
            };

            return Ok(response);
        }





        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            string email = request.email;
            string senha = request.senha;

            // Verifique se o email é válido
            var user = _context.usuarios.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Verifica se a senha é válida
            bool validPass = HashTool.ValidateArgon2Hash(senha, user.Senha);
            if (validPass == false)
            {
                _services.RegistarAtividade(user.Id, "Falha de Login", "Tentativa de login com credenciais inválidas", HttpContext);
                return Unauthorized("Senha inválida.");
            }

            // Se tudo estiver correto, gera o token, carrega a imagem e faz login
            var token = TokenService.GerarToken(user);
            var profilePic = _services.GetProfileImage(user.Id);

            // Adicione o token como um cookie na resposta
            var cookieOptions = new CookieOptions
            {
                // é interessante que a data de expiração do cookie seja inferior à do token
                Expires = DateTime.UtcNow.AddDays(3),
                HttpOnly = true,
                Secure = false //usar true só se tiver HTTPS
            };

            Response.Cookies.Append(CookieTokenName.title, token, cookieOptions);

            _services.RegistarAtividade(user.Id, "Login", "Login efetuado com sucesso", HttpContext);

            return Ok(new
            {
                user.Nome,
                user.Email,
                FotoPerfil = profilePic,
                user.Torneios,
            });

        }





        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            // Obtem o ID do usuário atualmente logado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);
            if (userId != 0)
                _services.RegistarAtividade(userId, "Logout", "Logout realizado pelo usuário", HttpContext);
            else
                _services.RegistarAtividade(14, "Logout-Error", "Erro ao identificar o id do usuário que fez logout", HttpContext);

            // Remove o cookie com o token no lado do cliente
            Response.Cookies.Delete(CookieTokenName.title);

            return Ok("Logout bem-sucedido.");
        }


/*
        // Método para obter a imagem de perfil do usuário
        public byte[]? GetProfileImage(int userId)
        {
            // Lógica para recuperar a imagem de perfil do usuário do banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return null;
            }

            using (var imageStream = new MemoryStream(user.FotoPerfil))
            {
                if (imageStream.Length == 0)
                {
                    return null;
                }

                try
                {
                    var image = Image.FromStream(imageStream);
                    using (var outputStream = new MemoryStream())
                    {
                        image.Save(outputStream, ImageFormat.Jpeg);
                        return outputStream.ToArray();
                    }
                }
                catch (ArgumentException)
                {
                    return null; // A imagem não pôde ser criada a partir do fluxo de memória
                }
            }
        }


        // Método para o registro de logs
        private void RegistarAtividade(int usuarioId, string tipoEvento, string descricao)
        {
            RegistroAtividade log = new RegistroAtividade
            {
                DataHora = DateTime.Now,
                UsuarioId = usuarioId,
                TipoEvento = tipoEvento,
                Descricao = descricao,
                IPCliente = ObterIpCliente()
            };

            _context.registroatividade.Add(log);
            _context.SaveChanges();
        }

        // Método para obter o IP do cliente
        private string ObterIpCliente()
        {
            string? ip = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (string.IsNullOrEmpty(ip))
            {
                ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            }

            return ip ?? "Endereço IP desconhecido";
        }

        // Método para obter o ID do usuário atualmente logado
        public int ObterIdUsuarioAtual()
        {
            // Verifique se o usuário está autenticado
            if (User.Identity.IsAuthenticated)
            {
                //Obtenha o ID do usuário a partir das informações do token de autenticação
                var userIdClaim = User.FindFirst("id");
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId;
                }
            }
            // Caso não seja possível obter o ID do usuário atualmente logado, retorna um valor padrão
            return 0;
        }*/
    }

    // Classe que recebe os parâmetros para o método de login
    public class LoginRequest
    {
        public string email { get; set; }
        public string senha { get; set; }
    }

    // Classe que recebe os parâmetros para o método de troca de senha
    public class ChangePasswordRequest
    {
        public string senhaAtual { get; set; }
        public string novaSenha { get; set; }
    }

    // Classe que recebe os parâmetros para o método de atualização de perfil
    public class UpdateProfileRequest
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string fotoPerfil { get; set; } // foto em base64
    }

    // Classe exclusiva para o armazenamento do nome do cookie de token
    public class CookieTokenName
    {
        public const string title = "authToken";
    }

}