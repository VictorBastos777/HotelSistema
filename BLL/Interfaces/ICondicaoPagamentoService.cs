using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface ICondicaoPagamentoService
    {
        Task<IEnumerable<CondicaoPagamento>> ObterTodosAsync();
        Task<CondicaoPagamento?> ObterPorIdAsync(int id);
        Task<CondicaoPagamento> AdicionarAsync(CondicaoPagamento condicao);
        Task AtualizarAsync(CondicaoPagamento condicao);
        Task RemoverAsync(int id);
    }
}
