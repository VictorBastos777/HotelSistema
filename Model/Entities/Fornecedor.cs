using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbfornecedor")]
    public class Fornecedor
    {
        [Key]
        [Column("id_forn")]
        public int Id { get; set; }

        [Column("forn_razaosocial")]
        public string? RazaoSocial { get; set; }

        [Column("forn_nomefantasia")]
        public string? NomeFantasia { get; set; }

        [Column("forn_tipopessoa")]
        public string? TipoPessoa { get; set; }

        [Column("forn_cnpj")]
        public string? Cnpj { get; set; }

        [Column("forn_inscricao_estadual")]
        public string? InscricaoEstadual { get; set; }

        [Column("forn_substituicao_tributaria")]
        public string? SubstituicaoTributaria { get; set; }

        [Column("forn_email")]
        public string? Email { get; set; }

        [Column("forn_fone")]
        public string? Telefone { get; set; }

        [Column("forn_site")]
        public string? Site { get; set; }

        [Column("forn_endereco")]
        public string? Endereco { get; set; }

        [Column("forn_numero")]
        public string? Numero { get; set; }

        [Column("forn_complemento")]
        public string? Complemento { get; set; }

        [Column("forn_bairro")]
        public string? Bairro { get; set; }

        [Column("forn_cep")]
        public string? Cep { get; set; }

        [Column("id_cidade")]
        public int? IdCidade { get; set; }

        [Column("id_cond_pagamento")]
        public int? IdCondPagamento { get; set; }

        [Column("limite_credito")]
        public decimal? LimiteCredito { get; set; } = 0.00m;

        [ForeignKey(nameof(IdCidade))]
        public virtual Cidade? Cidade { get; set; }

        [ForeignKey(nameof(IdCondPagamento))]
        public virtual CondicaoPagamento? CondicaoPagamento { get; set; }
    }
}
