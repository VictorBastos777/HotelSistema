using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class CidadeService : ICidadeService
    {
        private readonly HotelDbContext _context;

        public CidadeService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cidade>> ObterTodosAsync()
        {
            return await _context.Cidades
                .Include(c => c.Estado)
                    .ThenInclude(e => e!.Pais)
                .ToListAsync();
        }

        public async Task<Cidade?> ObterPorIdAsync(int id)
        {
            return await _context.Cidades
                .Include(c => c.Estado)
                    .ThenInclude(e => e!.Pais)
                .FirstOrDefaultAsync(c => c.id == id);
        }

        public async Task<Cidade> AdicionarAsync(Cidade cidade)
        {
            // Regra: Impede duplicidade de cadastros idênticos (mesma cidade no mesmo estado).
            bool nomeExiste = await _context.Cidades.AnyAsync(c => c.nome == cidade.nome && c.EstadoId == cidade.EstadoId);
            if (nomeExiste)
            {
                throw new Exception("Já existe uma cidade cadastrada com este nome para o estado informado.");
            }

            _context.Cidades.Add(cidade);
            await _context.SaveChangesAsync();
            return cidade;
        }

        public async Task AtualizarAsync(Cidade cidade)
        {
            // Regra: Valida se o registro existe no banco antes de tentar atualizar.
            bool existe = await _context.Cidades.AnyAsync(c => c.id == cidade.id);
            if (!existe)
            {
                throw new Exception("Cidade não encontrada para atualização.");
            }

            // Regra: Impede a atualização para um nome que já pertence a outra cidade do mesmo estado.
            bool nomeExisteEmOutro = await _context.Cidades.AnyAsync(c => c.nome == cidade.nome && c.EstadoId == cidade.EstadoId && c.id != cidade.id);
            if (nomeExisteEmOutro)
            {
                throw new Exception("Já existe outra cidade cadastrada com este nome no estado informado.");
            }

            _context.Cidades.Update(cidade);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Valida se o registro existe no banco antes de tentar remover.
            var cidade = await _context.Cidades.FirstOrDefaultAsync(c => c.id == id);
            if (cidade == null)
            {
                throw new Exception("Cidade não encontrada para exclusão.");
            }

            int hospedes = await _context.Hospedes.CountAsync(h => h.IdCidade == id);
            int fornecedores = await _context.Fornecedores.CountAsync(f => f.IdCidade == id);
            int transportadoras = await _context.Transportadoras.CountAsync(t => t.IdCidade == id);

            var usos = new List<string>();
            if (hospedes > 0) usos.Add($"{hospedes} hóspede(s)");
            if (fornecedores > 0) usos.Add($"{fornecedores} fornecedor(es)");
            if (transportadoras > 0) usos.Add($"{transportadoras} transportadora(s)");
            if (usos.Count > 0)
            {
                throw new Exception($"ela está no cadastro de {string.Join(", ", usos)}.");
            }

            _context.Cidades.Remove(cidade);
            await _context.SalvarExclusaoAsync();
        }
    }
}
