using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbcategoria_quarto")]
    public class CategoriaQuarto
    {
        [Key]
        [Column("id_categoria")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;

        [Column("valordiaria")]
        public decimal ValorDiaria { get; set; }

        [Column("capacidadebase")]
        public int CapacidadeBase { get; set; }

        [Column("capacidademaxima")]
        public int CapacidadeMaxima { get; set; }

        public virtual ICollection<Quarto> Quartos { get; set; } = new List<Quarto>();
    }
}
