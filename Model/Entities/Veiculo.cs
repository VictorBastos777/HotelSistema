using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbveiculo")]
    public class Veiculo
    {
        [Column("id_veiculo")]
        public int IdVeiculo { get; set; }

        [Column("veic_placa")]
        public string Placa { get; set; } = string.Empty;

        [Column("veic_antt")]
        public string? Antt { get; set; }

        [Column("id_estado")]
        public int? IdEstado { get; set; }

        [Column("transp_codigo")]
        public int? TranspCodigo { get; set; }

        [ForeignKey(nameof(IdEstado))]
        public virtual Estado? Estado { get; set; }

        [ForeignKey(nameof(TranspCodigo))]
        public virtual Transportadora? Transportadora { get; set; }
    }
}
