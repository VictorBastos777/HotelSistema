using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbpais")]
    public class Pais
    {
        [Key]
        [Column("id_pais")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("sigla")]
        public string Uf { get; set; } = string.Empty;

        [Column("ddi")]
        public string? Ddi { get; set; }

        [Column("moeda")]
        public string? Moeda { get; set; }

        public virtual ICollection<Estado> Estados { get; set; } = new List<Estado>();
    }
}
