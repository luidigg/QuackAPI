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

    public class UserServices : ControllerBase
    {
        DataContext _context;

        public UserServices(DataContext context)
        {
            _context = context;
        }

        // Método para compactar uma imagem
        public byte[] CompressImage(byte[] imageData)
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
        public ImageCodecInfo GetEncoderInfo(ImageFormat format)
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
        public string? GetProfileImage(int userId)
        {
            // Lógica para recuperar a imagem de perfil do usuário do banco de dados
            var user = _context.usuarios.FirstOrDefault(u => u.Id == userId);

            if (user == null || user.FotoPerfil.Length < 2)
            {
                return null;
            }

            try
            {
                var profilePhoto = user.FotoPerfil;
                return profilePhoto;
            }
            catch (ArgumentException)
            {
                return null; // A imagem não pôde ser carregada
            }

        }


        // Método para o registro de logs
        public void RegistarAtividade(int usuarioId, string tipoEvento, string descricao, HttpContext httpContext)
        {
            RegistroAtividade log = new RegistroAtividade
            {
                DataHora = DateTime.Now,
                UsuarioId = usuarioId,
                TipoEvento = tipoEvento,
                Descricao = descricao,
                IPCliente = ObterIpCliente(httpContext)
            };

            _context.registroatividade.Add(log);
            _context.SaveChanges();
        }

        // Método para obter o IP do cliente
        public string ObterIpCliente(HttpContext httpContext)
        {
            string? ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (string.IsNullOrEmpty(ip))
            {
                ip = httpContext.Connection.RemoteIpAddress?.ToString();
            }

            return ip ?? "Endereço IP desconhecido";
        }

        // Método para obter o ID do usuário atualmente logado
        public int ObterIdUsuarioAtual(HttpContext httpContext)
        {
            // Verifique se o usuário está autenticado
            if (httpContext.User.Identity.IsAuthenticated)
            {
                //Obtenha o ID do usuário a partir das informações do token de autenticação
                var userIdClaim = httpContext.User.FindFirst("id");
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