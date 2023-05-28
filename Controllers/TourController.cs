using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;

namespace Quack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TournamentController : ControllerBase
    {
        private readonly DataContext _context;

        public TournamentController(DataContext context)
        {
            _context = context;
        }

        // GET api/tournament
        [HttpGet]
        public IActionResult GetTournaments()
        {
            var tournaments = _context.torneios.ToList();
            return Ok(tournaments);
        }

        // GET api/tournament/{id}
        [HttpGet("{id}")]
        public IActionResult GetTournament(int id)
        {
            var tournament = _context.torneios.Find(id);
            if (tournament == null)
            {
                return NotFound("Torneio não encontrado...");
            }
            return Ok(tournament);
        }

        // POST api/tournament
        [HttpPost]
        public IActionResult CreateTournament(Torneio tournament)
        {
            _context.torneios.Add(tournament);
            _context.SaveChanges();
            return Ok(tournament);
        }

        // PUT api/tournament/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTournament(int id, Torneio updatedTournament)
        {
            var tournament = _context.torneios.Find(id);
            if (tournament == null)
            {
                return NotFound("Torneio não encontrado...");
            }

            // Atualize as propriedades do torneio existente com os valores do updatedTournament
            tournament.Nome = updatedTournament.Nome;
            tournament.DataInicio = updatedTournament.DataInicio;
            tournament.DataFim = updatedTournament.DataFim;

            _context.SaveChanges();
            return Ok(tournament);
        }

        // DELETE api/tournament/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTournament(int id)
        {
            var tournament = _context.torneios.Find(id);
            if (tournament == null)
            {
                return NotFound("Torneio não encontrado...");
            }

            _context.torneios.Remove(tournament);
            _context.SaveChanges();
            return Ok();
        }
    }
}