using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class TransportadorViewModel
    {
        public int Id { get; set; }

        // ==========================================
        // 1. DADOS PRINCIPAIS
        // ==========================================
        [Required(ErrorMessage = "O nome/razão social do transportador é obrigatório.")]
        [StringLength(150, ErrorMessage = "A Razão Social deve ter no máximo 150 caracteres.")]
        [Display(Name = "Transportador")]
        public string RazaoSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Nome Fantasia / Apelido é obrigatório.")]
        [StringLength(150, ErrorMessage = "O Nome Fantasia deve ter no máximo 150 caracteres.")]
        [Display(Name = "Nome Fantasia / Apelido")]
        public string NomeFantasia { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Tipo de Pessoa é obrigatório.")]
        [Display(Name = "Tipo de Pessoa")]
        public string TipoPessoa { get; set; } = "Jurídica";

        [Display(Name = "CPF / CNPJ")]
        [StringLength(18, ErrorMessage = "O CPF/CNPJ deve ter no máximo 18 caracteres.")]
        public string? CnpjCpf { get; set; }

        [Display(Name = "Insc. Estadual de Transporte")]
        [StringLength(20, ErrorMessage = "A Inscrição Estadual deve ter no máximo 20 caracteres.")]
        public string? InscricaoEstadual { get; set; }

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        // ==========================================
        // 2. CONTATO
        // ==========================================
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [StringLength(150, ErrorMessage = "O site deve ter no máximo 150 caracteres.")]
        [Display(Name = "Site")]
        public string? Site { get; set; }

        // ==========================================
        // 3. ENDEREÇO
        // ==========================================
        [StringLength(150, ErrorMessage = "O logradouro deve ter no máximo 150 caracteres.")]
        [Display(Name = "Logradouro")]
        public string? Endereco { get; set; }

        [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
        [Display(Name = "Número")]
        public string? Numero { get; set; }

        [StringLength(100, ErrorMessage = "O complemento deve ter no máximo 100 caracteres.")]
        [Display(Name = "Complemento")]
        public string? Complemento { get; set; }

        [StringLength(100, ErrorMessage = "O bairro deve ter no máximo 100 caracteres.")]
        [Display(Name = "Bairro")]
        public string? Bairro { get; set; }

        [StringLength(10, ErrorMessage = "O CEP deve ter no máximo 10 caracteres.")]
        [Display(Name = "CEP")]
        public string? Cep { get; set; }

        [Display(Name = "Cidade")]
        public int? IdCidade { get; set; }

        public string? NomeCidade { get; set; }
        public string? Uf { get; set; }
    }
}
