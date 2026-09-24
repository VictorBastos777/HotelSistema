using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSistema.Model.Entities
{
    public class Pais
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public string Uf { get; set; } = string.Empty;

        public virtual ICollection<Estado> Estados { get; set; } = new List<Estado>();
    }
}
