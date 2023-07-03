using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Drawing;
using System.Drawing.Imaging;
using Quack.Authenticate;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;
using Quack.Controllers;
using System.Security.Claims;


namespace Quack.Controllers
{
    // Classe controladora de autenticação do usuário
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly DataContext _context;

        public UserController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("get-user")]
        [Authorize]
        public IActionResult GetUser()
        {
            // Obtém o ID do usuário atualmente autenticado
            int userId = ObterIdUsuarioAtual();

            // Verifica se o usuário existe
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Obtém a imagem de perfil do usuário
            var profilePic = GetProfileImage(user.Id);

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





        [HttpPut("profile-update")]
        [Authorize]
        public IActionResult UpdateProfile(Usuario userData)
        {
            // Busca o Id do usuário autenticado
            int userId = ObterIdUsuarioAtual();

            bool fotoAlter = false;
            if (userData.FotoPerfil != null)
            {
                fotoAlter = true; // Foto de perfil alterada
            }

            // Verifica se o usuário existe no banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            if (fotoAlter == true)
            {
                byte[] compressedPhoto = CompressImage(userData.FotoPerfil);
                user.FotoPerfil = compressedPhoto;
            }

            // Atualiza os dados do perfil do usuário
            user.Nome = userData.Nome;
            user.Email = userData.Email;
            _context.SaveChanges();

            RegistarAtividade(userId, "Atualização de perfil", "O usuário atualizou o registro de suas informações pessoais na plataforma");
            if (fotoAlter == true) { RegistarAtividade(userId, "Atualização de foto de perfil", "O usuário alterou sua foto de perfil"); }

            return Ok("Perfil atualizado com sucesso.");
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
                encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 90L); // Defina a qualidade desejada (0-100)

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

}