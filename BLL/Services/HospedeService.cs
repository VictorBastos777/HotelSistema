using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class HospedeService : IHospedeService
    {
        private readonly HotelDbContext _context;

        public HospedeService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Hospede>> ObterTodosAsync()
        {
            return await _context.Hospedes
                .Include(h => h.Cidade)
                    .ThenInclude(c => c!.Estado)
                .Include(h => h.CondicaoPagamento)
                .ToListAsync();
        }

        public async Task<Hospede?> ObterPorIdAsync(int id)
        {
            return await _context.Hospedes
                .Include(h => h.Cidade)
                    .ThenInclude(c => c!.Estado)
                .Include(h => h.CondicaoPagamento)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<Hospede> AdicionarAsync(Hospede hospede)
        {
            // Regra: Verifica se já não existe outro hóspede com o mesmo CPF cadastrado antes de inserir no banco.
            bool cpfExiste = await _context.Hospedes.AnyAsync(h => h.CpfPassaporte == hospede.CpfPassaporte);
            if (cpfExiste)
            {
                throw new Exception("Já existe um hóspede cadastrado com este CPF/Passaporte.");
            }

            _context.Hospedes.Add(hospede);
            await _context.SaveChangesAsync();
            return hospede;
        }

        public async Task AtualizarAsync(Hospede hospede)
        {
            // Regra: Verifica se o registro realmente existe antes de executar a atualização no banco.
            bool existe = await _context.Hospedes.AnyAsync(h => h.Id == hospede.Id);
            if (!existe)
            {
                throw new Exception("Hóspede não encontrado para atualização.");
            }

            // Regra: Verifica se o novo CPF já não pertence a outro hóspede diferente.
            bool cpfExisteEmOutro = await _context.Hospedes.AnyAsync(h => h.CpfPassaporte == hospede.CpfPassaporte && h.Id != hospede.Id);
            if (cpfExisteEmOutro)
            {
                throw new Exception("Já existe outro hóspede cadastrado com este CPF/Passaporte.");
            }

            _context.Hospedes.Update(hospede);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Verifica se o registro realmente existe antes de executar a exclusão no banco.
            var hospede = await _context.Hospedes.FirstOrDefaultAsync(h => h.Id == id);
            if (hospede == null)
            {
                throw new Exception("Hóspede não encontrado para exclusão.");
            }

            int reservas = await _context.Reservas.CountAsync(r => r.IdHospede == id);
            if (reservas > 0)
            {
                throw new Exception($"ele tem {reservas} reserva(s) registrada(s).");
            }

            _context.Hospedes.Remove(hospede);
            await _context.SalvarExclusaoAsync();
        }
    }
}
