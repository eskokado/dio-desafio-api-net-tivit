using DioTivit.Tarefas.Application.Dtos;

namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IObterPorTitulo
{
    Task<List<TarefaDto>> ExecutarAsync(string titulo, CancellationToken ct);
}