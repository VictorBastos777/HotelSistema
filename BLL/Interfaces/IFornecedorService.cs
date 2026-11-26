using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IFornecedorService
    {
        Task<IEnumerable<Fornecedor>> ObterTodosAsync();
        Task<Fornecedor?> ObterPorIdAsync(int id);
        Task<Fornecedor> AdicionarAsync(Fornecedor fornecedor);
        Task AtualizarAsync(Fornecedor fornecedor);
        Task RemoverAsync(int id);
    }
}
