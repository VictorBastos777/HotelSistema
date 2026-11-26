using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class CidadeViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome da Cidade é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome da Cidade")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione um Estado.")]
        [Display(Name = "Estado")]
        public int EstadoId { get; set; }

        [Display(Name = "Estado / UF")]
        public string? NomeEstado { get; set; }

        [Display(Name = "UF")]
        public string? UfEstado { get; set; }

        [Display(Name = "País")]
        public string? NomePais { get; set; }
    }
}
