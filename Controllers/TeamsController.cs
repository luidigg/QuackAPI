using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Quack.Controllers
{
    // Classe controladora de torneios
    [ApiController]
    [Route("api/teams")]
    public class TeamsController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly UserServices _services;

        public TeamsController(DataContext context)
        {
            _context = context;
            _services = new UserServices(context);
        }


        [HttpGet("tournament/{tournamentName}")]
        [Authorize]
        public IActionResult GetTeamsByTournament(string tournamentName)
        {
            // Verifica se o torneio existe e pertence ao usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);
            var torneio = _context.torneios.FirstOrDefault(t => t.Nome == tournamentName && t.UsuarioId == userId);
            if (torneio == null)
            {
                return NotFound("Torneio não encontrado");
            }

            var chave = _context.chaves.FirstOrDefault(c => c.TorneioId == torneio.Id);
            var equipes = _context.equipes
                .Where(e => e.ChaveId == chave.Id)
                .Select(e => e.Nome)
                .ToList();

            // Embaralhar completamente a ordem das equipes
            var equipesEmbaralhadas = equipes.OrderBy(x => Guid.NewGuid()).ToList();

            var equipesJson = $"{{ \"equipes\": [ \"{string.Join("\", \"", equipesEmbaralhadas)}\" ] }}";


            return Ok(equipesJson);
        }



    }

}