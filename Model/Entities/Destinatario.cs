using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbdestinatario")]
    public class Destinatario
    {
        [Key]
        [Column("id_dest")]
        public int Id { get; set; }

        [Column("dest_razaosocial")]
        public string? RazaoSocial { get; set; }

        [Column("dest_cnpjcpf")]
        public string? CnpjCpf { get; set; }

        [Column("dest_inscricao_estadual")]
        public string? InscricaoEstadual { get; set; }

        [Column("dest_endereco")]
        public string? Endereco { get; set; }

        [Column("dest_bairro")]
        public string? Bairro { get; set; }

        [Column("dest_cep")]
        public string? Cep { get; set; }

        [Column("dest_fone")]
        public string? Telefone { get; set; }

        [Column("dest_web")]
        public string? WebSite { get; set; }

        [Column("id_cidade")]
        public int? IdCidade { get; set; }

        [ForeignKey(nameof(IdCidade))]
        public virtual Cidade? Cidade { get; set; }
    }
}
