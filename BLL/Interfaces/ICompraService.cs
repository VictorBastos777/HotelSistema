using System.Collections.Generic;
using System.Threading.Tasks;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Interfaces
{
    public interface ICompraService
    {
        Task<IEnumerable<Nfe>> ObterTodasAsync();
        Task<Nfe?> ObterPorChaveCompostaAsync(int modelo, int serie, int numero, int fornCodigo);
        Task<Nfe?> ObterPorNumeroAsync(int numero);
        Task<Nfe> AdicionarAsync(Nfe nfe);
        Task<Nfe> AdicionarAsync(Nfe nfe, List<ProdutoNfe> itens);
        Task AtualizarAsync(Nfe nfe);
        Task RemoverAsync(int modelo, int serie, int numero, int fornCodigo);

        Task<IEnumerable<Produto>> ObterProdutosAsync();
        Task<IEnumerable<Fornecedor>> ObterFornecedoresAsync();
        Task<IEnumerable<Transportadora>> ObterTransportadorasAsync();
        Task<IEnumerable<FormaPagamento>> ObterFormasPagamentoAsync(int? idEmUso = null);
        Task<IEnumerable<CondicaoPagamento>> ObterCondicoesPagamentoAsync(int? idEmUso = null);
        Task<IEnumerable<Veiculo>> ObterVeiculosAsync();
    }
}
