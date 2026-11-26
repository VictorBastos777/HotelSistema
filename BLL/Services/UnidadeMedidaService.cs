using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class UnidadeMedidaService : IUnidadeMedidaService
    {
        private readonly HotelDbContext _context;

        public UnidadeMedidaService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UnidadeMedida>> ObterTodosAsync()
        {
            return await _context.UnidadesMedida
                .OrderBy(u => u.Sigla)
                .ToListAsync();
        }

        public async Task<UnidadeMedida?> ObterPorIdAsync(int id)
        {
            return await _context.UnidadesMedida
                .Include(u => u.Produtos)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<UnidadeMedida> AdicionarAsync(UnidadeMedida unidade)
        {
            if (string.IsNullOrWhiteSpace(unidade.Sigla))
            {
                throw new Exception("A sigla da unidade de medida é obrigatória.");
            }

            bool existe = await _context.UnidadesMedida.AnyAsync(u => u.Sigla.ToUpper() == unidade.Sigla.Trim().ToUpper());
            if (existe)
            {
                throw new Exception("Já existe uma unidade de medida cadastrada com esta sigla.");
            }

            unidade.Sigla = unidade.Sigla.Trim().ToUpper();
            _context.UnidadesMedida.Add(unidade);
            await _context.SaveChangesAsync();
            return unidade;
        }

        public async Task AtualizarAsync(UnidadeMedida unidade)
        {
            bool existe = await _context.UnidadesMedida.AnyAsync(u => u.Id == unidade.Id);
            if (!existe)
            {
                throw new Exception("Unidade de medida não encontrada para atualização.");
            }

            unidade.Sigla = unidade.Sigla.Trim().ToUpper();
            bool siglaDuplicada = await _context.UnidadesMedida.AnyAsync(u => u.Sigla == unidade.Sigla && u.Id != unidade.Id);
            if (siglaDuplicada)
            {
                throw new Exception("Já existe outra unidade de medida cadastrada com esta sigla.");
            }

            _context.UnidadesMedida.Update(unidade);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var unidade = await _context.UnidadesMedida.FirstOrDefaultAsync(u => u.Id == id);
            if (unidade == null)
            {
                throw new Exception("Unidade de medida não encontrada para exclusão.");
            }

            bool temProdutos = await _context.Produtos.AnyAsync(p => p.IdUnidade == id);
            if (temProdutos)
            {
                throw new Exception("Não é possível excluir esta unidade pois existem produtos vinculados a ela.");
            }

            _context.UnidadesMedida.Remove(unidade);
            await _context.SaveChangesAsync();
        }
    }
}
