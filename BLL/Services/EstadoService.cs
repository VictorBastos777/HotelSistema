using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class EstadoService : IEstadoService
    {
        private readonly HotelDbContext _context;

        public EstadoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Estado>> ObterTodosAsync()
        {
            return await _context.Estados
                .Include(e => e.Pais)
                .Include(e => e.Cidades)
                .ToListAsync();
        }

        public async Task<Estado?> ObterPorIdAsync(int id)
        {
            return await _context.Estados
                .Include(e => e.Pais)
                .Include(e => e.Cidades)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Estado> AdicionarAsync(Estado estado)
        {
            // Regra: Impede duplicidade de cadastros idênticos (mesmo nome no mesmo país).
            bool nomeExiste = await _context.Estados.AnyAsync(e => e.Nome == estado.Nome && e.PaisId == estado.PaisId);
            if (nomeExiste)
            {
                throw new Exception("Já existe um estado cadastrado com este nome para o país informado.");
            }

            _context.Estados.Add(estado);
            await _context.SaveChangesAsync();
            return estado;
        }

        public async Task AtualizarAsync(Estado estado)
        {
            // Regra: Valida se o registro existe no banco antes de tentar atualizar.
            bool existe = await _context.Estados.AnyAsync(e => e.Id == estado.Id);
            if (!existe)
            {
                throw new Exception("Estado não encontrado para atualização.");
            }

            // Regra: Impede a atualização para um nome que já pertence a outro estado do mesmo país.
            bool nomeExisteEmOutro = await _context.Estados.AnyAsync(e => e.Nome == estado.Nome && e.PaisId == estado.PaisId && e.Id != estado.Id);
            if (nomeExisteEmOutro)
            {
                throw new Exception("Já existe outro estado cadastrado com este nome no país informado.");
            }

            _context.Estados.Update(estado);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Valida se o registro existe no banco antes de tentar remover.
            var estado = await _context.Estados.FirstOrDefaultAsync(e => e.Id == id);
            if (estado == null)
            {
                throw new Exception("Estado não encontrado para exclusão.");
            }

            int cidades = await _context.Cidades.CountAsync(c => c.EstadoId == id);
            if (cidades > 0)
            {
                throw new Exception($"ele tem {cidades} cidade(s) cadastrada(s).");
            }

            _context.Estados.Remove(estado);
            await _context.SalvarExclusaoAsync();
        }
    }
}
