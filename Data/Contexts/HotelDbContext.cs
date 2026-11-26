using Microsoft.EntityFrameworkCore;
using HotelSistema.Model.Entities;

namespace HotelSistema.Data.Contexts
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
        {
        }

        // Tabelas do Sistema Hoteleiro
        public DbSet<CategoriaQuarto> CategoriasQuarto { get; set; }
        public DbSet<Cidade> Cidades { get; set; }
        public DbSet<Estado> Estados { get; set; }
        public DbSet<Hospede> Hospedes { get; set; }
        public DbSet<Pais> Paises { get; set; }
        public DbSet<Quarto> Quartos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        // Tabelas Comerciais / Fiscais (NFe)
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<Destinatario> Destinatarios { get; set; }
        public DbSet<Transportadora> Transportadoras { get; set; }
        public DbSet<Veiculo> Veiculos { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Nfe> Nfes { get; set; }
        public DbSet<ContasPagar> ContasPagar { get; set; }
        public DbSet<ProdutoNfe> ProdutosNfe { get; set; }

        // Acesso, Usuários e Auditoria
        public DbSet<Role> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Log> Logs { get; set; }

        // Unidade de Medida e Fiscal (NCM)
        public DbSet<UnidadeMedida> UnidadesMedida { get; set; }
        public DbSet<Ncm> Ncms { get; set; }

        // Financeiro (Formas e Condições de Pagamento)
        public DbSet<FormaPagamento> FormasPagamento { get; set; }
        public DbSet<CondicaoPagamento> CondicoesPagamento { get; set; }
        public DbSet<CondicaoPagamentoParcela> CondicoesPagamentoParcelas { get; set; }

        // Movimentação de Estoque
        public DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }

        // Marcas e Grupos de Produto
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<GrupoProduto> GruposProduto { get; set; }
        public DbSet<Modelo> Modelos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacionamento Modelo -> Marca
            modelBuilder.Entity<Modelo>(entity =>
            {
                entity.HasOne(m => m.Marca)
                      .WithMany(b => b.Modelos)
                      .HasForeignKey(m => m.IdMarca);
            });

            // Relacionamentos do Produto (Marca, Grupo, UnidadeMedida)
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasOne(p => p.Marca)
                      .WithMany(m => m.Produtos)
                      .HasForeignKey(p => p.IdMarca);

                entity.HasOne(p => p.Grupo)
                      .WithMany(g => g.Produtos)
                      .HasForeignKey(p => p.IdGrupo);

                entity.HasOne(p => p.UnidadeMedida)
                      .WithMany(u => u.Produtos)
                      .HasForeignKey(p => p.IdUnidade);
            });

            // Relacionamento Estado -> Pais
            modelBuilder.Entity<Estado>(entity =>
            {
                entity.HasOne(e => e.Pais)
                      .WithMany(p => p.Estados)
                      .HasForeignKey(e => e.PaisId);
            });

            // Relacionamento Cidade -> Estado
            modelBuilder.Entity<Cidade>(entity =>
            {
                entity.HasOne(c => c.Estado)
                      .WithMany(e => e.Cidades)
                      .HasForeignKey(c => c.EstadoId);
            });

            // Relacionamento Hospede -> Cidade e CondicaoPagamento
            modelBuilder.Entity<Hospede>(entity =>
            {
                entity.HasOne(h => h.Cidade)
                      .WithMany(c => c.Hospedes)
                      .HasForeignKey(h => h.IdCidade);

                entity.HasOne(h => h.CondicaoPagamento)
                      .WithMany(cp => cp.Hospedes)
                      .HasForeignKey(h => h.IdCondicaoPagamento);
            });

            // Chave Composta: Veiculo (id_veiculo, veic_placa)
            modelBuilder.Entity<Veiculo>(entity =>
            {
                entity.HasKey(v => new { v.IdVeiculo, v.Placa });

                entity.HasOne(v => v.Transportadora)
                      .WithMany()
                      .HasForeignKey(v => v.TranspCodigo);

                entity.HasOne(v => v.Estado)
                      .WithMany()
                      .HasForeignKey(v => v.IdEstado);
            });

            // Chave Composta: Nfe (nfe_modelo, nfe_serie, nfe_numero, forn_codigo)
            modelBuilder.Entity<Nfe>(entity =>
            {
                entity.HasKey(n => new { n.Modelo, n.Serie, n.Numero, n.FornCodigo });

                entity.HasOne(n => n.Fornecedor)
                      .WithMany()
                      .HasForeignKey(n => n.FornCodigo);

                entity.HasOne(n => n.Destinatario)
                      .WithMany()
                      .HasForeignKey(n => n.DestCodigo);

                entity.HasOne(n => n.Transportadora)
                      .WithMany()
                      .HasForeignKey(n => n.TranspCodigo);
            });

            // Chave Composta: ContasPagar (nfe_modelo, nfe_serie, nfe_numero, forn_codigo, fat_parcela)
            modelBuilder.Entity<ContasPagar>(entity =>
            {
                entity.HasKey(cp => new { cp.Modelo, cp.Serie, cp.Numero, cp.FornCodigo, cp.Parcela });

                entity.HasOne(cp => cp.Nfe)
                      .WithMany(n => n.ContasPagar)
                      .HasForeignKey(cp => new { cp.Modelo, cp.Serie, cp.Numero, cp.FornCodigo });
            });

            // Chave Composta: ProdutoNfe (nfe_modelo, nfe_serie, nfe_numero, forn_codigo, prod_codigo)
            modelBuilder.Entity<ProdutoNfe>(entity =>
            {
                entity.HasKey(pn => new { pn.Modelo, pn.Serie, pn.Numero, pn.FornCodigo, pn.ProdCodigo });

                entity.HasOne(pn => pn.Nfe)
                      .WithMany(n => n.ProdutosNfe)
                      .HasForeignKey(pn => new { pn.Modelo, pn.Serie, pn.Numero, pn.FornCodigo });

                entity.HasOne(pn => pn.Produto)
                      .WithMany()
                      .HasForeignKey(pn => pn.ProdCodigo);
            });
        }
    }
}
