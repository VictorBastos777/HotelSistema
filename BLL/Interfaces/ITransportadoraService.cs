using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface ITransportadoraService
    {
        Task<IEnumerable<Transportadora>> ObterTodosAsync();
        Task<Transportadora?> ObterPorIdAsync(int id);
        Task<Transportadora> AdicionarAsync(Transportadora transportadora);
        Task AtualizarAsync(Transportadora transportadora);
        Task RemoverAsync(int id);
    }
}
