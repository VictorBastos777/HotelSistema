using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IEstadoService
    {
        Task<IEnumerable<Estado>> ObterTodosAsync();
        Task<Estado?> ObterPorIdAsync(int id);
        Task<Estado> AdicionarAsync(Estado estado);
        Task AtualizarAsync(Estado estado);
        Task RemoverAsync(int id);
    }
}
