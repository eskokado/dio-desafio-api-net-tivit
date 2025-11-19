using DioTivit.Tarefas.Application.Dtos;
using DioTivit.Tarefas.Domain.Enums;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IObterPorStatus
{
    Task<List<TarefaDto>> ExecutarAsync(StatusTarefa status, CancellationToken ct);
}