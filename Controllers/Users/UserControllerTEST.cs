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

        // GET api/user/list
        [HttpGet("list")]
        [Authorize]
        public IActionResult GetUsers()
        {
            var users = _context.usuarios.ToList();
            return Ok(users);
        }

        // GET api/user/list
        [HttpGet("logs")]
        public IActionResult GetLogs()
        {
            var activity = _context.registroatividade.ToList();
            return Ok(activity);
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

            return Ok("O cookie deve ter sido recebido hein");
        }

        // GET api/user/list
        [HttpGet("tours")]
        [Authorize]
        public IActionResult GetTour()
        {
            var tour = _context.torneios.ToList();
            return Ok(tour);
        }





        // PUT api/user/{id}
        [HttpPut("{id}")]
        [Authorize]
        public IActionResult UpdateUser(int id, Usuario updatedUser)
        {
            var user = _context.usuarios.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            // Atualize as propriedades do usuário existente com os valores do updatedUser
            user.Nome = updatedUser.Nome;
            user.Email = updatedUser.Email;
            user.Senha = updatedUser.Senha;
            user.FotoPerfil = updatedUser.FotoPerfil;

            _context.SaveChanges();
            return Ok(user);
        }

        // DELETE api/user/{id}
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.usuarios.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            // Excluir os registros de atividade do usuário
            var registrosAtividade = _context.registroatividade.Where(r => r.UsuarioId == id).ToList();
            if (registrosAtividade.Count > 0)
            {
                _context.registroatividade.RemoveRange(registrosAtividade);
                _context.SaveChanges();
            }


            _context.usuarios.Remove(user);
            _context.SaveChanges();
            return Ok("Usuário deletado com sucesso");
        }

    }
}
