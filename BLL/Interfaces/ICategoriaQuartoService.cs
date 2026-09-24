using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface ICategoriaQuartoService
    {
        Task<IEnumerable<CategoriaQuarto>> ObterTodosAsync();
        Task<CategoriaQuarto?> ObterPorIdAsync(int id);
        Task<CategoriaQuarto> AdicionarAsync(CategoriaQuarto categoriaQuarto);
        Task AtualizarAsync(CategoriaQuarto categoriaQuarto);
        Task RemoverAsync(int id);
    }
}
