using Microsoft.EntityFrameworkCore;
public class ContaRepository : IContaRepository
{
    private readonly BancoContext _context;

    public ContaRepository(BancoContext context) => _context = context;

    public async Task<List<Conta>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var query = _context.Set<Conta>().AsNoTracking().AsQueryable();

        if (clienteId.HasValue)
            query = query.Where(c => c.ClienteId == clienteId.Value);

        if (agenciaId.HasValue)
            query = query.Where(c => c.AgenciaId == agenciaId.Value);

        if (tipo.HasValue)
            query = query.Where(c => c.Tipo == tipo.Value);

        if (ativa.HasValue)
            query = query.Where(c => c.Ativa == ativa.Value);

        return await query.OrderBy(c => c.Numero).ToListAsync();
    }

    public async Task<Conta> ObterPorIdAsync(int id) => (await _context.Set<Conta>().FirstOrDefaultAsync(c => c.Id == id))!;

    public Task<Conta?> ObterDetalheAsync(int id) => _context.Set<Conta>()
        .AsNoTracking()
        .Include(c => c.Cliente)
        .Include(c => c.Agencia)
        .FirstOrDefaultAsync(c => c.Id == id);
    


    public async Task<bool> NumeroExisteAsync(int numero)
    {
        return await _context.Set<Conta>().AnyAsync(c => c.Numero == numero);
    }

    public async Task AdicionarAsync(Conta conta)
    {
        _context.Set<Conta>().Add(conta);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Conta conta)
    {
        await _context.SaveChangesAsync();
    }

}   