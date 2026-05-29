using Microsoft.EntityFrameworkCore;
using TransportePublico.Data;
using TransportePublico.Interfaces;
using TransportePublico.Models;

namespace TransportePublico.Repositories
{
    public class BusRepository : IBusRepository
    {
        private readonly ApplicationDbContext _context;

        public BusRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bus>> GetAllAsync() => await _context.Buses.ToListAsync();

        public async Task<Bus?> GetByIdAsync(string id) => await _context.Buses.FindAsync(id);

        public async Task AddAsync(Bus bus) => await _context.Buses.AddAsync(bus);

        public Task UpdateAsync(Bus bus)
        {
            _context.Buses.Update(bus);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Bus bus)
        {
            _context.Buses.Remove(bus);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
