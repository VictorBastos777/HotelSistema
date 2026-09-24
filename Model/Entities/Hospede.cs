using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSistema.Model.Entities
{
    public class Hospede
    {
        // 1. Chave Primária
        public int Id { get; set; }

        // 2. Dados Pessoais (string.Empty evita o erro de "null reference" do C# moderno)
        public string NomeCompleto { get; set; } = string.Empty;
        public string CpfPassaporte { get; set; } = string.Empty;
        
        // O "?" indica que o campo é opcional (pode ser nulo no banco)
        public string? Telefone { get; set; } 
        public string? Email { get; set; }

        // 3. Dados de Endereço
        public string? Cep { get; set; }
        public string? Logradouro { get; set; }
        public string? EnderecoNumero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        
        // Chave Estrangeira
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("Cidade")]
        public int IdCidade { get; set; }

        public virtual Cidade Cidade { get; set; } 
        // 4. Propriedade de Navegação (A Mágica do Entity Framework)
        // A palavra "virtual" permite que o EF carregue as reservas automaticamente se você pedir
        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}