using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class EstadoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome do Estado é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome do Estado")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Sigla/UF é obrigatória.")]
        [StringLength(2, ErrorMessage = "A Sigla/UF deve ter 2 caracteres.")]
        [Display(Name = "Sigla / UF")]
        public string Uf { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione um País.")]
        [Display(Name = "País")]
        public int? PaisId { get; set; }

        [Display(Name = "País")]
        public string? NomePais { get; set; }

        [Display(Name = "Qtd. Cidades")]
        public int QtdCidades { get; set; }
    }
}
