using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class ModeloViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome do modelo é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome do modelo")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Marca é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma marca válida.")]
        [Display(Name = "Marca")]
        public int IdMarca { get; set; }

        [Display(Name = "Marca")]
        public string? NomeMarca { get; set; }
    }
}
