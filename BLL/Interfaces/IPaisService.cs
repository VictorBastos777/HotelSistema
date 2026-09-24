using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IPaisService
    {
        Task<IEnumerable<Pais>> ObterTodosAsync();
        Task<Pais?> ObterPorIdAsync(int id);
        Task<Pais> AdicionarAsync(Pais pais);
        Task AtualizarAsync(Pais pais);
        Task RemoverAsync(int id);
    }
}
