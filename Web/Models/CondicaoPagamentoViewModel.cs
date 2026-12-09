using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class CondicaoParcelaViewModel
    {
        public int NumeroParcela { get; set; } = 1;
        public decimal Percentual { get; set; } = 100m;
        public int DiasVencimento { get; set; } = 30;
        public int? IdFormaPagamento { get; set; }
        public string? NomeFormaPagamento { get; set; }
    }

    public class CondicaoPagamentoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A descrição da condição de pagamento é obrigatória.")]
        [StringLength(100, ErrorMessage = "A descrição deve ter no máximo 100 caracteres.")]
        [Display(Name = "Condição de Pagamento")]
        public string Descricao { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "O número de parcelas deve estar entre 1 e 120.")]
        [Display(Name = "Nº de Parcelas")]
        public int QtdParcelas { get; set; } = 1;

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        [Range(0, 100, ErrorMessage = "O desconto deve estar entre 0% e 100%.")]
        [Display(Name = "Desconto (%)")]
        public decimal Desconto { get; set; } = 0m;

        [Range(0, 100, ErrorMessage = "A multa deve estar entre 0% e 100%.")]
        [Display(Name = "Multa (%)")]
        public decimal Multa { get; set; } = 0m;

        [Range(0, 100, ErrorMessage = "Os juros devem estar entre 0% e 100%.")]
        [Display(Name = "Juros (%)")]
        public decimal Juros { get; set; } = 0m;

        public List<CondicaoParcelaViewModel> Parcelas { get; set; } = new List<CondicaoParcelaViewModel>();

        public string? ParcelasJson { get; set; }
    }
}
