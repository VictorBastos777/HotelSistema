using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelSistema.Data.Contexts;
using HotelSistema.BLL.Interfaces;
using HotelSistema.BLL.Services;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Proteção CSRF em todo POST do site, inclusive nos cadastros rápidos dos pop-ups
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// BLL Services
builder.Services.AddScoped<IHospedeService, HospedeService>();
builder.Services.AddScoped<IQuartoService, QuartoService>();
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<ICategoriaQuartoService, CategoriaQuartoService>();
builder.Services.AddScoped<IPaisService, PaisService>();
builder.Services.AddScoped<IEstadoService, EstadoService>();
builder.Services.AddScoped<ICidadeService, CidadeService>();
builder.Services.AddScoped<ICondicaoPagamentoService, CondicaoPagamentoService>();
builder.Services.AddScoped<IFormaPagamentoService, FormaPagamentoService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IMarcaService, MarcaService>();
builder.Services.AddScoped<IGrupoProdutoService, GrupoProdutoService>();
builder.Services.AddScoped<IUnidadeMedidaService, UnidadeMedidaService>();
builder.Services.AddScoped<IModeloService, ModeloService>();
builder.Services.AddScoped<ICompraService, CompraService>();
builder.Services.AddScoped<IFornecedorService, FornecedorService>();
builder.Services.AddScoped<ITransportadoraService, TransportadoraService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
        db.Database.ExecuteSqlRaw(@"
            ALTER TABLE tbcondicao_pagamento ADD COLUMN IF NOT EXISTS desconto numeric(10,2) DEFAULT 0;
            ALTER TABLE tbcondicao_pagamento ADD COLUMN IF NOT EXISTS multa numeric(10,2) DEFAULT 0;
            ALTER TABLE tbcondicao_pagamento ADD COLUMN IF NOT EXISTS juros numeric(10,2) DEFAULT 0;
            ALTER TABLE tbcondicao_pagamento_parcela ADD COLUMN IF NOT EXISTS id_forma_pagamento integer NULL REFERENCES tbforma_pagamento(id_forma_pagamento);
        ");
    }
    catch (Exception ex)
    {
        // Sem o banco pronto nenhuma tela funciona: registra o motivo e não abre o sistema
        app.Logger.LogCritical(ex,
            "O sistema não foi iniciado porque houve falha ao preparar o banco de dados. " +
            "Confira se o PostgreSQL está ligado, se a conexão \"DefaultConnection\" está correta " +
            "e se as tabelas do sistema existem. Motivo: {Motivo}", ex.Message);

        Environment.ExitCode = 1;
        await app.DisposeAsync(); // grava os logs pendentes antes de sair
        return;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
