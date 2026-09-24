using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class HospedeViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome Completo é obrigatório.")]
        [StringLength(100, ErrorMessage = "O Nome Completo deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome Completo")]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF/Passaporte é obrigatório.")]
        [StringLength(20, ErrorMessage = "O CPF/Passaporte deve ter no máximo 20 caracteres.")]
        [Display(Name = "CPF/Passaporte")]
        public string CpfPassaporte { get; set; } = string.Empty;

        [StringLength(15, ErrorMessage = "O Telefone deve ter no máximo 15 caracteres.")]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [EmailAddress(ErrorMessage = "O Email informado não é válido.")]
        [StringLength(150, ErrorMessage = "O Email deve ter no máximo 150 caracteres.")]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [StringLength(9, ErrorMessage = "O CEP deve ter no máximo 9 caracteres.")]
        [Display(Name = "CEP")]
        public string? Cep { get; set; }

        [StringLength(150, ErrorMessage = "O Logradouro deve ter no máximo 150 caracteres.")]
        [Display(Name = "Logradouro")]
        public string? Logradouro { get; set; }

        [StringLength(20, ErrorMessage = "O Número deve ter no máximo 20 caracteres.")]
        [Display(Name = "Número")]
        public string? EnderecoNumero { get; set; }

        [StringLength(50, ErrorMessage = "O Complemento deve ter no máximo 50 caracteres.")]
        [Display(Name = "Complemento")]
        public string? Complemento { get; set; }

        [StringLength(100, ErrorMessage = "O Bairro deve ter no máximo 100 caracteres.")]
        [Display(Name = "Bairro")]
        public string? Bairro { get; set; }

        [Required(ErrorMessage = "A Cidade é obrigatória.")]
        [Display(Name = "Cidade")]
        public int IdCidade { get; set; }
    }
}
