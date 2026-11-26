using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbmarca")]
    public class Marca
    {
        [Key]
        [Column("id_marca")]
        public int Id { get; set; }

        [Required]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
        public virtual ICollection<Modelo> Modelos { get; set; } = new List<Modelo>();
    }
}
