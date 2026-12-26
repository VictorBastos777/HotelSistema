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

            ValidarValoresNaoNegativos(nfe);

            foreach (var item in itens)
            {
                if ((item.Quantidade ?? 0m) <= 0)
                    throw new Exception("A quantidade de todos os produtos deve ser maior que zero.");
                if ((item.ValorUnitario ?? 0m) < 0)
                    throw new Exception("O preço unitário dos produtos não pode ser negativo.");
                if ((item.ValorDesconto ?? 0m) < 0)
                    throw new Exception("O desconto dos produtos não pode ser negativo.");
            }

            // A NF-e é identificada pela chave completa (modelo, série, número e fornecedor)
            var notaExistente = await ObterPorChaveCompostaAsync(nfe.Modelo, nfe.Serie, nfe.Numero, nfe.FornCodigo);

            if (notaExistente != null)
            {
                var nomeForn = notaExistente.Fornecedor?.RazaoSocial ?? $"Fornecedor #{notaExistente.FornCodigo}";
                throw new Exception($"A NF-e Nº {nfe.Numero} (série {nfe.Serie}, modelo {nfe.Modelo}) já foi lançada no sistema ({nomeForn}).");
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

                // Atualizar estoque, último preço de compra e custo médio ponderado do produto
                var prod = await _context.Produtos.FindAsync(item.ProdCodigo);
                if (prod != null && qtd > 0)
                {
                    decimal saldoAnterior = Math.Max(0m, prod.Saldo ?? 0m);
                    decimal custoMedioAnterior = prod.CustoMedio ?? prod.PrecoCompra ?? 0m;
                    decimal novoSaldo = saldoAnterior + qtd;

                    decimal novoCustoMedio = novoSaldo > 0
                        ? Math.Round(((saldoAnterior * custoMedioAnterior) + subtotalItem) / novoSaldo, 2)
                        : vlrUnit;

                    decimal precoUnitLiquido = Math.Round(subtotalItem / qtd, 2);

                    prod.Saldo = novoSaldo;
                    prod.PrecoCompra = precoUnitLiquido > 0 ? precoUnitLiquido : vlrUnit;
                    prod.CustoMedio = novoCustoMedio;
                }

                nfe.ProdutosNfe.Add(item);
            }

            // 2. Calcular valor total da nota
            decimal totalNota = CalcularTotalNota(totalItens, nfe);

            // 3. Gerar Contas a Pagar baseado na Condição de Pagamento
            foreach (var conta in await GerarContasPagarAsync(nfe, totalNota))
                nfe.ContasPagar.Add(conta);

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

            ValidarValoresNaoNegativos(nfe);

            var existente = await _context.Nfes
                .Include(n => n.ProdutosNfe)
                .Include(n => n.ContasPagar)
                .FirstOrDefaultAsync(n =>
                    n.Modelo == nfe.Modelo &&
                    n.Serie == nfe.Serie &&
                    n.Numero == nfe.Numero &&
                    n.FornCodigo == nfe.FornCodigo);

            if (existente == null)
            {
                throw new Exception("Nota fiscal de compra não encontrada para atualização.");
            }

            // Os itens não são editáveis nesta tela, então o total deles vale para antes e depois
            decimal totalItens = existente.ProdutosNfe.Sum(i =>
                Math.Max(0, ((i.Quantidade ?? 0m) * (i.ValorUnitario ?? 0m)) - (i.ValorDesconto ?? 0m)));
            decimal totalAnterior = CalcularTotalNota(totalItens, existente);
            var condicaoAnterior = existente.IdCondPagamento;
            var emissaoAnterior = existente.DataEmissao?.Date;

            _context.Entry(existente).CurrentValues.SetValues(nfe);

            decimal totalNota = CalcularTotalNota(totalItens, existente);

            // Só refaz o Contas a Pagar se mudou algo que afeta as parcelas. Sem isso, corrigir
            // outro campo trocaria as parcelas combinadas pelas da condição como ela está hoje
            bool refazerParcelas = !existente.ContasPagar.Any()
                || totalNota != totalAnterior
                || existente.IdCondPagamento != condicaoAnterior
                || existente.DataEmissao?.Date != emissaoAnterior;

            if (!refazerParcelas)
            {
                await _context.SaveChangesAsync();
                return;
            }

            var novasContas = await GerarContasPagarAsync(existente, totalNota);

            // As parcelas novas usam a mesma chave das antigas: apaga primeiro e grava depois,
            // tudo na mesma transação
            await using var transacao = await _context.Database.BeginTransactionAsync();
            _context.ContasPagar.RemoveRange(existente.ContasPagar);
            await _context.SaveChangesAsync();
            _context.ContasPagar.AddRange(novasContas);
            await _context.SaveChangesAsync();
            await transacao.CommitAsync();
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

            var prodIdsAfetados = nfe.ProdutosNfe
                .Select(i => i.ProdCodigo)
                .Distinct()
                .ToList();

            // Estornar quantidade do estoque dos produtos
            foreach (var item in nfe.ProdutosNfe)
            {
                var prod = await _context.Produtos.FindAsync(item.ProdCodigo);
                if (prod != null)
                {
                    prod.Saldo = Math.Max(0, (prod.Saldo ?? 0) - (item.Quantidade ?? 0));
                }
            }

            // Exclusão e recálculo do custo na mesma transação: se algo falhar, nada é apagado
            await using var transacao = await _context.Database.BeginTransactionAsync();

            _context.ProdutosNfe.RemoveRange(nfe.ProdutosNfe);
            _context.ContasPagar.RemoveRange(nfe.ContasPagar);
            _context.Nfes.Remove(nfe);

            await _context.SaveChangesAsync();

            // Recalcular último preço de compra e custo médio ponderado a partir das compras restantes
            foreach (var prodId in prodIdsAfetados)
            {
                var prod = await _context.Produtos.FindAsync(prodId);
                if (prod == null) continue;

                var comprasRestantes = await _context.ProdutosNfe
                    .Include(pn => pn.Nfe)
                    .Where(pn => pn.ProdCodigo == prodId)
                    .OrderBy(pn => pn.Nfe!.DataSaida) // DataEntrada é [NotMapped]: a coluna gravada é nfe_data_saida
                    .ThenBy(pn => pn.Numero)
                    .ToListAsync();

                if (!comprasRestantes.Any())
                {
                    prod.PrecoCompra = 0m;
                    prod.CustoMedio = 0m;
                }
                else
                {
                    decimal saldoAcum = 0m;
                    decimal custoMedioAcum = 0m;
                    decimal ultimoPreco = 0m;

                    foreach (var reg in comprasRestantes)
                    {
                        decimal q = reg.Quantidade ?? 0m;
                        if (q <= 0) continue;

                        decimal vu = reg.ValorUnitario ?? 0m;
                        decimal vd = reg.ValorDesconto ?? 0m;
                        decimal sub = Math.Max(0m, (q * vu) - vd);
                        decimal novoSaldoAcum = saldoAcum + q;

                        custoMedioAcum = Math.Round(((saldoAcum * custoMedioAcum) + sub) / novoSaldoAcum, 2);
                        ultimoPreco = Math.Round(sub / q, 2);
                        if (ultimoPreco <= 0) ultimoPreco = vu;
                        saldoAcum = novoSaldoAcum;
                    }

                    prod.PrecoCompra = ultimoPreco;
                    prod.CustoMedio = custoMedioAcum;
                }
            }

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();
        }

        private static decimal CalcularTotalNota(decimal totalItens, Nfe nfe)
        {
            decimal totalNota = totalItens
                + (nfe.ValorFrete ?? 0m)
                + (nfe.ValorSeguro ?? 0m)
                + (nfe.OutrasDespAcessorias ?? 0m)
                - (nfe.ValorDesconto ?? 0m);

            return totalNota < 0 ? 0m : totalNota;
        }

        private static void ValidarValoresNaoNegativos(Nfe nfe)
        {
            if ((nfe.ValorFrete ?? 0m) < 0)
                throw new Exception("O valor do frete não pode ser negativo.");
            if ((nfe.ValorSeguro ?? 0m) < 0)
                throw new Exception("O valor do seguro não pode ser negativo.");
            if ((nfe.ValorDesconto ?? 0m) < 0)
                throw new Exception("O desconto da nota não pode ser negativo.");
            if ((nfe.OutrasDespAcessorias ?? 0m) < 0)
                throw new Exception("O valor de outras despesas não pode ser negativo.");
        }

        // Gera as parcelas do Contas a Pagar a partir da condição de pagamento.
        // Vencimento = data de emissão + dias da parcela; valor = total x percentual,
        // e a última parcela recebe a diferença do arredondamento.
        // Nota com total zero não gera contas a pagar.
        private async Task<List<ContasPagar>> GerarContasPagarAsync(Nfe nfe, decimal totalNota)
        {
            var contas = new List<ContasPagar>();
            if (totalNota <= 0) return contas;

            var dataBase = nfe.DataEmissao ?? DateTime.Today;

            var parcelasConfig = new List<CondicaoPagamentoParcela>();
            if (nfe.IdCondPagamento.HasValue && nfe.IdCondPagamento.Value > 0)
            {
                parcelasConfig = await _context.CondicoesPagamentoParcelas
                    .Where(p => p.IdCondPagamento == nfe.IdCondPagamento.Value)
                    .OrderBy(p => p.NumeroParcela)
                    .ToListAsync();
            }

            if (!parcelasConfig.Any())
            {
                // Sem condição ou sem parcelas cadastradas: parcela única à vista
                contas.Add(NovaConta(nfe, 1, dataBase, totalNota));
                return contas;
            }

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

                contas.Add(NovaConta(nfe, cfg.NumeroParcela > 0 ? cfg.NumeroParcela : (i + 1),
                    dataBase.AddDays(cfg.DiasVencimento), valorParcela));
            }

            return contas;
        }

        private static ContasPagar NovaConta(Nfe nfe, int parcela, DateTime vencimento, decimal valor) => new ContasPagar
        {
            Modelo = nfe.Modelo,
            Serie = nfe.Serie,
            Numero = nfe.Numero,
            FornCodigo = nfe.FornCodigo,
            Parcela = parcela,
            Vencimento = vencimento,
            Valor = valor
        };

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

        // Lista as formas ativas e, na edição, também a que a nota já usa, mesmo desativada
        public async Task<IEnumerable<FormaPagamento>> ObterFormasPagamentoAsync(int? idEmUso = null)
        {
            return await _context.FormasPagamento
                .Where(fp => fp.Ativo == 1 || fp.Id == idEmUso)
                .OrderBy(fp => fp.Descricao)
                .ToListAsync();
        }

        // Lista as condições ativas e, na edição, também a que a nota já usa, mesmo desativada
        public async Task<IEnumerable<CondicaoPagamento>> ObterCondicoesPagamentoAsync(int? idEmUso = null)
        {
            return await _context.CondicoesPagamento
                .Where(cp => cp.Ativo == 1 || cp.Id == idEmUso)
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
