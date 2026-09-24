using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSistema.Model.Entities
{
    public class Cidade
    {
        public int id {  get; set; }

        public string nome { get; set; } = string.Empty;

        public int EstadoId { get; set; }

        public virtual Estado Estado { get; set; }

        public virtual ICollection<Hospede> Hospedes { get; set; } = new List<Hospede>();
    }
}
