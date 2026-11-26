using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbhospede")]
    public class Hospede
    {
        [Key]
        [Column("id_hospede")]
        public int Id { get; set; }

        [Column("nomecompleto")]
        public string NomeCompleto { get; set; } = string.Empty;

        [Column("cpfpassaporte")]
        public string CpfPassaporte { get; set; } = string.Empty;

        [Column("telefone")]
        public string? Telefone { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("cep")]
        public string? Cep { get; set; }

        [Column("logradouro")]
        public string? Logradouro { get; set; }

        [Column("endereconumero")]
        public string? EnderecoNumero { get; set; }

        [Column("complemento")]
        public string? Complemento { get; set; }

        [Column("bairro")]
        public string? Bairro { get; set; }

        [Column("id_cidade")]
        public int IdCidade { get; set; }

        [Column("tipo_pessoa")]
        public int TipoPessoa { get; set; } = 1; // 1 = Física, 2 = Jurídica

        [Column("rg_inscricao_estadual")]
        public string? RgInscricaoEstadual { get; set; }

        [Column("site")]
        public string? Site { get; set; }

        [Column("id_cond_pagamento")]
        public int? IdCondicaoPagamento { get; set; }

        [Column("limite_credito")]
        public decimal? LimiteCredito { get; set; } = 0;

        [ForeignKey(nameof(IdCidade))]
        public virtual Cidade? Cidade { get; set; }

        [ForeignKey(nameof(IdCondicaoPagamento))]
        public virtual CondicaoPagamento? CondicaoPagamento { get; set; }

        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}