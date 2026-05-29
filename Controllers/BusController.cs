using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportePublico.Data;
using TransportePublico.DTOs;
using TransportePublico.Models;

namespace TransportePublico.Controllers
{
    [ApiController]
    [Route("api/buses")]
    public class BusController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BusController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bus>>> Get()
        {
            return Ok(await _context.Buses.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Bus>> Get(string id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
                return NotFound(new { mensaje = "Bus no encontrado" });

            return Ok(bus);
        }

        [HttpPost]
        public async Task<ActionResult> Post(CrearBusDTO dto)
        {
            if (await _context.Buses.AnyAsync(x => x.IdBus == dto.IdBus || x.Placa == dto.Placa))
                return BadRequest(new { mensaje = "Ya existe un bus con ese ID o placa" });

            var bus = new Bus
            {
                IdBus = dto.IdBus,
                Placa = dto.Placa,
                Capacidad = dto.Capacidad,
                Estado = "Disponible"
            };

            await _context.Buses.AddAsync(bus);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = bus.IdBus }, bus);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, ActualizarBusDTO dto)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
                return NotFound();

            bus.Placa = dto.Placa;
            bus.Capacidad = dto.Capacidad;
            bus.Estado = dto.Estado;

            await _context.SaveChangesAsync();

            return Ok(bus);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
                return NotFound();

            _context.Buses.Remove(bus);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Bus eliminado correctamente" });
        }
    }
}
