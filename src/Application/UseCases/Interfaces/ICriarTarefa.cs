using DioTivit.Tarefas.Application.Dtos;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface ICriarTarefa
{
    Task<int> ExecutarAsync(TarefaDto dto, CancellationToken ct);
}