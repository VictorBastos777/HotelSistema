using System;
using System.Collections.Generic;


namespace HotelSistema.Model.Entities
{
    public class Quarto
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;

        public int QtdCamasSolteiro { get; set; }

        public int QtdCamasCasal { get; set; }
        
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("CategoriaQuarto")]
        public int IdCategoria { get; set; }

        public int Status { get; set; }

        public SistemaHotel.Domain.Enums.StatusQuarto StatusQuarto { get; set; }
        
        public virtual CategoriaQuarto CategoriaQuarto { get; set; }

        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    }
}
