using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class PaisViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome do País é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome do País")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "A Sigla deve ter no máximo 10 caracteres.")]
        [Display(Name = "Sigla")]
        public string? Uf { get; set; }

        [Display(Name = "Qtd. Estados")]
        public int QtdEstados { get; set; }
    }
}
