public class VendedorService
{
    private readonly IVendedorRepository _repository;

    public VendedorService(IVendedorRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Vendedor>> GetAll() =>
        await _repository.GetAll();

    public async Task<Vendedor?> GetById(int id) =>
        await _repository.GetById(id);

    public async Task<Vendedor> Create(Vendedor vendedor) =>
        await _repository.Create(vendedor);

    public async Task<bool> Delete(int id) =>
        await _repository.Delete(id);

    // Regra de negocio — so aqui!
    public async Task<List<Vendedor>> GetQueBateramMeta()
    {
        var todos = await _repository.GetAll();
        return todos.Where(v => v.Vendas >= v.Meta).ToList();
    }
}