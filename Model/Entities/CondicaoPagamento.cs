using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbcondicao_pagamento")]
    public class CondicaoPagamento
    {
        [Key]
        [Column("id_cond_pagamento")]
        public int Id { get; set; }

        [Required]
        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;

        [Column("qtd_parcelas")]
        public int QtdParcelas { get; set; } = 1;

        [Column("desconto")]
        public decimal Desconto { get; set; } = 0m;

        [Column("multa")]
        public decimal Multa { get; set; } = 0m;

        [Column("juros")]
        public decimal Juros { get; set; } = 0m;

        [Column("ativo")]
        public int Ativo { get; set; } = 1;

        public virtual ICollection<CondicaoPagamentoParcela> Parcelas { get; set; } = new List<CondicaoPagamentoParcela>();
        public virtual ICollection<Nfe> Nfes { get; set; } = new List<Nfe>();
        public virtual ICollection<Hospede> Hospedes { get; set; } = new List<Hospede>();
    }
}
