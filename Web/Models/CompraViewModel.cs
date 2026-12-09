using System;
using System.ComponentModel.DataAnnotations;

namespace HotelSistema.Web.Models
{
    public class CompraViewModel
    {
        // -------------------------------------------------------------------------
        // 1. Identificação da nota
        // -------------------------------------------------------------------------
        [Required(ErrorMessage = "O Número da NF-e é obrigatório.")]
        [Display(Name = "Número da NF-e")]
        public int Numero { get; set; }

        [Required(ErrorMessage = "A Série é obrigatória.")]
        [Display(Name = "Série")]
        public int Serie { get; set; } = 1;

        [Required(ErrorMessage = "O Modelo é obrigatório.")]
        [Display(Name = "Modelo")]
        public int Modelo { get; set; } = 55;

        [Display(Name = "Página")]
        public int Pagina { get; set; } = 1;

        [Required(ErrorMessage = "Selecione o Fornecedor.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um fornecedor.")]
        [Display(Name = "Fornecedor")]
        public int FornCodigo { get; set; }

        public string? NomeFornecedor { get; set; }

        [Display(Name = "Natureza da operação")]
        public string? NatOper { get; set; }

        [Display(Name = "Data de emissão")]
        [DataType(DataType.Date)]
        public DateTime? DataEmissao { get; set; } = DateTime.Today;

        [Display(Name = "Data de entrada")]
        [DataType(DataType.Date)]
        public DateTime? DataEntrada { get; set; } = DateTime.Today;

        [Display(Name = "Hora de entrada")]
        [DataType(DataType.Time)]
        public TimeSpan? HoraEntrada { get; set; }

        [Display(Name = "Forma de pagamento")]
        public int? IdFormaPagamento { get; set; }

        public string? NomeFormaPagamento { get; set; }

        [Display(Name = "Condição de pagamento")]
        public int? IdCondPagamento { get; set; }

        public string? NomeCondPagamento { get; set; }

        // -------------------------------------------------------------------------
        // 2. Autorização fiscal
        // -------------------------------------------------------------------------
        [Display(Name = "Protocolo de acesso")]
        public string? Protocolo { get; set; }

        [Display(Name = "Data do protocolo")]
        [DataType(DataType.Date)]
        public DateTime? DataProtocolo { get; set; }

        [Display(Name = "Hora do protocolo")]
        [DataType(DataType.Time)]
        public TimeSpan? HoraProtocolo { get; set; }

        [Display(Name = "Chave de acesso")]
        [StringLength(44, ErrorMessage = "A chave de acesso deve ter no máximo 44 dígitos.")]
        public string? ChaveAcesso { get; set; }

        // -------------------------------------------------------------------------
        // 3. Valores Comerciais (Sem Impostos)
        // -------------------------------------------------------------------------
        [Display(Name = "Frete")]
        public decimal? ValorFrete { get; set; }

        [Display(Name = "Seguro")]
        public decimal? ValorSeguro { get; set; }

        [Display(Name = "Desconto")]
        public decimal? ValorDesconto { get; set; }

        [Display(Name = "Outras despesas")]
        public decimal? OutrasDespAcessorias { get; set; }

        // -------------------------------------------------------------------------
        // 4. Transporte e volumes
        // -------------------------------------------------------------------------
        [Display(Name = "Transportador")]
        public int? TranspCodigo { get; set; }

        public string? NomeTransportadora { get; set; }

        [Display(Name = "Frete por conta")]
        public string? FreteConta { get; set; }

        [Display(Name = "Veículo")]
        public int? IdVeiculo { get; set; }

        public string? PlacaVeiculo { get; set; }

        [Display(Name = "Quantidade de volumes")]
        public int? QuantidadeVolumes { get; set; }

        [Display(Name = "Espécie")]
        public string? Especie { get; set; }

        [Display(Name = "Marca")]
        public string? Marca { get; set; }

        [Display(Name = "Numeração")]
        public string? Numeracao { get; set; }

        [Display(Name = "Peso bruto")]
        public decimal? PesoBruto { get; set; }

        [Display(Name = "Peso líquido")]
        public decimal? PesoLiquido { get; set; }

        // ==========================================
        // 5. ITENS DA COMPRA (PRODUTOS)
        // ==========================================
        public List<CompraItemViewModel> Itens { get; set; } = new();

        public decimal ValorTotalProdutos => Itens.Sum(i => i.Subtotal);

        // Nunca negativo: mesma regra do CompraService (desconto maior que a nota = total zero)
        public decimal ValorTotalNota => Math.Max(0, ValorTotalProdutos + (ValorFrete ?? 0) + (ValorSeguro ?? 0) + (OutrasDespAcessorias ?? 0) - (ValorDesconto ?? 0));

        // ==========================================
        // 6. CONTAS A PAGAR / PARCELAS
        // ==========================================
        public List<CompraParcelaViewModel> Parcelas { get; set; } = new();
    }

    public class CompraParcelaViewModel
    {
        public int Parcela { get; set; }
        public DateTime? Vencimento { get; set; }
        public decimal Valor { get; set; }
    }
}
