using DioTivit.Tarefas.Domain.Entities;
using DioTivit.Tarefas.Domain.Enums;
using DioTivit.Tarefas.Domain.Repositories;
using DioTivit.Tarefas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DioTivit.Tarefas.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly TarefasDbContext _db;
    public TarefaRepository(TarefasDbContext db) => _db = db;

    public Task<Tarefa?> ObterPorIdAsync(int id, CancellationToken ct)
        => _db.Tarefas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Tarefa>> ObterTodosAsync(CancellationToken ct)
        => _db.Tarefas.AsNoTracking().ToListAsync(ct);

    public Task<List<Tarefa>> ObterPorTituloAsync(string titulo, CancellationToken ct)
        => _db.Tarefas.AsNoTracking().Where(x => x.Titulo.Valor.Contains(titulo)).ToListAsync(ct);

    public Task<List<Tarefa>> ObterPorDataAsync(DateTime data, CancellationToken ct)
        => _db.Tarefas.AsNoTracking().Where(x => x.Data.Date == data.Date).ToListAsync(ct);

    public Task<List<Tarefa>> ObterPorStatusAsync(StatusTarefa status, CancellationToken ct)
        => _db.Tarefas.AsNoTracking().Where(x => x.Status == status).ToListAsync(ct);

    public async Task AdicionarAsync(Tarefa tarefa, CancellationToken ct)
    {
        _db.Tarefas.Add(tarefa);
        await _db.SaveChangesAsync(ct);
    }

    public async Task AtualizarAsync(Tarefa tarefa, CancellationToken ct)
    {
        _db.Tarefas.Update(tarefa);
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoverAsync(Tarefa tarefa, CancellationToken ct)
    {
        _db.Tarefas.Remove(tarefa);
        await _db.SaveChangesAsync(ct);
    }
}