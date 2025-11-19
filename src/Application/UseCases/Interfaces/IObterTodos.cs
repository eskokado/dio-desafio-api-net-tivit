using DioTivit.Tarefas.Application.Dtos;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IObterTodos
{
    Task<List<TarefaDto>> ExecutarAsync(CancellationToken ct);
}