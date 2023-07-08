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