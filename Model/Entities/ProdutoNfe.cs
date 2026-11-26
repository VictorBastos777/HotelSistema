using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbproduto_nfe")]
    public class ProdutoNfe
    {
        [Column("nfe_modelo")]
        public int Modelo { get; set; }

        [Column("nfe_serie")]
        public int Serie { get; set; }

        [Column("nfe_numero")]
        public int Numero { get; set; }

        [Column("forn_codigo")]
        public int FornCodigo { get; set; }

        [Column("prod_codigo")]
        public int ProdCodigo { get; set; }

        [Column("prod_quantidade")]
        public decimal? Quantidade { get; set; }

        [Column("prod_valor_unitario")]
        public decimal? ValorUnitario { get; set; }

        [Column("prod_valor_desconto")]
        public decimal? ValorDesconto { get; set; }

        [Column("prod_base_cal_icms")]
        public decimal? BaseCalculoIcms { get; set; }

        [Column("prod_valor_icms")]
        public decimal? ValorIcms { get; set; }

        [Column("prod_valor_ipi")]
        public decimal? ValorIpi { get; set; }

        [Column("prod_aliquota_icms")]
        public decimal? AliquotaIcms { get; set; }

        [Column("prod_aliquota_ipi")]
        public decimal? AliquotaIpi { get; set; }

        [Column("prod_csosn")]
        public string? Csosn { get; set; }

        [Column("prod_cfop")]
        public string? Cfop { get; set; }

        public virtual Nfe? Nfe { get; set; }

        [ForeignKey(nameof(ProdCodigo))]
        public virtual Produto? Produto { get; set; }
    }
}
