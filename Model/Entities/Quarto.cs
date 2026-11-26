using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbquarto")]
    public class Quarto
    {
        [Key]
        [Column("id_quarto")]
        public int Id { get; set; }

        [Column("numero")]
        public string Numero { get; set; } = string.Empty;

        [Column("qtdcamassolteiro")]
        public int QtdCamasSolteiro { get; set; }

        [Column("qtdcamascasal")]
        public int QtdCamasCasal { get; set; }

        [Column("id_categoria")]
        public int IdCategoria { get; set; }

        [Column("status")]
        public int Status { get; set; }

        [Column("statusquarto")]
        public SistemaHotel.Domain.Enums.StatusQuarto StatusQuarto { get; set; }

        [ForeignKey(nameof(IdCategoria))]
        public virtual CategoriaQuarto? CategoriaQuarto { get; set; }

        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
