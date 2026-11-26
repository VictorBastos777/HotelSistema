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
    public class FornecedorService : IFornecedorService
    {
        private readonly HotelDbContext _context;

        public FornecedorService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Fornecedor>> ObterTodosAsync()
        {
            return await _context.Fornecedores
                .Include(f => f.Cidade)
                    .ThenInclude(c => c!.Estado)
                .OrderBy(f => f.RazaoSocial)
                .ToListAsync();
        }

        public async Task<Fornecedor?> ObterPorIdAsync(int id)
        {
            return await _context.Fornecedores
                .Include(f => f.Cidade)
                    .ThenInclude(c => c!.Estado)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Fornecedor> AdicionarAsync(Fornecedor fornecedor)
        {
            if (string.IsNullOrWhiteSpace(fornecedor.RazaoSocial))
            {
                throw new Exception("A razão social / nome do fornecedor é obrigatória.");
            }

            fornecedor.RazaoSocial = fornecedor.RazaoSocial.Trim();
            fornecedor.NomeFantasia = fornecedor.NomeFantasia?.Trim();
            fornecedor.Cnpj = fornecedor.Cnpj?.Trim();
            fornecedor.InscricaoEstadual = fornecedor.InscricaoEstadual?.Trim();
            fornecedor.Email = fornecedor.Email?.Trim();
            fornecedor.Telefone = fornecedor.Telefone?.Trim();
            fornecedor.Site = fornecedor.Site?.Trim();
            fornecedor.Endereco = fornecedor.Endereco?.Trim();
            fornecedor.Numero = fornecedor.Numero?.Trim();
            fornecedor.Complemento = fornecedor.Complemento?.Trim();
            fornecedor.Bairro = fornecedor.Bairro?.Trim();
            fornecedor.Cep = fornecedor.Cep?.Trim();

            _context.Fornecedores.Add(fornecedor);
            await _context.SaveChangesAsync();
            return fornecedor;
        }

        public async Task AtualizarAsync(Fornecedor fornecedor)
        {
            if (string.IsNullOrWhiteSpace(fornecedor.RazaoSocial))
            {
                throw new Exception("A razão social / nome do fornecedor é obrigatória.");
            }

            var existente = await _context.Fornecedores.FirstOrDefaultAsync(f => f.Id == fornecedor.Id);
            if (existente == null)
            {
                throw new Exception("Fornecedor não encontrado para atualização.");
            }

            existente.RazaoSocial = fornecedor.RazaoSocial.Trim();
            existente.NomeFantasia = fornecedor.NomeFantasia?.Trim();
            existente.TipoPessoa = fornecedor.TipoPessoa;
            existente.Cnpj = fornecedor.Cnpj?.Trim();
            existente.InscricaoEstadual = fornecedor.InscricaoEstadual?.Trim();
            existente.SubstituicaoTributaria = fornecedor.SubstituicaoTributaria?.Trim();
            existente.Email = fornecedor.Email?.Trim();
            existente.Telefone = fornecedor.Telefone?.Trim();
            existente.Site = fornecedor.Site?.Trim();
            existente.Endereco = fornecedor.Endereco?.Trim();
            existente.Numero = fornecedor.Numero?.Trim();
            existente.Complemento = fornecedor.Complemento?.Trim();
            existente.Bairro = fornecedor.Bairro?.Trim();
            existente.Cep = fornecedor.Cep?.Trim();
            existente.IdCidade = fornecedor.IdCidade;

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var fornecedor = await _context.Fornecedores.FirstOrDefaultAsync(f => f.Id == id);
            if (fornecedor == null)
            {
                throw new Exception("Fornecedor não encontrado para exclusão.");
            }

            bool temCompras = await _context.Nfes.AnyAsync(n => n.FornCodigo == id);
            if (temCompras)
            {
                throw new Exception("Não é possível excluir este fornecedor pois existem compras / NF-e registradas vinculadas a ele.");
            }

            _context.Fornecedores.Remove(fornecedor);
            await _context.SaveChangesAsync();
        }
    }
}
