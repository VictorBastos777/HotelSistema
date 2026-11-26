using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbcidade")]
    public class Cidade
    {
        [Key]
        [Column("id_cidade")]
        public int id { get; set; }

        [NotMapped]
        public int Id { get => id; set => id = value; }

        [Column("cidade")]
        public string nome { get; set; } = string.Empty;

        [NotMapped]
        public string Nome { get => nome; set => nome = value; }

        [Column("id_estado")]
        public int EstadoId { get; set; }

        [ForeignKey(nameof(EstadoId))]
        public virtual Estado? Estado { get; set; }

        public virtual ICollection<Hospede> Hospedes { get; set; } = new List<Hospede>();
    }
}
