using Microsoft.EntityFrameworkCore;
using HotelSistema.Data.Contexts;
using HotelSistema.BLL.Interfaces;
using HotelSistema.BLL.Services;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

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
    catch
    {
        // Ignora caso o banco ainda não esteja acessível no momento da inicialização de ferramentas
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
