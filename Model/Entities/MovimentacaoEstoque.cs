using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbmovimentacao_estoque")]
    public class MovimentacaoEstoque
    {
        [Key]
        [Column("id_movimentacao")]
        public int Id { get; set; }

        [Column("id_produto")]
        public int IdProduto { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty; // "ENTRADA" ou "SAIDA"

        [Column("quantidade")]
        public decimal Quantidade { get; set; }

        [Column("saldo_anterior")]
        public decimal SaldoAnterior { get; set; }

        [Column("saldo_atual")]
        public decimal SaldoAtual { get; set; }

        [Column("motivo")]
        public string? Motivo { get; set; }

        [ForeignKey(nameof(IdProduto))]
        public virtual Produto? Produto { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public virtual Usuario? Usuario { get; set; }
    }
}
