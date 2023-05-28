using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Quack.Models;

namespace Quack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly DataContext _context;

        public TeamsController(DataContext context)
        {
            _context = context;
        }

        // GET api/teams
        [HttpGet]
        public IActionResult GetTeams()
        {
            var teams = _context.equipes.ToList();
            return Ok(teams);
        }

        // GET api/teams/{id}
        [HttpGet("{id}")]
        public IActionResult GetTeam(int id)
        {
            var team = _context.equipes.Find(id);
            if (team == null)
            {
                return NotFound();
            }
            return Ok(team);
        }

        // POST api/teams
        [HttpPost]
        public IActionResult CreateTeam(Equipe name)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Dados inválidos");
            }

            var team = new Equipe
            {
                Nome = name.Nome
            };

            _context.equipes.Add(team);
            _context.SaveChanges();

            return Ok(team);
        }

        // PUT api/teams/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTeam(int id, Equipe name)
        {
            var equipe = _context.equipes.Find(id);
            if (equipe == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest("Dados inválidos");
            }

            equipe.Nome = name.Nome;

            _context.SaveChanges();
            return Ok(equipe);
        }

        // DELETE api/teams/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTeam(int id)
        {
            var team = _context.equipes.Find(id);
            if (team == null)
            {
                return NotFound("Equipe não encontrada");
            }

            _context.equipes.Remove(team);
            _context.SaveChanges();

            return Ok();
        }
    }
}
