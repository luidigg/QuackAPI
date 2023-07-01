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

        public AuthenticationController(DataContext context)
        {
            _context = context;
        }


        [HttpPost("auth/register")]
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
            RegistarAtividade(user.Id, "Novo usuário", "Um novo usuário da plataforma foi registrado");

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





        [HttpPost("auth/login")]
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
                RegistarAtividade(user.Id, "Falha de Login", "Tentativa de login com credenciais inválidas");
                return Unauthorized("Senha inválida.");
            }

            // Se tudo estiver correto, gera o token, carrega a imagem e faz login
            var token = TokenService.GerarToken(user);
            var profilePic = GetProfileImage(user.Id);

            // Adicione o token como um cookie na resposta
            var cookieOptions = new CookieOptions
            {
                // é interessante que a data de expiração do cookie seja inferior à do token
                Expires = DateTime.UtcNow.AddDays(3),
                HttpOnly = true,
                Secure = false //usar true só se tiver HTTPS
            };

            Response.Cookies.Append(CookieTokenName.title, token, cookieOptions);

            RegistarAtividade(user.Id, "Login", "Login efetuado com sucesso");

            return Ok(new
            {
                user.Nome,
                user.Email,
                FotoPerfil = profilePic,
                user.Torneios,
            });

        }





        [HttpPost("auth/logout")]
        [Authorize]
        public IActionResult Logout()
        {
            // Obtem o ID do usuário atualmente logado
            int userId = ObterIdUsuarioAtual();
            if (userId != 0)
                RegistarAtividade(userId, "Logout", "Logout realizado pelo usuário");
            else
                RegistarAtividade(14, "Logout-Error", "Erro ao identificar o id do usuário que fez logout");

            // Remove o cookie com o token no lado do cliente
            Response.Cookies.Delete(CookieTokenName.title);

            return Ok("Logout bem-sucedido.");
        }





        [HttpPut("users/change-password")]
        [Authorize]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
        {
            // Obtém o ID do usuário atualmente autenticado
            int userId = ObterIdUsuarioAtual();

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
                RegistarAtividade(user.Id, "Falha na atualização de senha", "Tentativa de atualização de senha com senha atual inválida");
                return Unauthorized("Senha atual inválida.");
            }

            // Gera um novo hash de senha para a nova senha fornecida
            string newSalt = HashTool.GerarSalt();
            string novoHashSenha = HashTool.GenerateArgon2Hash(request.novaSenha, newSalt);

            // Atualiza a senha do usuário
            user.Senha = novoHashSenha;
            _context.SaveChanges();

            RegistarAtividade(user.Id, "Atualização de Senha", "Senha atualizada com sucesso");

            return Ok("Senha atualizada com sucesso.");
        }





        [HttpPatch("users/profile-update")]
        [Authorize]
        public IActionResult UpdateProfile(Usuario userData)
        {
            // Busca o Id do usuário autenticado
            int userId = ObterIdUsuarioAtual();

            // Verifica se o usuário existe no banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Atualiza os dados do perfil do usuário
            user.Nome = userData.Nome;
            user.Email = userData.Email;
            _context.SaveChanges();

            RegistarAtividade(userId, "Atualização de perfil", "O usuário atualizou o registro de suas informações pessoais na plataforma");

            return Ok("Perfil atualizado com sucesso.");
        }






        [HttpPut("users/profile-pic")]
        [Authorize]
        public IActionResult NewProfileImage([FromBody] byte[] fotoPerfil)
        {
            int userId = ObterIdUsuarioAtual();

            // Verifica se o usuário existe
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            // Compacta a imagem recebida antes de salvá-la no banco de dados
            byte[] compressedImage = CompressImage(fotoPerfil);

            // Atualiza a imagem de perfil do usuário
            user.FotoPerfil = compressedImage;
            _context.SaveChanges();

            RegistarAtividade(userId, "Atualização de foto de perfil", "O usuário alterou sua foto de perfil");

            return Ok("Imagem de perfil atualizada com sucesso.");
        }




        // Método para compactar uma imagem
        private byte[] CompressImage(byte[] imageData)
        {
            using (var imageStream = new MemoryStream(imageData))
            {
                // Carrega a imagem original em um objeto Image
                var originalImage = Image.FromStream(imageStream);

                // Cria um objeto EncoderParameters para definir a qualidade de compactação
                var encoderParams = new EncoderParameters(1);
                encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 85L); // Defina a qualidade desejada (0-100)

                // Obtem o codec JPEG
                var jpegCodec = GetEncoderInfo(ImageFormat.Jpeg);

                // Cria um novo MemoryStream para salvar a imagem compactada
                using (var compressedStream = new MemoryStream())
                {
                    // Salva a imagem compactada no MemoryStream usando o codec JPEG e as configurações definidas
                    originalImage.Save(compressedStream, jpegCodec, encoderParams);

                    // Retorna o array de bytes da imagem compactada
                    return compressedStream.ToArray();
                }
            }
        }

        // Método auxiliar para obter informações do codec de um formato de imagem específico
        private ImageCodecInfo GetEncoderInfo(ImageFormat format)
        {
            var codecs = ImageCodecInfo.GetImageEncoders();
            foreach (var codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }


        // Método para obter a imagem de perfil do usuário
        private byte[]? GetProfileImage(int userId)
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
        private int ObterIdUsuarioAtual()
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
        }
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

    // Classe exclusiva para o armazenamento do nome do cookie de token
    public class CookieTokenName
    {
        public const string title = "authToken";
    }

}