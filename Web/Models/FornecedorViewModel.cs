using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class FornecedorViewModel
    {
        public int Id { get; set; }

        // ==========================================
        // 1. DADOS PRINCIPAIS
        // ==========================================
        [Required(ErrorMessage = "A Razão Social / Nome do Fornecedor é obrigatório.")]
        [StringLength(150, ErrorMessage = "A Razão Social deve ter no máximo 150 caracteres.")]
        [Display(Name = "Fornecedor")]
        public string RazaoSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Nome Fantasia é obrigatório.")]
        [StringLength(150, ErrorMessage = "O Nome Fantasia deve ter no máximo 150 caracteres.")]
        [Display(Name = "Nome Fantasia")]
        public string NomeFantasia { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Tipo de Pessoa é obrigatório.")]
        [Display(Name = "Tipo de Pessoa")]
        public string TipoPessoa { get; set; } = "Jurídica";

        [Required(ErrorMessage = "O CPF / CNPJ é obrigatório.")]
        [StringLength(18, ErrorMessage = "O CPF/CNPJ deve ter no máximo 18 caracteres.")]
        [Display(Name = "CPF / CNPJ")]
        public string Cnpj { get; set; } = string.Empty;

        [Required(ErrorMessage = "O RG / Inscrição Estadual é obrigatório.")]
        [StringLength(20, ErrorMessage = "A Inscrição Estadual deve ter no máximo 20 caracteres.")]
        [Display(Name = "RG / Insc. Estadual")]
        public string InscricaoEstadual { get; set; } = string.Empty;

        // ==========================================
        // 2. CONTATO
        // ==========================================
        [Required(ErrorMessage = "O E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Telefone é obrigatório.")]
        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        [Display(Name = "Site")]
        [StringLength(150, ErrorMessage = "O site deve ter no máximo 150 caracteres.")]
        public string? Site { get; set; }

        // ==========================================
        // 3. ENDEREÇO
        // ==========================================
        [Required(ErrorMessage = "O Logradouro é obrigatório.")]
        [StringLength(150, ErrorMessage = "O logradouro deve ter no máximo 150 caracteres.")]
        [Display(Name = "Logradouro")]
        public string Endereco { get; set; } = string.Empty;

        [Display(Name = "Número")]
        [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
        public string? Numero { get; set; }

        [Display(Name = "Complemento")]
        [StringLength(100, ErrorMessage = "O complemento deve ter no máximo 100 caracteres.")]
        public string? Complemento { get; set; }

        [Required(ErrorMessage = "O Bairro é obrigatório.")]
        [StringLength(100, ErrorMessage = "O bairro deve ter no máximo 100 caracteres.")]
        [Display(Name = "Bairro")]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [StringLength(10, ErrorMessage = "O CEP deve ter no máximo 10 caracteres.")]
        [Display(Name = "CEP")]
        public string Cep { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione a Cidade.")]
        [Display(Name = "Cidade")]
        public int? IdCidade { get; set; }

        public string? NomeCidade { get; set; }
        public string? Uf { get; set; }

        // ==========================================
        // 4. COMERCIAL
        // ==========================================
        [Display(Name = "Condição de Pagamento")]
        public int? IdCondPagamento { get; set; }

        public string? NomeCondPagamento { get; set; }

        [Display(Name = "Limite de Crédito")]
        public decimal? LimiteCredito { get; set; } = 0.00m;
    }
}
