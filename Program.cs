using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar banco SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=vendedores.db"));

// Registrar Repository e Service
builder.Services.AddScoped<IVendedorRepository, VendedorRepository>();
builder.Services.AddScoped<VendedorService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Criar banco automaticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Vendedores.Any())
    {
        db.Vendedores.AddRange(
            new Vendedor { Nome = "Carlos Silva", Vendas = 42, Meta = 40 },
            new Vendedor { Nome = "Ana Souza", Vendas = 35, Meta = 40 },
            new Vendedor { Nome = "Bruno Costa", Vendas = 50, Meta = 45 }
        );
        db.SaveChanges();
    }
}

// Rotas usando Service
app.MapGet("/vendedores", async (VendedorService service) =>
    await service.GetAll());

app.MapGet("/vendedores/{id}", async (int id, VendedorService service) =>
{
    var vendedor = await service.GetById(id);
    return vendedor is null ? Results.NotFound() : Results.Ok(vendedor);
});

app.MapGet("/vendedores/meta", async (VendedorService service) =>
    await service.GetQueBateramMeta());

app.MapPost("/vendedores", async (Vendedor novoVendedor, VendedorService service) =>
{
    var criado = await service.Create(novoVendedor);
    return Results.Created($"/vendedores/{criado.Id}", criado);
});

app.MapDelete("/vendedores/{id}", async (int id, VendedorService service) =>
{
    var deletado = await service.Delete(id);
    return deletado ? Results.NoContent() : Results.NotFound();
});

app.Run();

public class Vendedor
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Vendas { get; set; }
    public int Meta { get; set; }
}