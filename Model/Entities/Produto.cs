using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbproduto")]
    public class Produto
    {
        [Key]
        [Column("id_produto")]
        public int Id { get; set; }

        [Required]
        [Column("prod_descricao")]
        public string Descricao { get; set; } = string.Empty;

        [Column("codigo_barras")]
        public string? CodigoBarras { get; set; }

        [Column("id_marca")]
        public int? IdMarca { get; set; }

        [Column("id_grupo")]
        public int? IdGrupo { get; set; }

        [Column("id_unidade")]
        public int? IdUnidade { get; set; }

        [Column("prod_ncm_sh")]
        public string? NcmSh { get; set; }

        [Column("prod_unidade")]
        public string? Unidade { get; set; }

        [Column("prod_peso_bruto")]
        public decimal? PesoBruto { get; set; } = 0;

        [Column("prod_peso_liquido")]
        public decimal? PesoLiquido { get; set; } = 0;

        [Column("preco_compra")]
        public decimal? PrecoCompra { get; set; } = 0;

        [Column("preco_venda")]
        public decimal? PrecoVenda { get; set; } = 0;

        [Column("prod_custo_medio")]
        public decimal? CustoMedio { get; set; } = 0;

        [Column("prod_saldo")]
        public decimal? Saldo { get; set; } = 0;

        [ForeignKey(nameof(IdMarca))]
        public virtual Marca? Marca { get; set; }

        [ForeignKey(nameof(IdGrupo))]
        public virtual GrupoProduto? Grupo { get; set; }

        [ForeignKey(nameof(IdUnidade))]
        public virtual UnidadeMedida? UnidadeMedida { get; set; }

        [ForeignKey(nameof(NcmSh))]
        public virtual Ncm? Ncm { get; set; }

        public virtual ICollection<MovimentacaoEstoque> MovimentacoesEstoque { get; set; } = new List<MovimentacaoEstoque>();
    }
}
