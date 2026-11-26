using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class CompraService : ICompraService
    {
        private readonly HotelDbContext _context;

        public CompraService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Nfe>> ObterTodasAsync()
        {
            return await _context.Nfes
                .Include(n => n.Fornecedor)
                .Include(n => n.FormaPagamento)
                .Include(n => n.CondicaoPagamento)
                .Include(n => n.Transportadora)
                .Include(n => n.ProdutosNfe)
                .OrderByDescending(n => n.DataEmissao)
                .ThenByDescending(n => n.Numero)
                .ToListAsync();
        }

        public async Task<Nfe?> ObterPorChaveCompostaAsync(int modelo, int serie, int numero, int fornCodigo)
        {
            return await _context.Nfes
                .Include(n => n.Fornecedor)
                .Include(n => n.FormaPagamento)
                .Include(n => n.CondicaoPagamento)
                .Include(n => n.Transportadora)
                .Include(n => n.ProdutosNfe)
                    .ThenInclude(pn => pn.Produto)
                        .ThenInclude(p => p!.UnidadeMedida)
                .Include(n => n.ContasPagar)
                .FirstOrDefaultAsync(n => n.Modelo == modelo &&
                                          n.Serie == serie &&
                                          n.Numero == numero &&
                                          n.FornCodigo == fornCodigo);
        }

        public async Task<Nfe?> ObterPorNumeroAsync(int numero)
        {
            return await _context.Nfes
                .Include(n => n.Fornecedor)
                .FirstOrDefaultAsync(n => n.Numero == numero);
        }

        public async Task<Nfe> AdicionarAsync(Nfe nfe)
        {
            return await AdicionarAsync(nfe, new List<ProdutoNfe>());
        }

        public async Task<Nfe> AdicionarAsync(Nfe nfe, List<ProdutoNfe> itens)
        {
            if (nfe.Numero <= 0)
                throw new Exception("O número da NF-e deve ser maior que zero.");

            if (nfe.Serie <= 0)
                throw new Exception("A série da NF-e deve ser maior que zero.");

            if (nfe.Modelo <= 0)
                throw new Exception("O modelo da NF-e deve ser maior que zero.");

            if (nfe.FornCodigo <= 0)
                throw new Exception("Selecione um fornecedor válido.");

            var hoje = DateTime.Today;
            if (!nfe.DataEmissao.HasValue)
                throw new Exception("A data de emissão é obrigatória.");

            if (nfe.DataEmissao.Value.Date > hoje)
                throw new Exception("A data de emissão não pode ser maior que a data atual.");

            if (!nfe.DataEntrada.HasValue)
                throw new Exception("A data de entrada/chegada é obrigatória.");

            if (nfe.DataEntrada.Value.Date < nfe.DataEmissao.Value.Date)
                throw new Exception("A data de entrada/chegada deve ser maior ou igual à data de emissão.");

            if (nfe.DataEntrada.Value.Date > hoje)
                throw new Exception("A data de entrada/chegada não pode ser maior que a data atual.");

            if (itens == null || !itens.Any())
                throw new Exception("A compra deve conter pelo menos um produto adicionado.");

            var notaExistente = await _context.Nfes
                .Include(n => n.Fornecedor)
                .FirstOrDefaultAsync(n => n.Numero == nfe.Numero);

            if (notaExistente != null)
            {
                var nomeForn = notaExistente.Fornecedor?.RazaoSocial ?? $"Fornecedor #{notaExistente.FornCodigo}";
                throw new Exception($"A NF-e Nº {nfe.Numero} já foi lançada no sistema ({nomeForn}).");
            }

            // 1. Vincular e registrar itens da NF-e e atualizar estoque
            decimal totalItens = 0m;
            foreach (var item in itens)
            {
                item.Modelo = nfe.Modelo;
                item.Serie = nfe.Serie;
                item.Numero = nfe.Numero;
                item.FornCodigo = nfe.FornCodigo;

                var qtd = item.Quantidade ?? 1m;
                var vlrUnit = item.ValorUnitario ?? 0m;
                var vlrDesc = item.ValorDesconto ?? 0m;
                var subtotalItem = Math.Max(0, (qtd * vlrUnit) - vlrDesc);
                totalItens += subtotalItem;

                // Atualizar estoque e preço de compra do produto
                var prod = await _context.Produtos.FindAsync(item.ProdCodigo);
                if (prod != null)
                {
                    prod.Saldo = (prod.Saldo ?? 0) + qtd;
                    if (vlrUnit > 0)
                    {
                        prod.PrecoCompra = vlrUnit;
                    }
                }

                nfe.ProdutosNfe.Add(item);
            }

            // 2. Calcular valor total da nota
            decimal totalNota = totalItens 
                + (nfe.ValorFrete ?? 0m) 
                + (nfe.ValorSeguro ?? 0m) 
                + (nfe.OutrasDespAcessorias ?? 0m) 
                - (nfe.ValorDesconto ?? 0m);

            if (totalNota < 0) totalNota = 0m;

            // 3. Gerar Contas a Pagar baseado na Condição de Pagamento
            var dataBase = nfe.DataEmissao ?? DateTime.Today;
            if (nfe.IdCondPagamento.HasValue && nfe.IdCondPagamento.Value > 0)
            {
                var parcelasConfig = await _context.CondicoesPagamentoParcelas
                    .Where(p => p.IdCondPagamento == nfe.IdCondPagamento.Value)
                    .OrderBy(p => p.NumeroParcela)
                    .ToListAsync();

                if (parcelasConfig.Any())
                {
                    decimal valorAcumulado = 0m;
                    for (int i = 0; i < parcelasConfig.Count; i++)
                    {
                        var cfg = parcelasConfig[i];
                        decimal valorParcela;
                        if (i == parcelasConfig.Count - 1)
                        {
                            valorParcela = totalNota - valorAcumulado;
                        }
                        else
                        {
                            valorParcela = Math.Round(totalNota * (cfg.Percentual / 100m), 2);
                            valorAcumulado += valorParcela;
                        }

                        nfe.ContasPagar.Add(new ContasPagar
                        {
                            Modelo = nfe.Modelo,
                            Serie = nfe.Serie,
                            Numero = nfe.Numero,
                            FornCodigo = nfe.FornCodigo,
                            Parcela = cfg.NumeroParcela > 0 ? cfg.NumeroParcela : (i + 1),
                            Vencimento = dataBase.AddDays(cfg.DiasVencimento),
                            Valor = valorParcela
                        });
                    }
                }
                else
                {
                    // Sem parcelas cadastradas: parcela única à vista
                    nfe.ContasPagar.Add(new ContasPagar
                    {
                        Modelo = nfe.Modelo,
                        Serie = nfe.Serie,
                        Numero = nfe.Numero,
                        FornCodigo = nfe.FornCodigo,
                        Parcela = 1,
                        Vencimento = dataBase,
                        Valor = totalNota
                    });
                }
            }
            else if (totalNota > 0)
            {
                nfe.ContasPagar.Add(new ContasPagar
                {
                    Modelo = nfe.Modelo,
                    Serie = nfe.Serie,
                    Numero = nfe.Numero,
                    FornCodigo = nfe.FornCodigo,
                    Parcela = 1,
                    Vencimento = dataBase,
                    Valor = totalNota
                });
            }

            _context.Nfes.Add(nfe);
            await _context.SaveChangesAsync();
            return nfe;
        }

        public async Task AtualizarAsync(Nfe nfe)
        {
            var hoje = DateTime.Today;
            if (!nfe.DataEmissao.HasValue)
                throw new Exception("A data de emissão é obrigatória.");

            if (nfe.DataEmissao.Value.Date > hoje)
                throw new Exception("A data de emissão não pode ser maior que a data atual.");

            if (!nfe.DataEntrada.HasValue)
                throw new Exception("A data de entrada/chegada é obrigatória.");

            if (nfe.DataEntrada.Value.Date < nfe.DataEmissao.Value.Date)
                throw new Exception("A data de entrada/chegada deve ser maior ou igual à data de emissão.");

            if (nfe.DataEntrada.Value.Date > hoje)
                throw new Exception("A data de entrada/chegada não pode ser maior que a data atual.");

            var existente = await _context.Nfes.FirstOrDefaultAsync(n =>
                n.Modelo == nfe.Modelo &&
                n.Serie == nfe.Serie &&
                n.Numero == nfe.Numero &&
                n.FornCodigo == nfe.FornCodigo);

            if (existente == null)
            {
                throw new Exception("Nota fiscal de compra não encontrada para atualização.");
            }

            _context.Entry(existente).CurrentValues.SetValues(nfe);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int modelo, int serie, int numero, int fornCodigo)
        {
            var nfe = await _context.Nfes
                .Include(n => n.ProdutosNfe)
                .Include(n => n.ContasPagar)
                .FirstOrDefaultAsync(n =>
                    n.Modelo == modelo &&
                    n.Serie == serie &&
                    n.Numero == numero &&
                    n.FornCodigo == fornCodigo);

            if (nfe == null)
            {
                throw new Exception("Compra não encontrada para exclusão.");
            }

            // Estornar quantidade do estoque dos produtos
            foreach (var item in nfe.ProdutosNfe)
            {
                var prod = await _context.Produtos.FindAsync(item.ProdCodigo);
                if (prod != null)
                {
                    prod.Saldo = Math.Max(0, (prod.Saldo ?? 0) - (item.Quantidade ?? 0));
                }
            }

            _context.ProdutosNfe.RemoveRange(nfe.ProdutosNfe);
            _context.ContasPagar.RemoveRange(nfe.ContasPagar);
            _context.Nfes.Remove(nfe);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Produto>> ObterProdutosAsync()
        {
            return await _context.Produtos
                .Include(p => p.UnidadeMedida)
                .OrderBy(p => p.Descricao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fornecedor>> ObterFornecedoresAsync()
        {
            return await _context.Fornecedores
                .OrderBy(f => f.RazaoSocial)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transportadora>> ObterTransportadorasAsync()
        {
            return await _context.Transportadoras
                .OrderBy(t => t.RazaoSocial)
                .ToListAsync();
        }

        public async Task<IEnumerable<FormaPagamento>> ObterFormasPagamentoAsync()
        {
            return await _context.FormasPagamento
                .Where(fp => fp.Ativo == 1)
                .OrderBy(fp => fp.Descricao)
                .ToListAsync();
        }

        public async Task<IEnumerable<CondicaoPagamento>> ObterCondicoesPagamentoAsync()
        {
            return await _context.CondicoesPagamento
                .Where(cp => cp.Ativo == 1)
                .OrderBy(cp => cp.Descricao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Veiculo>> ObterVeiculosAsync()
        {
            return await _context.Veiculos
                .OrderBy(v => v.Placa)
                .ToListAsync();
        }
    }
}
