using TransportePublico.Interfaces;
using TransportePublico.Models;

namespace TransportePublico.Services
{
    public class BusService
    {
        private readonly IBusRepository _repository;

        public BusService(IBusRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Bus>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
