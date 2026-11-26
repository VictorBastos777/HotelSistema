using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tblog")]
    public class Log
    {
        [Key]
        [Column("id_log")]
        public int Id { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("acao")]
        public string Acao { get; set; } = string.Empty;

        [Required]
        [Column("tabela")]
        public string Tabela { get; set; } = string.Empty;

        [Column("tipo")]
        public string? Tipo { get; set; }

        [Column("datahora")]
        public DateTime DataHora { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(IdUsuario))]
        public virtual Usuario? Usuario { get; set; }
    }
}
