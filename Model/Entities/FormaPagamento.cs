using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbforma_pagamento")]
    public class FormaPagamento
    {
        [Key]
        [Column("id_forma_pagamento")]
        public int Id { get; set; }

        [Required]
        [Column("descricao")]
        public string Descricao { get; set; } = string.Empty;

        [Column("ativo")]
        public int Ativo { get; set; } = 1;

        public virtual ICollection<Nfe> Nfes { get; set; } = new List<Nfe>();
    }
}
