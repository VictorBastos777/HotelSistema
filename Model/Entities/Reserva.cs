using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbreserva")]
    public class Reserva
    {
        [Key]
        [Column("id_reserva")]
        public int Id { get; set; }

        [Column("nrreserva")]
        public int NrReserva { get; set; }

        [Column("id_quarto")]
        public int IdQuarto { get; set; }

        [Column("id_hospede")]
        public int IdHospede { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("dtprevistacheckin")]
        public DateTime? DtPrevistaCheckIn { get; set; }

        [Column("dtprevistacheckout")]
        public DateTime? DtPrevistaCheckOut { get; set; }

        [Column("dtcheckin")]
        public DateTime DtCheckIn { get; set; }

        [Column("dtcheckout")]
        public DateTime DtCheckOut { get; set; }

        [Column("qtdhospedes")]
        public int QtdHospedes { get; set; }

        [Column("vldesconto")]
        public decimal VlDesconto { get; set; }

        [Column("vltotal")]
        public decimal VlTotal { get; set; }

        [Column("status")]
        public SistemaHotel.Domain.Enums.StatusReserva Status { get; set; }

        [ForeignKey(nameof(IdQuarto))]
        public virtual Quarto? Quarto { get; set; }

        [ForeignKey(nameof(IdHospede))]
        public virtual Hospede? Hospede { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public virtual Usuario? Usuario { get; set; }
    }
}
