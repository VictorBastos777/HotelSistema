using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<Reserva>> ObterTodosAsync();
        Task<Reserva?> ObterPorIdAsync(int id);
        Task<Reserva> AdicionarAsync(Reserva reserva);
        Task AtualizarAsync(Reserva reserva);
        Task RemoverAsync(int id);
    }
}
