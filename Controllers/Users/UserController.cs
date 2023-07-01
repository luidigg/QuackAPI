using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;

namespace Quack.Controllers
{
    // Classe de manipulação geral de dados de usuários
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly DataContext _context;

        public UserController(DataContext context)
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



        // GET api/user/{id}
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.usuarios.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        // POST api/user/novousuario
        [HttpPost("newUser")]
        public IActionResult CreateUser(Usuario newUser)
        {
            _context.usuarios.Add(newUser);
            _context.SaveChanges();
            return Ok(newUser);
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
