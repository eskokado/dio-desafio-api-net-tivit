using DioTivit.Tarefas.Application.Dtos;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IObterPorData
{
    Task<List<TarefaDto>> ExecutarAsync(DateTime data, CancellationToken ct);
}