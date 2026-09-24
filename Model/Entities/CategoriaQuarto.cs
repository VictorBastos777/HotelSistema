using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSistema.Model.Entities
{
    public class CategoriaQuarto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal ValorDiaria { get; set; }

        public int CapacidadeBase { get; set; }

        public int CapacidadeMaxima { get; set; }

        public virtual ICollection<Quarto> Quartos { get; set; } = new List<Quarto>();

    }
}
