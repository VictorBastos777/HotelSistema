using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbunidade_medida")]
    public class UnidadeMedida
    {
        [Key]
        [Column("id_unidade")]
        public int Id { get; set; }

        [Required]
        [Column("sigla")]
        public string Sigla { get; set; } = string.Empty;

        [Column("descricao")]
        public string? Descricao { get; set; }

        public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
