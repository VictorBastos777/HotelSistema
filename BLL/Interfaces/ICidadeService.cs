using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface ICidadeService
    {
        Task<IEnumerable<Cidade>> ObterTodosAsync();
        Task<Cidade?> ObterPorIdAsync(int id);
        Task<Cidade> AdicionarAsync(Cidade cidade);
        Task AtualizarAsync(Cidade cidade);
        Task RemoverAsync(int id);
    }
}
