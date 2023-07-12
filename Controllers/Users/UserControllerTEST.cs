using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;
using Quack.Authenticate;

namespace Quack.Controllers
{
    // Classe de manipulação geral de dados de usuários
    [ApiController]
    [Route("api/test")]
    public class UserControllerTEST : ControllerBase
    {
        private readonly DataContext _context;

        public UserControllerTEST(DataContext context)
        {
            _context = context;
        }


        [HttpGet("list")]
        public IActionResult GetUsers()
        {
            var users = _context.usuarios.ToList();
            return Ok(users);
        }


        [HttpGet("logs")]
        public IActionResult GetLogs()
        {
            var activity = _context.registroatividade.ToList();
            return Ok(activity);
        }


        [HttpGet("tours")]
        [Authorize]
        public IActionResult GetTour()
        {
            var tour = _context.torneios.ToList();
            return Ok(tour);
        }


        [HttpGet("cookie")]
        public IActionResult GetCookieFree()
        {
            // Verifique se o email é válido
            var user = _context.usuarios.FirstOrDefault(u => u.Email == "dnv2@gmail.com");

            if (user == null)
            {
                return BadRequest("Usuário não encontrado.");
            }

            // Se tudo estiver correto, gera o token
            var token = TokenService.GerarToken(user);

            // Adicione o token como um cookie na resposta
            var cookieOptions = new CookieOptions
            {
                // é interessante que a data de expiração do cookie seja inferior à do token
                Expires = DateTime.UtcNow.AddDays(3),
                HttpOnly = true,
                Secure = false //usar true só se tiver HTTPS
            };

            Response.Cookies.Append(CookieTokenName.title, token, cookieOptions);

            return Ok("O cookie deve ter sido recebido");
        }


        [HttpPut("updateuser/{id}")]
        [Authorize]
        public IActionResult UpdateUser(int id, Usuario updatedUser)
        {
            var user = _context.usuarios.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            // Gera um novo hash de senha para a nova senha fornecida
            string newSalt = HashTool.GerarSalt();
            string novoHashSenha = HashTool.GenerateArgon2Hash(updatedUser.Senha, newSalt);

            // Atualiza a senha do usuário
            user.Senha = newSalt + novoHashSenha;

            // Atualize as propriedades do usuário existente com os valores do updatedUser
            user.Nome = updatedUser.Nome;
            user.Email = updatedUser.Email;
            user.FotoPerfil = updatedUser.FotoPerfil;

            _context.SaveChanges();
            return Ok(user);
        }

    }
}
