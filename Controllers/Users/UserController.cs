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

            return Ok("Perfil atualizado com sucesso.");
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