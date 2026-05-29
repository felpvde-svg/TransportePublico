using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportePublico.Data;
using TransportePublico.DTOs;
using TransportePublico.Models;

namespace TransportePublico.Controllers
{
    [ApiController]
    [Route("api/fallas")]
    public class FallaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FallaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/fallas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Falla>>> Get()
        {
            return await _context.Fallas.ToListAsync();
        }

        // GET: api/fallas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Falla>> Get(string id)
        {
            var falla = await _context.Fallas.FindAsync(id);

            if (falla == null)
                return NotFound();

            return falla;
        }

        // GET: api/fallas/activas
        [HttpGet("activas")]
        public async Task<ActionResult<IEnumerable<Falla>>> GetActivas()
        {
            return await _context.Fallas
                .Where(f => !f.Resuelta)
                .ToListAsync();
        }

        // GET: api/fallas/bus/{idBus}
        [HttpGet("bus/{idBus}")]
        public async Task<ActionResult<IEnumerable<Falla>>> GetPorBus(string idBus)
        {
            return await _context.Fallas
                .Where(f => f.IdBus == idBus)
                .ToListAsync();
        }

        // POST: api/fallas
        [HttpPost]
        public async Task<ActionResult<Falla>> Post(CrearFallaDTO dto)
        {
            var nueva = new Falla
            {
                IdFalla = Guid.NewGuid().ToString(),
                IdBus = dto.IdBus,
                IdConductor = dto.IdConductor,
                Tipo = dto.Tipo,
                Descripcion = dto.Descripcion,
                Gravedad = dto.Gravedad,
                Resuelta = false,
                Fecha = DateTime.Now
            };

            _context.Fallas.Add(nueva);

            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.IdBus == dto.IdBus);

            if (bus != null && dto.Gravedad == "Alta")
            {
                bus.Estado = "Averiado";
            }

            await _context.SaveChangesAsync();

            return Ok(nueva);
        }

        // PUT: api/fallas/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, ActualizarFallaDTO dto)
        {
            var falla = await _context.Fallas.FindAsync(id);

            if (falla == null)
                return NotFound();

            falla.Tipo = dto.Tipo;
            falla.Descripcion = dto.Descripcion;
            falla.Gravedad = dto.Gravedad;
            falla.Resuelta = dto.Resuelta;

            await _context.SaveChangesAsync();

            return Ok(falla);
        }

        // DELETE: api/fallas/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var falla = await _context.Fallas.FindAsync(id);

            if (falla == null)
                return NotFound();

            _context.Fallas.Remove(falla);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Falla eliminada"
            });
        }
    }
}