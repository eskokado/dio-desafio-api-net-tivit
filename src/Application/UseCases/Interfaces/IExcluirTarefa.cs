namespace DioTivit.Tarefas.Application.UseCases.Interfaces;

public interface IExcluirTarefa
{
    Task<bool> ExecutarAsync(int id, CancellationToken ct);
}