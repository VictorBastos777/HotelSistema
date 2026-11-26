using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IMarcaService
    {
        Task<IEnumerable<Marca>> ObterTodosAsync();
        Task<Marca?> ObterPorIdAsync(int id);
        Task<Marca> AdicionarAsync(Marca marca);
        Task AtualizarAsync(Marca marca);
        Task RemoverAsync(int id);
    }
}
