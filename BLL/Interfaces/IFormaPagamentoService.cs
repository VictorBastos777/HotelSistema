using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface IFormaPagamentoService
    {
        Task<IEnumerable<FormaPagamento>> ObterTodosAsync();
        Task<IEnumerable<FormaPagamento>> ObterAtivosAsync();
        Task<FormaPagamento?> ObterPorIdAsync(int id);
        Task<FormaPagamento> AdicionarAsync(FormaPagamento formaPagamento);
        Task AtualizarAsync(FormaPagamento formaPagamento);
        Task RemoverAsync(int id);
    }
}
