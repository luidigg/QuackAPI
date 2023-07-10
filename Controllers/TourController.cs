using Microsoft.AspNetCore.Authorization;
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

        [HttpGet("get-tour")]
        [Authorize]
        public IActionResult GetTorneios()
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Obter os torneios do usuário
            var torneios = _context.torneios
                .Where(t => t.UsuarioId == userId)
                .ToList();

            // Retornar os torneios encontrados
            return Ok(torneios);
        }

        [HttpPost("create-tournament")]
        [Authorize]
        public IActionResult CreateTournament([FromBody] CreateTournamentRequest request)
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o torneio já existe pelo nome
            var existingTournament = _context.torneios.FirstOrDefault(t => t.Nome == request.Name && t.UsuarioId == userId);
            if (existingTournament != null)
            {
                return BadRequest("Já existe um torneio com o mesmo nome.");
            }

            // Cria uma nova instância do Torneio
            var torneio = new Torneio
            {
                Nome = request.Name,
                DataInicio = DateTime.Now,
                UsuarioId = userId
            };

            // Adiciona o torneio ao contexto e salva no banco de dados
            _context.torneios.Add(torneio);
            _context.SaveChanges();

            // Cria uma nova instância da Chave
            var chave = new Chave
            {
                Nome = "Chave padrão", // Pode ser um nome de chave padrão ou personalizado
                TorneioId = torneio.Id
            };

            // Adiciona a chave ao contexto e salva no banco de dados
            _context.chaves.Add(chave);
            _context.SaveChanges();

            // Dividir a string de equipes em linhas
            var teamsArray = request.Teams.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            // Adicionar as equipes ao banco de dados
            foreach (var teamName in teamsArray)
            {
                var equipe = new Equipe { Nome = teamName.Trim(), ChaveId = chave.Id };
                _context.equipes.Add(equipe);
            }

            // Salvar as equipes no banco de dados
            _context.SaveChanges();

            _services.RegistarAtividade(userId, "Torneio", "O usuário criou um torneio na plataforma", HttpContext);

            return Ok("Torneio criado com sucesso");
        }


        [HttpDelete("delete/{name}")]
        [Authorize]
        public IActionResult DeleteTournament(string name)
        {
            // Busca o Id do usuário autenticado
            int userId = _services.ObterIdUsuarioAtual(HttpContext);

            // Verifica se o torneio existe e pertence ao usuário
            var torneio = _context.torneios.FirstOrDefault(t => t.Nome == name && t.UsuarioId == userId);
            if (torneio == null)
            {
                return NotFound("Torneio não encontrado");
            }

            // Remove as equipes associadas ao torneio
            var equipes = _context.equipes.Where(e => e.Chave.TorneioId == torneio.Id);
            _context.equipes.RemoveRange(equipes);

            // Remove as chaves associadas ao torneio
            var chaves = _context.chaves.Where(c => c.TorneioId == torneio.Id);
            _context.chaves.RemoveRange(chaves);


            // Remove o torneio do contexto e salva no banco de dados
            _context.torneios.Remove(torneio);
            _context.SaveChanges();

            _services.RegistarAtividade(userId, "Torneio", "O usuário excluiu um torneio da plataforma", HttpContext);

            return Ok("Torneio excluído com sucesso");
        }

    }


    public class CreateTournamentRequest
    {
        public string Name { get; set; }
        public string Teams { get; set; }
    }


}