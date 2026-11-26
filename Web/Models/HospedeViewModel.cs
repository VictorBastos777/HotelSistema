using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class HospedeViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Tipo de Pessoa é obrigatório.")]
        [Display(Name = "Tipo de Pessoa")]
        public int TipoPessoa { get; set; } = 1; // 1 = Física, 2 = Jurídica

        [Required(ErrorMessage = "O Nome / Razão Social é obrigatório.")]
        [StringLength(150, ErrorMessage = "O Nome deve ter no máximo 150 caracteres.")]
        [Display(Name = "Hóspede")]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF / CNPJ é obrigatório.")]
        [StringLength(20, ErrorMessage = "O CPF / CNPJ deve ter no máximo 20 caracteres.")]
        [Display(Name = "CPF / CNPJ")]
        public string CpfPassaporte { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "O RG / Inscrição Estadual deve ter no máximo 30 caracteres.")]
        [Display(Name = "RG / Insc. Estadual")]
        public string? RgInscricaoEstadual { get; set; }

        [StringLength(20, ErrorMessage = "O Telefone deve ter no máximo 20 caracteres.")]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [EmailAddress(ErrorMessage = "O Email informado não é válido.")]
        [StringLength(150, ErrorMessage = "O Email deve ter no máximo 150 caracteres.")]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [StringLength(150, ErrorMessage = "O Site deve ter no máximo 150 caracteres.")]
        [Display(Name = "Site")]
        public string? Site { get; set; }

        [StringLength(10, ErrorMessage = "O CEP deve ter no máximo 10 caracteres.")]
        [Display(Name = "CEP")]
        public string? Cep { get; set; }

        [StringLength(150, ErrorMessage = "O Logradouro deve ter no máximo 150 caracteres.")]
        [Display(Name = "Logradouro")]
        public string? Logradouro { get; set; }

        [StringLength(20, ErrorMessage = "O Número deve ter no máximo 20 caracteres.")]
        [Display(Name = "Número")]
        public string? EnderecoNumero { get; set; }

        [StringLength(100, ErrorMessage = "O Complemento deve ter no máximo 100 caracteres.")]
        [Display(Name = "Complemento")]
        public string? Complemento { get; set; }

        [StringLength(100, ErrorMessage = "O Bairro deve ter no máximo 100 caracteres.")]
        [Display(Name = "Bairro")]
        public string? Bairro { get; set; }

        [Required(ErrorMessage = "A Cidade é obrigatória.")]
        [Display(Name = "Cidade")]
        public int IdCidade { get; set; }

        [Display(Name = "Cidade")]
        public string? NomeCidade { get; set; }

        [Display(Name = "UF")]
        public string? UfCidade { get; set; }

        [Display(Name = "Condição de Pagamento")]
        public int? IdCondicaoPagamento { get; set; }

        [Display(Name = "Condição de Pagamento")]
        public string? NomeCondicaoPagamento { get; set; }

        [Display(Name = "Limite de Crédito")]
        public decimal? LimiteCredito { get; set; } = 0.00m;
    }
}
