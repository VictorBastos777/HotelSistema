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
    public class FormaPagamentoService : IFormaPagamentoService
    {
        private readonly HotelDbContext _context;

        public FormaPagamentoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FormaPagamento>> ObterTodosAsync()
        {
            return await _context.FormasPagamento
                .Include(f => f.Nfes)
                .OrderBy(f => f.Descricao)
                .ToListAsync();
        }

        public async Task<IEnumerable<FormaPagamento>> ObterAtivosAsync()
        {
            return await _context.FormasPagamento
                .Where(f => f.Ativo == 1)
                .OrderBy(f => f.Descricao)
                .ToListAsync();
        }

        public async Task<FormaPagamento?> ObterPorIdAsync(int id)
        {
            return await _context.FormasPagamento
                .Include(f => f.Nfes)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<FormaPagamento> AdicionarAsync(FormaPagamento formaPagamento)
        {
            if (string.IsNullOrWhiteSpace(formaPagamento.Descricao))
            {
                throw new Exception("A descrição da forma de pagamento é obrigatória.");
            }

            formaPagamento.Descricao = formaPagamento.Descricao.Trim();

            bool existe = await _context.FormasPagamento
                .AnyAsync(f => f.Descricao.ToLower() == formaPagamento.Descricao.ToLower());
            if (existe)
            {
                throw new Exception("Já existe uma forma de pagamento cadastrada com esta descrição.");
            }

            _context.FormasPagamento.Add(formaPagamento);
            await _context.SaveChangesAsync();
            return formaPagamento;
        }

        public async Task AtualizarAsync(FormaPagamento formaPagamento)
        {
            if (string.IsNullOrWhiteSpace(formaPagamento.Descricao))
            {
                throw new Exception("A descrição da forma de pagamento é obrigatória.");
            }

            var existente = await _context.FormasPagamento.FirstOrDefaultAsync(f => f.Id == formaPagamento.Id);
            if (existente == null)
            {
                throw new Exception("Forma de pagamento não encontrada para atualização.");
            }

            var descNormalizada = formaPagamento.Descricao.Trim();
            bool duplicada = await _context.FormasPagamento
                .AnyAsync(f => f.Descricao.ToLower() == descNormalizada.ToLower() && f.Id != formaPagamento.Id);
            if (duplicada)
            {
                throw new Exception("Já existe outra forma de pagamento cadastrada com esta descrição.");
            }

            existente.Descricao = descNormalizada;
            existente.Ativo = formaPagamento.Ativo;

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var formaPagamento = await _context.FormasPagamento.FirstOrDefaultAsync(f => f.Id == id);
            if (formaPagamento == null)
            {
                throw new Exception("Forma de pagamento não encontrada para exclusão.");
            }

            bool temCompras = await _context.Nfes.AnyAsync(n => n.IdFormaPagamento == id);
            if (temCompras)
            {
                throw new Exception("Não é possível excluir esta forma de pagamento pois existem compras (NF-e) vinculadas a ela.");
            }

            // A forma de pagamento não fica mais nas parcelas da condição; limpa referências
            // antigas gravadas antes dessa mudança para não violar a chave estrangeira.
            await _context.CondicoesPagamentoParcelas
                .Where(p => p.IdFormaPagamento == id)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.IdFormaPagamento, (int?)null));

            _context.FormasPagamento.Remove(formaPagamento);
            await _context.SaveChangesAsync();
        }
    }
}
