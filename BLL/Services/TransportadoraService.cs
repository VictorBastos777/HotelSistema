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
    public class TransportadoraService : ITransportadoraService
    {
        private readonly HotelDbContext _context;

        public TransportadoraService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transportadora>> ObterTodosAsync()
        {
            return await _context.Transportadoras
                .Include(t => t.Cidade)
                    .ThenInclude(c => c!.Estado)
                .OrderBy(t => t.RazaoSocial)
                .ToListAsync();
        }

        public async Task<Transportadora?> ObterPorIdAsync(int id)
        {
            return await _context.Transportadoras
                .Include(t => t.Cidade)
                    .ThenInclude(c => c!.Estado)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Transportadora> AdicionarAsync(Transportadora transportadora)
        {
            if (string.IsNullOrWhiteSpace(transportadora.RazaoSocial))
            {
                throw new Exception("A razão social / nome da transportadora é obrigatória.");
            }

            transportadora.RazaoSocial = transportadora.RazaoSocial.Trim();
            transportadora.NomeFantasia = transportadora.NomeFantasia?.Trim();
            transportadora.CnpjCpf = transportadora.CnpjCpf?.Trim();
            transportadora.InscricaoEstadual = transportadora.InscricaoEstadual?.Trim();
            transportadora.Email = transportadora.Email?.Trim();
            transportadora.Telefone = transportadora.Telefone?.Trim();
            transportadora.Site = transportadora.Site?.Trim();
            transportadora.Endereco = transportadora.Endereco?.Trim();
            transportadora.Numero = transportadora.Numero?.Trim();
            transportadora.Complemento = transportadora.Complemento?.Trim();
            transportadora.Bairro = transportadora.Bairro?.Trim();
            transportadora.Cep = transportadora.Cep?.Trim();

            _context.Transportadoras.Add(transportadora);
            await _context.SaveChangesAsync();
            return transportadora;
        }

        public async Task AtualizarAsync(Transportadora transportadora)
        {
            if (string.IsNullOrWhiteSpace(transportadora.RazaoSocial))
            {
                throw new Exception("A razão social / nome da transportadora é obrigatória.");
            }

            var existente = await _context.Transportadoras.FirstOrDefaultAsync(t => t.Id == transportadora.Id);
            if (existente == null)
            {
                throw new Exception("Transportadora não encontrada para atualização.");
            }

            existente.RazaoSocial = transportadora.RazaoSocial.Trim();
            existente.NomeFantasia = transportadora.NomeFantasia?.Trim();
            existente.TipoPessoa = transportadora.TipoPessoa;
            existente.CnpjCpf = transportadora.CnpjCpf?.Trim();
            existente.InscricaoEstadual = transportadora.InscricaoEstadual?.Trim();
            existente.Ativo = transportadora.Ativo;
            existente.Email = transportadora.Email?.Trim();
            existente.Telefone = transportadora.Telefone?.Trim();
            existente.Site = transportadora.Site?.Trim();
            existente.Endereco = transportadora.Endereco?.Trim();
            existente.Numero = transportadora.Numero?.Trim();
            existente.Complemento = transportadora.Complemento?.Trim();
            existente.Bairro = transportadora.Bairro?.Trim();
            existente.Cep = transportadora.Cep?.Trim();
            existente.IdCidade = transportadora.IdCidade;

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var transportadora = await _context.Transportadoras.FirstOrDefaultAsync(t => t.Id == id);
            if (transportadora == null)
            {
                throw new Exception("Transportadora não encontrada para exclusão.");
            }

            bool temCompras = await _context.Nfes.AnyAsync(n => n.TranspCodigo == id);
            if (temCompras)
            {
                throw new Exception("Não é possível excluir esta transportadora pois existem compras / fretes vinculados a ela.");
            }

            bool temVeiculos = await _context.Veiculos.AnyAsync(v => v.TranspCodigo == id);
            if (temVeiculos)
            {
                throw new Exception("Não é possível excluir esta transportadora pois existem veículos vinculados a ela.");
            }

            _context.Transportadoras.Remove(transportadora);
            await _context.SaveChangesAsync();
        }
    }
}
