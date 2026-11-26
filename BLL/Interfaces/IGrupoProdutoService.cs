using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IGrupoProdutoService
    {
        Task<IEnumerable<GrupoProduto>> ObterTodosAsync();
        Task<GrupoProduto?> ObterPorIdAsync(int id);
        Task<GrupoProduto> AdicionarAsync(GrupoProduto grupo);
        Task AtualizarAsync(GrupoProduto grupo);
        Task RemoverAsync(int id);
    }
}
