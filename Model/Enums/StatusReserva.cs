using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaHotel.Domain.Enums
{
    public enum StatusReserva
    {
        Pendente = 1,
        Confirmada = 2,
        EmAndamento = 3, // Hospede já fez Check-in
        Finalizada = 4,  // Hospede já fez Check-out
        Cancelada = 5
    }
}
