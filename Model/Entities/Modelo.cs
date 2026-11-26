using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbmodelo")]
    public class Modelo
    {
        [Key]
        [Column("id_modelo")]
        public int Id { get; set; }

        [Required]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column("id_marca")]
        public int IdMarca { get; set; }

        [ForeignKey(nameof(IdMarca))]
        public virtual Marca? Marca { get; set; }
    }
}
