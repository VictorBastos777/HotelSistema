using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class PaisService : IPaisService
    {
        private readonly HotelDbContext _context;

        public PaisService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pais>> ObterTodosAsync()
        {
            return await _context.Paises
                .Include(p => p.Estados)
                .ToListAsync();
        }

        public async Task<Pais?> ObterPorIdAsync(int id)
        {
            return await _context.Paises
                .Include(p => p.Estados)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pais> AdicionarAsync(Pais pais)
        {
            // Regra: Impede duplicidade de cadastros idênticos (mesmo nome de país).
            bool nomeExiste = await _context.Paises.AnyAsync(p => p.Nome == pais.Nome);
            if (nomeExiste)
            {
                throw new Exception("Já existe um país cadastrado com este nome.");
            }

            _context.Paises.Add(pais);
            await _context.SaveChangesAsync();
            return pais;
        }

        public async Task AtualizarAsync(Pais pais)
        {
            // Regra: Valida se o registro existe no banco antes de tentar atualizar.
            bool existe = await _context.Paises.AnyAsync(p => p.Id == pais.Id);
            if (!existe)
            {
                throw new Exception("País não encontrado para atualização.");
            }

            // Regra: Impede a atualização para um nome que já pertence a outro país.
            bool nomeExisteEmOutro = await _context.Paises.AnyAsync(p => p.Nome == pais.Nome && p.Id != pais.Id);
            if (nomeExisteEmOutro)
            {
                throw new Exception("Já existe outro país cadastrado com este nome.");
            }

            _context.Paises.Update(pais);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Valida se o registro existe no banco antes de tentar remover.
            var pais = await _context.Paises.FirstOrDefaultAsync(p => p.Id == id);
            if (pais == null)
            {
                throw new Exception("País não encontrado para exclusão.");
            }

            int estados = await _context.Estados.CountAsync(e => e.PaisId == id);
            if (estados > 0)
            {
                throw new Exception($"ele tem {estados} estado(s) cadastrado(s).");
            }

            _context.Paises.Remove(pais);
            await _context.SalvarExclusaoAsync();
        }
    }
}
