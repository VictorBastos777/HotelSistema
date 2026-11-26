using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class GrupoProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome do Grupo é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome do Grupo")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Qtd. Produtos")]
        public int QtdProdutos { get; set; }
    }
}
