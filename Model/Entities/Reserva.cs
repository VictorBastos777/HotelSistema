using HotelSistema.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSistema.Model.Entities
{
    public class Reserva
    {
        public int Id { get; set; } 
        public int NrReserva {  get; set;  }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("Quarto")]
        public int IdQuarto { get; set; }
        
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("Hospede")]
        public int IdHospede { get; set; }
        public int IdUsuario { get; set; }

        public DateTime? DtPrevistaCheckIn { get; set; }
        public DateTime? DtPrevistaCheckOut { get; set; }

        public DateTime DtCheckIn { get; set; } 
        public DateTime DtCheckOut { get; set; }
        
        public int QtdHospedes { get; set; }

        public decimal VlDesconto  { get; set; }

        public decimal VlTotal { get; set; }

        public SistemaHotel.Domain.Enums.StatusReserva Status { get; set; }


        public virtual Quarto Quarto { get; set; }
        public virtual Hospede Hospede { get; set; }
        //public virtual Usuario Usuario { get; set; }

    }
}
