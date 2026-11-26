using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbncm")]
    public class Ncm
    {
        [Key]
        [Column("ncm_sh")]
        public string NcmSh { get; set; } = string.Empty;

        [Column("aliq_icms")]
        public decimal? AliqIcms { get; set; } = 0.00m;

        [Column("aliq_ipi")]
        public decimal? AliqIpi { get; set; } = 0.00m;
    }
}
