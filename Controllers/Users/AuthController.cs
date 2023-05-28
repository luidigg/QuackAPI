using System;
using System.Linq;
using System.Collections.Generic;
using Authenticate;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;

namespace Quack.Controllers
{
    // Classe controladora de autenticação do usuário
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly DataContext _context;

        public AuthenticationController(DataContext context)
        {
            _context = context;
        }

        // POST api/authentication/register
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
            user.Senha = HashTool.GenerateArgon2Hash(password);

            // Salve o novo usuário no banco de dados
            _context.usuarios.Add(user);
            _context.SaveChanges();

            return Ok("Registro concluído com sucesso.");
        }

/*        // POST api/authentication/login
        [HttpPost("login")]
        public IActionResult Login(string email, string senha)
        {
            // Verifique se o email é válido
            var user = _context.usuarios.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return Unauthorized("Credenciais inválidas.");
            }

            // Verifica se os hashes de senha batem
            HashTool.ValidateArgon2Hash(senha,)




            // Realize a lógica de autenticação, como gerar um token de acesso ou criar uma sessão

            return Ok("Login bem-sucedido.");
        }*/ AJUSTAR

        // POST api/authentication/logout
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // Realize a lógica de logout, como invalidar o token de acesso ou encerrar a sessão

            return Ok("Logout bem-sucedido.");
        }
    }
}