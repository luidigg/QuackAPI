using System;
using System.Linq;
using System.Collections.Generic;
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

        // GET api/user
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.usuarios.ToList();
            return Ok(users);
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

        // POST api/user
        [HttpPost]
        public IActionResult CreateUser(Usuario user)
        {
            _context.usuarios.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }

        // PUT api/user/{id}
        [HttpPut("{id}")]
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
        public IActionResult DeleteUser(int id)
        {
            var user = _context.usuarios.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.usuarios.Remove(user);
            _context.SaveChanges();
            return Ok();
        }
    }
}