using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbtransportadora")]
    public class Transportadora
    {
        [Key]
        [Column("id_transp")]
        public int Id { get; set; }

        [Column("transp_razaosocial")]
        public string? RazaoSocial { get; set; }

        [Column("transp_nomefantasia")]
        public string? NomeFantasia { get; set; }

        [Column("transp_tipopessoa")]
        public string? TipoPessoa { get; set; }

        [Column("transp_cnpjcpf")]
        public string? CnpjCpf { get; set; }

        [Column("transp_inscricao_estadual")]
        public string? InscricaoEstadual { get; set; }

        [Column("transp_ativo")]
        public int Ativo { get; set; } = 1;

        [Column("transp_email")]
        public string? Email { get; set; }

        [Column("transp_fone")]
        public string? Telefone { get; set; }

        [Column("transp_site")]
        public string? Site { get; set; }

        [Column("transp_endereco")]
        public string? Endereco { get; set; }

        [Column("transp_numero")]
        public string? Numero { get; set; }

        [Column("transp_complemento")]
        public string? Complemento { get; set; }

        [Column("transp_bairro")]
        public string? Bairro { get; set; }

        [Column("transp_cep")]
        public string? Cep { get; set; }

        [Column("id_cidade")]
        public int? IdCidade { get; set; }

        [ForeignKey(nameof(IdCidade))]
        public virtual Cidade? Cidade { get; set; }
    }
}
