using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportePublico.Data;
using TransportePublico.Models;

namespace TransportePublico.Controllers
{
    [ApiController]
    [Route("api/conductores")]
    public class ConductorController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ConductorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Conductor>>> Get()
        {
            return await _context.Conductores.ToListAsync();
        }

        // GET ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Conductor>> Get(string id)
        {
            var conductor = await _context.Conductores.FindAsync(id);

            if (conductor == null)
                return NotFound();

            return conductor;
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<Conductor>> Post(Conductor conductor)
        {
            _context.Conductores.Add(conductor);
            await _context.SaveChangesAsync();

            return Ok(conductor);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Conductor conductor)
        {
            if (id != conductor.IdConductor)
                return BadRequest();

            _context.Entry(conductor).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var conductor = await _context.Conductores.FindAsync(id);

            if (conductor == null)
                return NotFound();

            _context.Conductores.Remove(conductor);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}