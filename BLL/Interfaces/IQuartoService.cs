using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IQuartoService
    {
        Task<IEnumerable<Quarto>> ObterTodosAsync();
        Task<Quarto?> ObterPorIdAsync(int id);
        Task<Quarto> AdicionarAsync(Quarto quarto);
        Task AtualizarAsync(Quarto quarto);
        Task RemoverAsync(int id);
    }
}
