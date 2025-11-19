using DioTivit.Tarefas.Domain.Entities;
using DioTivit.Tarefas.Domain.Enums;

namespace DioTivit.Tarefas.Domain.Repositories;

public interface ITarefaRepository
{
    Task<Tarefa?> ObterPorIdAsync(int id, CancellationToken ct);
    Task<List<Tarefa>> ObterTodosAsync(CancellationToken ct);
    Task<List<Tarefa>> ObterPorTituloAsync(string titulo, CancellationToken ct);
    Task<List<Tarefa>> ObterPorDataAsync(DateTime data, CancellationToken ct);
    Task<List<Tarefa>> ObterPorStatusAsync(StatusTarefa status, CancellationToken ct);
    Task AdicionarAsync(Tarefa tarefa, CancellationToken ct);
    Task AtualizarAsync(Tarefa tarefa, CancellationToken ct);
    Task RemoverAsync(Tarefa tarefa, CancellationToken ct);
}