using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class MarcaService : IMarcaService
    {
        private readonly HotelDbContext _context;

        public MarcaService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Marca>> ObterTodosAsync()
        {
            return await _context.Marcas
                .Include(m => m.Produtos)
                .Include(m => m.Modelos)
                .OrderBy(m => m.Nome)
                .ToListAsync();
        }

        public async Task<Marca?> ObterPorIdAsync(int id)
        {
            return await _context.Marcas
                .Include(m => m.Produtos)
                .Include(m => m.Modelos)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Marca> AdicionarAsync(Marca marca)
        {
            if (string.IsNullOrWhiteSpace(marca.Nome))
            {
                throw new Exception("O nome da marca é obrigatório.");
            }

            bool existe = await _context.Marcas.AnyAsync(m => m.Nome.ToLower() == marca.Nome.Trim().ToLower());
            if (existe)
            {
                throw new Exception("Já existe uma marca cadastrada com este nome.");
            }

            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();
            return marca;
        }

        public async Task AtualizarAsync(Marca marca)
        {
            bool existe = await _context.Marcas.AnyAsync(m => m.Id == marca.Id);
            if (!existe)
            {
                throw new Exception("Marca não encontrada para atualização.");
            }

            bool nomeDuplicado = await _context.Marcas.AnyAsync(m => m.Nome.ToLower() == marca.Nome.Trim().ToLower() && m.Id != marca.Id);
            if (nomeDuplicado)
            {
                throw new Exception("Já existe outra marca cadastrada com este nome.");
            }

            _context.Marcas.Update(marca);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var marca = await _context.Marcas.FirstOrDefaultAsync(m => m.Id == id);
            if (marca == null)
            {
                throw new Exception("Marca não encontrada para exclusão.");
            }

            bool temProdutos = await _context.Produtos.AnyAsync(p => p.IdMarca == id);
            if (temProdutos)
            {
                throw new Exception("Não é possível excluir esta marca pois existem produtos vinculados a ela.");
            }

            bool temModelos = await _context.Modelos.AnyAsync(m => m.IdMarca == id);
            if (temModelos)
            {
                throw new Exception("Não é possível excluir esta marca pois existem modelos vinculados a ela.");
            }

            _context.Marcas.Remove(marca);
            await _context.SaveChangesAsync();
        }
    }
}
