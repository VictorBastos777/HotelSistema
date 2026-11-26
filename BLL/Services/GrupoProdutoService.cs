using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class GrupoProdutoService : IGrupoProdutoService
    {
        private readonly HotelDbContext _context;

        public GrupoProdutoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GrupoProduto>> ObterTodosAsync()
        {
            return await _context.GruposProduto
                .Include(g => g.Produtos)
                .OrderBy(g => g.Nome)
                .ToListAsync();
        }

        public async Task<GrupoProduto?> ObterPorIdAsync(int id)
        {
            return await _context.GruposProduto
                .Include(g => g.Produtos)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<GrupoProduto> AdicionarAsync(GrupoProduto grupo)
        {
            if (string.IsNullOrWhiteSpace(grupo.Nome))
            {
                throw new Exception("O nome do grupo de produtos é obrigatório.");
            }

            bool existe = await _context.GruposProduto.AnyAsync(g => g.Nome.ToLower() == grupo.Nome.Trim().ToLower());
            if (existe)
            {
                throw new Exception("Já existe um grupo cadastrado com este nome.");
            }

            _context.GruposProduto.Add(grupo);
            await _context.SaveChangesAsync();
            return grupo;
        }

        public async Task AtualizarAsync(GrupoProduto grupo)
        {
            bool existe = await _context.GruposProduto.AnyAsync(g => g.Id == grupo.Id);
            if (!existe)
            {
                throw new Exception("Grupo não encontrado para atualização.");
            }

            bool nomeDuplicado = await _context.GruposProduto.AnyAsync(g => g.Nome.ToLower() == grupo.Nome.Trim().ToLower() && g.Id != grupo.Id);
            if (nomeDuplicado)
            {
                throw new Exception("Já existe outro grupo cadastrado com este nome.");
            }

            _context.GruposProduto.Update(grupo);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var grupo = await _context.GruposProduto.FirstOrDefaultAsync(g => g.Id == id);
            if (grupo == null)
            {
                throw new Exception("Grupo não encontrado para exclusão.");
            }

            bool temProdutos = await _context.Produtos.AnyAsync(p => p.IdGrupo == id);
            if (temProdutos)
            {
                throw new Exception("Não é possível excluir este grupo pois existem produtos vinculados a ele.");
            }

            _context.GruposProduto.Remove(grupo);
            await _context.SaveChangesAsync();
        }
    }
}
