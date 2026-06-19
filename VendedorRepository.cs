using Microsoft.EntityFrameworkCore;

public interface IVendedorRepository
{
    Task<List<Vendedor>> GetAll();
    Task<Vendedor?> GetById(int id);
    Task<Vendedor> Create(Vendedor vendedor);
    Task<bool> Delete(int id);
}

public class VendedorRepository : IVendedorRepository
{
    private readonly AppDbContext _db;

    public VendedorRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Vendedor>> GetAll() =>
        await _db.Vendedores.ToListAsync();

    public async Task<Vendedor?> GetById(int id) =>
        await _db.Vendedores.FindAsync(id);

    public async Task<Vendedor> Create(Vendedor vendedor)
    {
        _db.Vendedores.Add(vendedor);
        await _db.SaveChangesAsync();
        return vendedor;
    }

    public async Task<bool> Delete(int id)
    {
        var vendedor = await _db.Vendedores.FindAsync(id);
        if (vendedor is null) return false;
        _db.Vendedores.Remove(vendedor);
        await _db.SaveChangesAsync();
        return true;
    }
}