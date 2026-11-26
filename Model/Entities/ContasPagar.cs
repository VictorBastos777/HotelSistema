using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbcontas_pagar")]
    public class ContasPagar
    {
        [Column("nfe_modelo")]
        public int Modelo { get; set; }

        [Column("nfe_serie")]
        public int Serie { get; set; }

        [Column("nfe_numero")]
        public int Numero { get; set; }

        [Column("forn_codigo")]
        public int FornCodigo { get; set; }

        [Column("fat_parcela")]
        public int Parcela { get; set; }

        [Column("fat_vencimento", TypeName = "date")]
        public DateTime? Vencimento { get; set; }

        [Column("fat_valor")]
        public decimal? Valor { get; set; }

        public virtual Nfe? Nfe { get; set; }
    }
}
