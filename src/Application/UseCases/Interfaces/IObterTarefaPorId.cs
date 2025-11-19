using DioTivit.Tarefas.Application.Dtos;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IObterTarefaPorId
{
    Task<TarefaDto?> ExecutarAsync(int id, CancellationToken ct);
}