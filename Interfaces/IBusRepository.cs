using TransportePublico.Models;

namespace TransportePublico.Interfaces
{
    public interface IBusRepository
    {
        Task<IEnumerable<Bus>> GetAllAsync();
        Task<Bus?> GetByIdAsync(string id);
        Task AddAsync(Bus bus);
        Task UpdateAsync(Bus bus);
        Task DeleteAsync(Bus bus);
        Task SaveChangesAsync();
    }
}
