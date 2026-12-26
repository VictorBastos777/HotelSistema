using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly HotelDbContext _context;

        public ProdutoService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> ObterTodosAsync()
        {
            return await _context.Produtos
                .Include(p => p.Marca)
                .Include(p => p.Grupo)
                .Include(p => p.UnidadeMedida)
                .OrderBy(p => p.Descricao)
                .ToListAsync();
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            return await _context.Produtos
                .Include(p => p.Marca)
                .Include(p => p.Grupo)
                .Include(p => p.UnidadeMedida)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Produto> AdicionarAsync(Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Descricao))
            {
                throw new Exception("A descrição do produto é obrigatória.");
            }

            // Validação de código de barras duplicado caso seja preenchido
            if (!string.IsNullOrWhiteSpace(produto.CodigoBarras))
            {
                bool codigoExiste = await _context.Produtos.AnyAsync(p => p.CodigoBarras == produto.CodigoBarras);
                if (codigoExiste)
                {
                    throw new Exception("Já existe outro produto cadastrado com este Código de Barras.");
                }
            }

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task AtualizarAsync(Produto produto)
        {
            var existente = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == produto.Id);
            if (existente == null)
            {
                throw new Exception("Produto não encontrado para atualização.");
            }

            if (!string.IsNullOrWhiteSpace(produto.CodigoBarras))
            {
                bool codigoExisteEmOutro = await _context.Produtos.AnyAsync(p => p.CodigoBarras == produto.CodigoBarras && p.Id != produto.Id);
                if (codigoExisteEmOutro)
                {
                    throw new Exception("Já existe outro produto cadastrado com este Código de Barras.");
                }
            }

            // Atualiza apenas dados cadastrais e preço de venda;
            // PrecoCompra, CustoMedio e Saldo são controlados pelas Compras.
            existente.Descricao = produto.Descricao;
            existente.CodigoBarras = produto.CodigoBarras;
            existente.IdMarca = produto.IdMarca;
            existente.IdGrupo = produto.IdGrupo;
            existente.IdUnidade = produto.IdUnidade;
            existente.PesoBruto = produto.PesoBruto;
            existente.PesoLiquido = produto.PesoLiquido;
            existente.PrecoVenda = produto.PrecoVenda;

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
            if (produto == null)
            {
                throw new Exception("Produto não encontrado para exclusão.");
            }

            int compras = await _context.ProdutosNfe.CountAsync(i => i.ProdCodigo == id);
            if (compras > 0)
            {
                throw new Exception(compras == 1
                    ? "ele aparece em 1 compra (NF-e) já lançada."
                    : $"ele aparece em {compras} compras (NF-e) já lançadas.");
            }

            _context.Produtos.Remove(produto);
            await _context.SalvarExclusaoAsync();
        }
    }
}
