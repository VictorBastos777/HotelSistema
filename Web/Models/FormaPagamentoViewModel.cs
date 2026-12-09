using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class FormaPagamentoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A descrição da forma de pagamento é obrigatória.")]
        [StringLength(100, ErrorMessage = "A descrição deve ter no máximo 100 caracteres.")]
        [Display(Name = "Descrição da Forma de Pagamento")]
        public string Descricao { get; set; } = string.Empty;

        [Display(Name = "Cadastro Ativo no Sistema")]
        public bool Ativo { get; set; } = true;

        [Display(Name = "Compras Vinculadas")]
        public int QtdCompras { get; set; }
    }
}
