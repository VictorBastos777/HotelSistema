using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Data.Contexts;
using HotelSistema.Model.Entities;

namespace HotelSistema.BLL.Services
{
    public class ReservaService : IReservaService
    {
        private readonly HotelDbContext _context;

        public ReservaService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reserva>> ObterTodosAsync()
        {
            return await _context.Reservas.ToListAsync();
        }

        public async Task<Reserva?> ObterPorIdAsync(int id)
        {
            return await _context.Reservas.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Reserva> AdicionarAsync(Reserva reserva)
        {
            // Regra: Verifica se o hóspede referenciado na reserva realmente existe no banco.
            bool hospedeExiste = await _context.Hospedes.AnyAsync(h => h.Id == reserva.IdHospede);
            if (!hospedeExiste)
            {
                throw new Exception("Hóspede informado não encontrado.");
            }

            // Regra: Verifica se o quarto referenciado na reserva realmente existe no banco.
            bool quartoExiste = await _context.Quartos.AnyAsync(q => q.Id == reserva.IdQuarto);
            if (!quartoExiste)
            {
                throw new Exception("Quarto informado não encontrado.");
            }

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return reserva;
        }

        public async Task AtualizarAsync(Reserva reserva)
        {
            // Regra: Verifica se o registro realmente existe antes de executar a atualização no banco.
            bool existe = await _context.Reservas.AnyAsync(r => r.Id == reserva.Id);
            if (!existe)
            {
                throw new Exception("Reserva não encontrada para atualização.");
            }

            _context.Reservas.Update(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            // Regra: Verifica se o registro realmente existe antes de executar a exclusão no banco.
            var reserva = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == id);
            if (reserva == null)
            {
                throw new Exception("Reserva não encontrada para exclusão.");
            }

            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();
        }
    }
}
