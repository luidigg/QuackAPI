using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;

namespace Quack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly DataContext _context;

        public ProgressController(DataContext context)
        {
            _context = context;
        }

        // GET api/tournamentprogress
        [HttpGet]
        public IActionResult GetTournamentProgress()
        {
            var tournamentProgress = _context.progresso_torneio.ToList();
            return Ok(tournamentProgress);
        }

        // GET api/tournamentprogress/{id}
        [HttpGet("{id}")]
        public IActionResult GetTournamentProgress(int id)
        {
            var progress = _context.progresso_torneio.Find(id);
            if (progress == null)
            {
                return NotFound();
            }
            return Ok(progress);
        }

        // POST api/tournamentprogress
        [HttpPost]
        public IActionResult CreateTournamentProgress(ProgressoTorneio progress)
        {
            _context.progresso_torneio.Add(progress);
            _context.SaveChanges();
            return Ok(progress);
        }

        // PUT api/tournamentprogress/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTournamentProgress(int id, ProgressoTorneio updatedProgress)
        {
            var progress = _context.progresso_torneio.Find(id);
            if (progress == null)
            {
                return NotFound();
            }

            // Update the properties of the existing tournament progress with the values from updatedProgress
            progress.TorneioId = updatedProgress.TorneioId;
            progress.EquipeId = updatedProgress.EquipeId;
            progress.Fase = updatedProgress.Fase;
            progress.Pontos = updatedProgress.Pontos;
            progress.Posicao = updatedProgress.Posicao;

            _context.SaveChanges();
            return Ok(progress);
        }

        // DELETE api/tournamentprogress/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTournamentProgress(int id)
        {
            var progress = _context.progresso_torneio.Find(id);
            if (progress == null)
            {
                return NotFound();
            }

            _context.progresso_torneio.Remove(progress);
            _context.SaveChanges();
            return Ok();
        }
    }
}