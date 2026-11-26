using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A Descrição do Produto é obrigatória.")]
        [StringLength(150, ErrorMessage = "A descrição deve ter no máximo 150 caracteres.")]
        [Display(Name = "Descrição do Produto")]
        public string Descricao { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "O código de barras deve ter no máximo 50 caracteres.")]
        [Display(Name = "Código de Barras")]
        public string? CodigoBarras { get; set; }

        [Required(ErrorMessage = "Selecione uma Marca.")]
        [Display(Name = "Marca")]
        public int? IdMarca { get; set; }

        [Display(Name = "Marca")]
        public string? NomeMarca { get; set; }

        [Required(ErrorMessage = "Selecione um Grupo.")]
        [Display(Name = "Grupo")]
        public int? IdGrupo { get; set; }

        [Display(Name = "Grupo")]
        public string? NomeGrupo { get; set; }

        [Required(ErrorMessage = "Selecione a Unidade de Medida.")]
        [Display(Name = "Unidade Medida")]
        public int? IdUnidade { get; set; }

        [Display(Name = "Unidade")]
        public string? SiglaUnidade { get; set; }

        [Display(Name = "Peso Bruto (kg)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal? PesoBruto { get; set; } = 0.000m;

        [Display(Name = "Peso Líquido (kg)")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal? PesoLiquido { get; set; } = 0.000m;

        [Required(ErrorMessage = "O Preço de Compra é obrigatório.")]
        [Display(Name = "Preço de Compra (R$)")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal PrecoCompra { get; set; } = 0.00m;

        [Required(ErrorMessage = "O Preço de Venda é obrigatório.")]
        [Display(Name = "Preço de Venda (R$)")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal PrecoVenda { get; set; } = 0.00m;

        [Display(Name = "Custo Médio (R$)")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal? CustoMedio { get; set; } = 0.00m;

        [Display(Name = "Saldo Inicial")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal? Saldo { get; set; } = 0.00m;
    }
}
