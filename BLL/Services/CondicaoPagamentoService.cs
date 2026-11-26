using System;
using System.Collections.Generic;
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
            return await _context.CondicoesPagamento.Include(c => c.Parcelas).ToListAsync();
        }

        public async Task<CondicaoPagamento?> ObterPorIdAsync(int id)
        {
            return await _context.CondicoesPagamento.Include(c => c.Parcelas).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CondicaoPagamento> AdicionarAsync(CondicaoPagamento condicao)
        {
            bool existe = await _context.CondicoesPagamento.AnyAsync(c => c.Descricao == condicao.Descricao);
            if (existe)
            {
                throw new Exception("Já existe uma condição de pagamento com esta descrição.");
            }

            _context.CondicoesPagamento.Add(condicao);
            await _context.SaveChangesAsync();
            return condicao;
        }

        public async Task AtualizarAsync(CondicaoPagamento condicao)
        {
            bool existe = await _context.CondicoesPagamento.AnyAsync(c => c.Id == condicao.Id);
            if (!existe)
            {
                throw new Exception("Condição de pagamento não encontrada para atualização.");
            }

            bool descricaoExisteEmOutro = await _context.CondicoesPagamento.AnyAsync(c => c.Descricao == condicao.Descricao && c.Id != condicao.Id);
            if (descricaoExisteEmOutro)
            {
                throw new Exception("Já existe outra condição de pagamento com esta descrição.");
            }

            _context.CondicoesPagamento.Update(condicao);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var condicao = await _context.CondicoesPagamento.FirstOrDefaultAsync(c => c.Id == id);
            if (condicao == null)
            {
                throw new Exception("Condição de pagamento não encontrada para exclusão.");
            }

            _context.CondicoesPagamento.Remove(condicao);
            await _context.SaveChangesAsync();
        }
    }
}
