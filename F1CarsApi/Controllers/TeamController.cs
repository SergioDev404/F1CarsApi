using F1CarsApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using F1CarsApi.Data;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace F1CarsApi.Controllers
{
    [ApiController]
    [Route("api/Teams")]

    public class TeamController : ControllerBase
    {
        private readonly AppDbContext _context;
    

             public TeamController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            var teams = await _context.Teams.ToListAsync();
            return Ok(teams);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null)
                return NotFound();
            return Ok(team);
        }

              [HttpPost]
            public async Task<ActionResult<Team>> CreateTeam(Team team)
            {
               _context.Teams.Add(team);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetTeam), new { id = team.TeamId }, team);
            }

        [HttpPut("{id}")]

        public async Task<ActionResult> UpdateTeam(int id , Team updatedTeam)
        {

            if (id != updatedTeam.TeamId)
                return BadRequest();

            var team = await _context.Teams.FindAsync(id);
            if (team == null)
                return NotFound();

            team.Name = updatedTeam.Name;
            team.Country = updatedTeam.Country;
            team.Cars = updatedTeam.Cars;

            await _context.SaveChangesAsync();
            return NoContent();

        }

        [HttpDelete("id")]

        public async Task<ActionResult> DeleteTeam(int id , Team deletedTeam)
        {
            await _context.Teams.FindAsync(id);
            if (id != deletedTeam.TeamId)
                return BadRequest();

            var team = _context.Teams.Find(id);
            if (team == null)
                return NoContent();
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }
    }
}
