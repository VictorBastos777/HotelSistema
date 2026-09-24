using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class QuartoService : IQuartoService
    {
        private readonly HotelDbContext _context;

        public QuartoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Quarto>> ObterTodosAsync()
        {
            return await _context.Quartos.ToListAsync();
        }

        public async Task<Quarto?> ObterPorIdAsync(int id)
        {
            return await _context.Quartos.FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<Quarto> AdicionarAsync(Quarto quarto)
        {
            // Regra: Verifica se já não existe um quarto com o mesmo número cadastrado.
            bool numeroExiste = await _context.Quartos.AnyAsync(q => q.Numero == quarto.Numero);
            if (numeroExiste)
            {
                throw new Exception("Já existe um quarto cadastrado com este número.");
            }

            _context.Quartos.Add(quarto);
            await _context.SaveChangesAsync();
            return quarto;
        }

        public async Task AtualizarAsync(Quarto quarto)
        {
            // Regra: Verifica se o registro realmente existe antes de executar a atualização no banco.
            bool existe = await _context.Quartos.AnyAsync(q => q.Id == quarto.Id);
            if (!existe)
            {
                throw new Exception("Quarto não encontrado para atualização.");
            }

            // Regra: Verifica se o número do quarto já não pertence a outro registro diferente.
            bool numeroExisteEmOutro = await _context.Quartos.AnyAsync(q => q.Numero == quarto.Numero && q.Id != quarto.Id);
            if (numeroExisteEmOutro)
            {
                throw new Exception("Já existe outro quarto cadastrado com este número.");
            }

            _context.Quartos.Update(quarto);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Verifica se o registro realmente existe antes de executar a exclusão no banco.
            var quarto = await _context.Quartos.FirstOrDefaultAsync(q => q.Id == id);
            if (quarto == null)
            {
                throw new Exception("Quarto não encontrado para exclusão.");
            }

            _context.Quartos.Remove(quarto);
            await _context.SaveChangesAsync();
        }
    }
}
