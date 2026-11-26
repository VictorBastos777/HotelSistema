using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IModeloService
    {
        Task<IEnumerable<Modelo>> ObterTodosAsync();
        Task<IEnumerable<Modelo>> ObterPorMarcaAsync(int idMarca);
        Task<Modelo?> ObterPorIdAsync(int id);
        Task<Modelo> AdicionarAsync(Modelo modelo);
        Task AtualizarAsync(Modelo modelo);
        Task RemoverAsync(int id);
    }
}
