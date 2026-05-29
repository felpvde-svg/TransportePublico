using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportePublico.Data;
using TransportePublico.DTOs;
using TransportePublico.Models;

namespace TransportePublico.Controllers
{
    [ApiController]
    [Route("api/rutas")]
    public class RutaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RutaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/rutas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ruta>>> Get()
        {
            return await _context.Rutas.ToListAsync();
        }

        // GET: api/rutas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Ruta>> Get(string id)
        {
            var ruta = await _context.Rutas.FindAsync(id);

            if (ruta == null)
                return NotFound();

            return ruta;
        }

        // GET: api/rutas/mejor
        [HttpGet("mejor")]
        public async Task<ActionResult<Ruta>> GetMejor(
            [FromQuery] string origen,
            [FromQuery] string destino)
        {
            var ruta = await _context.Rutas
                .Where(r =>
                    r.Origen.ToLower() == origen.ToLower() &&
                    r.Destino.ToLower() == destino.ToLower())
                .OrderBy(r => r.TiempoEstimadoMin)
                .FirstOrDefaultAsync();

            if (ruta == null)
                return NotFound(new
                {
                    mensaje = "Ruta no encontrada"
                });

            return ruta;
        }

        // POST: api/rutas
        [HttpPost]
        public async Task<ActionResult<Ruta>> Post(CrearRutaDTO dto)
        {
            var nueva = new Ruta
            {
                IdRuta = dto.IdRuta,
                Origen = dto.Origen,
                Destino = dto.Destino,
                DistanciaKm = dto.DistanciaKm,
                TiempoEstimadoMin = dto.TiempoEstimadoMin,
                Paradas = dto.Paradas,
                HorariosSalida = dto.HorariosSalida
            };

            _context.Rutas.Add(nueva);

            await _context.SaveChangesAsync();

            return Ok(nueva);
        }

        // PUT: api/rutas/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(
            string id,
            ActualizarRutaDTO dto)
        {
            var ruta = await _context.Rutas.FindAsync(id);

            if (ruta == null)
                return NotFound();

            ruta.Origen = dto.Origen;
            ruta.Destino = dto.Destino;
            ruta.DistanciaKm = dto.DistanciaKm;
            ruta.TiempoEstimadoMin = dto.TiempoEstimadoMin;
            ruta.Paradas = dto.Paradas;
            ruta.HorariosSalida = dto.HorariosSalida;

            await _context.SaveChangesAsync();

            return Ok(ruta);
        }

        // DELETE: api/rutas/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var ruta = await _context.Rutas.FindAsync(id);

            if (ruta == null)
                return NotFound();

            _context.Rutas.Remove(ruta);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Ruta eliminada"
            });
        }
    }
}