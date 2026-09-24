using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class CategoriaQuartoService : ICategoriaQuartoService
    {
        private readonly HotelDbContext _context;

        public CategoriaQuartoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoriaQuarto>> ObterTodosAsync()
        {
            return await _context.CategoriasQuarto.ToListAsync();
        }

        public async Task<CategoriaQuarto?> ObterPorIdAsync(int id)
        {
            return await _context.CategoriasQuarto.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CategoriaQuarto> AdicionarAsync(CategoriaQuarto categoriaQuarto)
        {
            // Regra: Impede a criação de duas categorias com exatamente o mesmo nome.
            bool nomeExiste = await _context.CategoriasQuarto.AnyAsync(c => c.Nome == categoriaQuarto.Nome);
            if (nomeExiste)
            {
                throw new Exception("Já existe uma categoria de quarto cadastrada com este nome.");
            }

            _context.CategoriasQuarto.Add(categoriaQuarto);
            await _context.SaveChangesAsync();
            return categoriaQuarto;
        }

        public async Task AtualizarAsync(CategoriaQuarto categoriaQuarto)
        {
            // Regra: Valida se o registro existe no banco antes de tentar atualizar.
            bool existe = await _context.CategoriasQuarto.AnyAsync(c => c.Id == categoriaQuarto.Id);
            if (!existe)
            {
                throw new Exception("Categoria de quarto não encontrada para atualização.");
            }

            // Regra: Impede a atualização para um nome que já pertence a outra categoria.
            bool nomeExisteEmOutro = await _context.CategoriasQuarto.AnyAsync(c => c.Nome == categoriaQuarto.Nome && c.Id != categoriaQuarto.Id);
            if (nomeExisteEmOutro)
            {
                throw new Exception("Já existe outra categoria de quarto cadastrada com este nome.");
            }

            _context.CategoriasQuarto.Update(categoriaQuarto);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Valida se o registro existe no banco antes de tentar remover.
            var categoriaQuarto = await _context.CategoriasQuarto.FirstOrDefaultAsync(c => c.Id == id);
            if (categoriaQuarto == null)
            {
                throw new Exception("Categoria de quarto não encontrada para exclusão.");
            }

            _context.CategoriasQuarto.Remove(categoriaQuarto);
            await _context.SaveChangesAsync();
        }
    }
}
