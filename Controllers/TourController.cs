/*using Microsoft.AspNetCore.Authorization;
using Quack.Authenticate;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;

namespace Quack.Controllers
{
    // Classe controladora de torneios
    [ApiController]
    [Route("api/tournament")]
    public class TournamentController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly UserServices _services;

        public TournamentController(DataContext context)
        {
            _context = context;
            _services = new UserServices(context);
        }

        [HttpPost("create-tournament")]
        [Authorize]
        public IActionResult CreateTournament([FromBody] CreateTournamentRequest request)
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Cria uma nova instância do Torneio
            var torneio = new Torneio
            {
                Nome = request.Nome,
                DataInicio = request.DataInicio,
                UsuarioId = userId
            };

            // Adiciona o torneio ao contexto e salva no banco de dados
            _context.torneios.Add(torneio);
            _context.SaveChanges();

            _services.RegistarAtividade(userId, "Torneio", "O usuário criou um torneio na plataforma", HttpContext);

            return Ok("Torneio criado com sucesso");
        }


        [HttpDelete("delete/{id}")]
        [Authorize]
        public IActionResult DeleteTournament(int id)
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o torneio existe e pertence ao usuário
            var torneio = _context.torneios.FirstOrDefault(t => t.Id == id && t.UsuarioId == userId);
            if (torneio == null)
            {
                return NotFound("Torneio não encontrado");
            }

            // Remove o torneio do contexto e salva no banco de dados
            _context.torneios.Remove(torneio);
            _context.SaveChanges();

            return Ok("Torneio excluído com sucesso");
        }

    }

    public class CreateTournamentRequest
    {
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }

    }

}*/