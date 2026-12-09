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
    public class CondicaoPagamentoService : ICondicaoPagamentoService
    {
        private readonly HotelDbContext _context;

        public CondicaoPagamentoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CondicaoPagamento>> ObterTodosAsync()
        {
            return await _context.CondicoesPagamento
                .Include(c => c.Parcelas)
                    .ThenInclude(p => p.FormaPagamento)
                .OrderBy(c => c.Descricao)
                .ToListAsync();
        }

        public async Task<CondicaoPagamento?> ObterPorIdAsync(int id)
        {
            return await _context.CondicoesPagamento
                .Include(c => c.Parcelas)
                    .ThenInclude(p => p.FormaPagamento)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CondicaoPagamento> AdicionarAsync(CondicaoPagamento condicao)
        {
            if (string.IsNullOrWhiteSpace(condicao.Descricao))
            {
                throw new Exception("A descrição da condição de pagamento é obrigatória.");
            }

            condicao.Descricao = condicao.Descricao.Trim();

            bool existe = await _context.CondicoesPagamento
                .AnyAsync(c => c.Descricao.ToLower() == condicao.Descricao.ToLower());
            if (existe)
            {
                throw new Exception("Já existe uma condição de pagamento cadastrada com esta descrição.");
            }

            PrepararEValidarParcelas(condicao);

            _context.CondicoesPagamento.Add(condicao);
            await _context.SaveChangesAsync();
            return condicao;
        }

        public async Task AtualizarAsync(CondicaoPagamento condicao)
        {
            if (string.IsNullOrWhiteSpace(condicao.Descricao))
            {
                throw new Exception("A descrição da condição de pagamento é obrigatória.");
            }

            var existente = await _context.CondicoesPagamento
                .Include(c => c.Parcelas)
                .FirstOrDefaultAsync(c => c.Id == condicao.Id);

            if (existente == null)
            {
                throw new Exception("Condição de pagamento não encontrada para atualização.");
            }

            var descNormalizada = condicao.Descricao.Trim();
            bool descricaoExisteEmOutro = await _context.CondicoesPagamento
                .AnyAsync(c => c.Descricao.ToLower() == descNormalizada.ToLower() && c.Id != condicao.Id);
            if (descricaoExisteEmOutro)
            {
                throw new Exception("Já existe outra condição de pagamento cadastrada com esta descrição.");
            }

            PrepararEValidarParcelas(condicao);

            existente.Descricao = descNormalizada;
            existente.QtdParcelas = condicao.QtdParcelas;
            existente.Desconto = condicao.Desconto;
            existente.Multa = condicao.Multa;
            existente.Juros = condicao.Juros;
            existente.Ativo = condicao.Ativo;

            if (existente.Parcelas.Any())
            {
                _context.CondicoesPagamentoParcelas.RemoveRange(existente.Parcelas);
            }

            foreach (var p in condicao.Parcelas.OrderBy(x => x.NumeroParcela))
            {
                _context.CondicoesPagamentoParcelas.Add(new CondicaoPagamentoParcela
                {
                    IdCondPagamento = existente.Id,
                    NumeroParcela = p.NumeroParcela,
                    Percentual = p.Percentual,
                    DiasVencimento = p.DiasVencimento,
                    IdFormaPagamento = p.IdFormaPagamento > 0 ? p.IdFormaPagamento : null
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var condicao = await _context.CondicoesPagamento
                .Include(c => c.Parcelas)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (condicao == null)
            {
                throw new Exception("Condição de pagamento não encontrada para exclusão.");
            }

            bool temCompras = await _context.Nfes.AnyAsync(n => n.IdCondPagamento == id);
            bool temFornecedores = await _context.Fornecedores.AnyAsync(f => f.IdCondPagamento == id);
            bool temHospedes = await _context.Hospedes.AnyAsync(h => h.IdCondicaoPagamento == id);

            if (temCompras || temFornecedores || temHospedes)
            {
                throw new Exception("Não é possível excluir esta condição de pagamento pois existem registros vinculados a ela (compras, fornecedores ou hóspedes).");
            }

            if (condicao.Parcelas.Any())
            {
                _context.CondicoesPagamentoParcelas.RemoveRange(condicao.Parcelas);
            }

            _context.CondicoesPagamento.Remove(condicao);
            await _context.SaveChangesAsync();
        }

        private static void PrepararEValidarParcelas(CondicaoPagamento condicao)
        {
            if (condicao.QtdParcelas < 1)
            {
                condicao.QtdParcelas = 1;
            }

            if (condicao.Parcelas == null || !condicao.Parcelas.Any())
            {
                condicao.Parcelas = new List<CondicaoPagamentoParcela>();
                decimal percBase = Math.Round(100m / condicao.QtdParcelas, 2);
                decimal acum = 0m;

                for (int i = 1; i <= condicao.QtdParcelas; i++)
                {
                    decimal perc = (i == condicao.QtdParcelas) ? (100m - acum) : percBase;
                    acum += perc;
                    condicao.Parcelas.Add(new CondicaoPagamentoParcela
                    {
                        NumeroParcela = i,
                        Percentual = perc,
                        DiasVencimento = i * 30,
                        IdFormaPagamento = null
                    });
                }
            }
            else
            {
                var listaOrdenada = condicao.Parcelas.OrderBy(p => p.NumeroParcela).ToList();
                decimal somaPercentual = 0m;

                for (int i = 0; i < listaOrdenada.Count; i++)
                {
                    listaOrdenada[i].NumeroParcela = i + 1;
                    if (listaOrdenada[i].Percentual <= 0)
                    {
                        throw new Exception($"O percentual da parcela {i + 1} deve ser maior que zero.");
                    }
                    if (listaOrdenada[i].DiasVencimento < 0)
                    {
                        throw new Exception($"Os dias da parcela {i + 1} não podem ser negativos.");
                    }
                    if (listaOrdenada[i].IdFormaPagamento <= 0)
                    {
                        listaOrdenada[i].IdFormaPagamento = null;
                    }
                    somaPercentual += listaOrdenada[i].Percentual;
                }

                if (Math.Abs(somaPercentual - 100m) > 0.05m)
                {
                    throw new Exception($"A soma dos percentuais das parcelas deve ser exatamente 100% (atual: {somaPercentual:N2}%).");
                }

                condicao.QtdParcelas = listaOrdenada.Count;
                condicao.Parcelas = listaOrdenada;
            }
        }
    }
}
