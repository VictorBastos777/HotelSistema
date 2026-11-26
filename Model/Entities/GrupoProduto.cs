using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbgrupo_produto")]
    public class GrupoProduto
    {
        [Key]
        [Column("id_grupo")]
        public int Id { get; set; }

        [Required]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
