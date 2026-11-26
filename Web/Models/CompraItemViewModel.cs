using System;

namespace HotelSistema.Web.Models
{
    public class CompraItemViewModel
    {
        public int ProdCodigo { get; set; }
        public string? DescricaoProduto { get; set; }
        public string? SiglaUnidade { get; set; }
        public decimal Quantidade { get; set; } = 1;
        public decimal ValorUnitario { get; set; } = 0.00m;
        public decimal ValorDesconto { get; set; } = 0.00m;
        public decimal Subtotal => Math.Max(0, (Quantidade * ValorUnitario) - ValorDesconto);
    }
}
