using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IUnidadeMedidaService
    {
        Task<IEnumerable<UnidadeMedida>> ObterTodosAsync();
        Task<UnidadeMedida?> ObterPorIdAsync(int id);
        Task<UnidadeMedida> AdicionarAsync(UnidadeMedida unidade);
        Task AtualizarAsync(UnidadeMedida unidade);
        Task RemoverAsync(int id);
    }
}
