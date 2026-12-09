using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbcondicao_pagamento_parcela")]
    public class CondicaoPagamentoParcela
    {
        [Key]
        [Column("id_parcela")]
        public int Id { get; set; }

        [Column("id_cond_pagamento")]
        public int IdCondPagamento { get; set; }

        [Column("numero_parcela")]
        public int NumeroParcela { get; set; }

        [Column("dias_vencimento")]
        public int DiasVencimento { get; set; }

        [Column("percentual")]
        public decimal Percentual { get; set; }

        [Column("id_forma_pagamento")]
        public int? IdFormaPagamento { get; set; }

        [ForeignKey(nameof(IdCondPagamento))]
        public virtual CondicaoPagamento? CondicaoPagamento { get; set; }

        [ForeignKey(nameof(IdFormaPagamento))]
        public virtual FormaPagamento? FormaPagamento { get; set; }
    }
}
