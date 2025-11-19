using DioTivit.Tarefas.Application.Dtos;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IAtualizarTarefa
{
    Task<bool> ExecutarAsync(int id, TarefaDto dto, CancellationToken ct);
}