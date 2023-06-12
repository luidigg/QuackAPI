using System;
using System.Linq;
using System.Collections.Generic;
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

        [HttpPost("register")]
        [Route("auth/register")]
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
            return Ok("Registro concluído com sucesso.");
        }

        [HttpPost("login")]
        [Route("auth/login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            string email = request.email;
            string senha = request.senha;

            // Verifique se o email é válido
            var user = _context.usuarios.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return NotFound("Usuário não encontrado...");
            }

            // Verifica se a senha é válida
            bool validPass = HashTool.ValidateArgon2Hash(senha, user.Senha);
            if (validPass == false)
            {
                RegistarAtividade(user.Id, "Falha de Login", "Tentativa de login com credenciais inválidas");
                return Unauthorized("Credenciais inválidas.");
            }

            // Se tudo estiver correto, gera o token e faz login
            var token = TokenService.GerarToken(user);
            user.Senha = "";

            RegistarAtividade(user.Id, "Login", "Login efetuado com sucesso");

            return Ok(new
            {
                user.Nome,
                user.Email,
                user.FotoPerfil,
                user.Torneios,
                
                token = token,
            });

        }

        [HttpPost("logout")]
        [Route("auth/logout")]
        public IActionResult Logout()
        {
            // Realize a lógica de logout, como invalidar o token de acesso ou encerrar a sessão

            // Obtenha o ID do usuário atualmente logado
            int userId = ObterIdUsuarioAtual();
            RegistarAtividade(userId, "Logout", "Logout realizado");

            return Ok("Logout bem-sucedido.");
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
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            return ip ?? "Endereço IP desconhecido";
        }

        // Método para obter o ID do usuário atualmente logado
        private int ObterIdUsuarioAtual()
        {
            // Verifique se o usuário está autenticado
            if (User.Identity.IsAuthenticated)
            {
                //Obtenha o ID do usuário a partir das informações do token de autenticação
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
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
}