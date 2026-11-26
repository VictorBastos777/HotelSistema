using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbestado")]
    public class Estado
    {
        [Key]
        [Column("id_estado")]
        public int Id { get; set; }

        [Column("estado")]
        public string Nome { get; set; } = string.Empty;

        [Column("siglaestado")]
        public string Uf { get; set; } = string.Empty;

        [Column("id_pais")]
        public int? PaisId { get; set; }

        [ForeignKey(nameof(PaisId))]
        public virtual Pais? Pais { get; set; }

        public virtual ICollection<Cidade> Cidades { get; set; } = new List<Cidade>();
    }
}
