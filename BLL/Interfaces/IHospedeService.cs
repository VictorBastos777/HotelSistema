using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IHospedeService
    {
        Task<IEnumerable<Hospede>> ObterTodosAsync();
        Task<Hospede?> ObterPorIdAsync(int id);
        Task<Hospede> AdicionarAsync(Hospede hospede);
        Task AtualizarAsync(Hospede hospede);
        Task RemoverAsync(int id);
    }
}
