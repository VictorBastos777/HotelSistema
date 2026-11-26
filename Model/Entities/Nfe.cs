using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelSistema.Model.Entities
{
    [Table("tbnfe")]
    public class Nfe
    {
        [Column("nfe_modelo")]
        public int Modelo { get; set; }

        [Column("nfe_serie")]
        public int Serie { get; set; }

        [Column("nfe_numero")]
        public int Numero { get; set; }

        [Column("forn_codigo")]
        public int FornCodigo { get; set; }

        [Column("nfe_tipo")]
        public string? Tipo { get; set; }

        [Column("nfe_chave_acesso")]
        public string? ChaveAcesso { get; set; }

        [Column("nfe_protocolo")]
        public string? Protocolo { get; set; }

        [Column("nfe_data_protocolo", TypeName = "date")]
        public DateTime? DataProtocolo { get; set; }

        [Column("nfe_hora_protocolo", TypeName = "time without time zone")]
        public TimeSpan? HoraProtocolo { get; set; }

        [Column("nfe_data_emissao", TypeName = "date")]
        public DateTime? DataEmissao { get; set; }

        [Column("nfe_data_saida", TypeName = "date")]
        public DateTime? DataSaida { get; set; }

        [NotMapped]
        public DateTime? DataEntrada { get => DataSaida; set => DataSaida = value; }

        [Column("nfe_hora_saida", TypeName = "time without time zone")]
        public TimeSpan? HoraSaida { get; set; }

        [NotMapped]
        public TimeSpan? HoraEntrada { get => HoraSaida; set => HoraSaida = value; }

        [Column("nfe_frete_conta")]
        public string? FreteConta { get; set; }

        [Column("nfe_base_cal_icms")]
        public decimal? BaseCalculoIcms { get; set; }

        [Column("nfe_valor_icms")]
        public decimal? ValorIcms { get; set; }

        [Column("nfe_base_cal_icms_sub_trib")]
        public decimal? BaseCalculoIcmsSubTrib { get; set; }

        [Column("nfe_valor_icms_sub_trib")]
        public decimal? ValorIcmsSubTrib { get; set; }

        [Column("nfe_valor_frete")]
        public decimal? ValorFrete { get; set; }

        [Column("nfe_valor_seguro")]
        public decimal? ValorSeguro { get; set; }

        [Column("nfe_valor_desconto")]
        public decimal? ValorDesconto { get; set; }

        [Column("nfe_outras_desp_acessorias")]
        public decimal? OutrasDespAcessorias { get; set; }

        [Column("nfe_valor_ipi")]
        public decimal? ValorIpi { get; set; }

        [Column("nfe_quantidade_volumes")]
        public int? QuantidadeVolumes { get; set; }

        [Column("nfe_especie")]
        public string? Especie { get; set; }

        [Column("nfe_marca")]
        public string? Marca { get; set; }

        [Column("nfe_numeracao")]
        public string? Numeracao { get; set; }

        [Column("nfe_peso_bruto")]
        public decimal? PesoBruto { get; set; }

        [Column("nfe_peso_liquido")]
        public decimal? PesoLiquido { get; set; }

        [Column("dest_codigo")]
        public int? DestCodigo { get; set; }

        [Column("transp_codigo")]
        public int? TranspCodigo { get; set; }

        [Column("nfe_nat_oper")]
        public string? NatOper { get; set; }

        [Column("nfe_inf_comp")]
        public string? InfComp { get; set; }

        [Column("id_forma_pagamento")]
        public int? IdFormaPagamento { get; set; }

        [Column("id_cond_pagamento")]
        public int? IdCondPagamento { get; set; }

        [Column("nfe_pagina")]
        public int? Pagina { get; set; } = 1;

        [Column("id_veiculo")]
        public int? IdVeiculo { get; set; }

        [ForeignKey(nameof(FornCodigo))]
        public virtual Fornecedor? Fornecedor { get; set; }

        [ForeignKey(nameof(DestCodigo))]
        public virtual Destinatario? Destinatario { get; set; }

        [ForeignKey(nameof(TranspCodigo))]
        public virtual Transportadora? Transportadora { get; set; }

        [ForeignKey(nameof(IdFormaPagamento))]
        public virtual FormaPagamento? FormaPagamento { get; set; }

        [ForeignKey(nameof(IdCondPagamento))]
        public virtual CondicaoPagamento? CondicaoPagamento { get; set; }

        public virtual ICollection<ContasPagar> ContasPagar { get; set; } = new List<ContasPagar>();
        public virtual ICollection<ProdutoNfe> ProdutosNfe { get; set; } = new List<ProdutoNfe>();
    }
}
