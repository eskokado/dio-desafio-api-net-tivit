using DioTivit.Tarefas.Application.Dtos;
using DioTivit.Tarefas.Application.UseCases.Interfaces;
using DioTivit.Tarefas.Domain.Entities;
using DioTivit.Tarefas.Domain.Enums;
using DioTivit.Tarefas.Domain.Repositories;
using DioTivit.Tarefas.Domain.ValueObjects;

namespace DioTivit.Tarefas.Application.UseCases.Implementacoes;

public class TarefaUseCases : ICriarTarefa, IAtualizarTarefa, IExcluirTarefa, IObterTarefaPorId, IObterTodos, IObterPorTitulo, IObterPorData, IObterPorStatus
{
    private readonly ITarefaRepository _repo;
    public TarefaUseCases(ITarefaRepository repo) => _repo = repo;

    public async Task<int> ExecutarAsync(TarefaDto dto, CancellationToken ct)
    {
        var entidade = new Tarefa(new Titulo(dto.Titulo), new Descricao(dto.Descricao), dto.Data, dto.Status);
        await _repo.AdicionarAsync(entidade, ct);
        return entidade.Id;
    }

    public async Task<bool> ExecutarAsync(int id, TarefaDto dto, CancellationToken ct)
    {
        var existente = await _repo.ObterPorIdAsync(id, ct);
        if (existente is null) return false;
        existente.Atualizar(new Titulo(dto.Titulo), new Descricao(dto.Descricao), dto.Data, dto.Status);
        await _repo.AtualizarAsync(existente, ct);
        return true;
    }

    async Task<bool> IExcluirTarefa.ExecutarAsync(int id, CancellationToken ct)
    {
        var existente = await _repo.ObterPorIdAsync(id, ct);
        if (existente is null) return false;
        await _repo.RemoverAsync(existente, ct);
        return true;
    }

    async Task<TarefaDto?> IObterTarefaPorId.ExecutarAsync(int id, CancellationToken ct)
    {
        var t = await _repo.ObterPorIdAsync(id, ct);
        return t is null ? null : Map(t);
    }

    public async Task<List<TarefaDto>> ExecutarAsync(CancellationToken ct)
    {
        var lista = await _repo.ObterTodosAsync(ct);
        return lista.Select(Map).ToList();
    }

    public async Task<List<TarefaDto>> ExecutarAsync(string titulo, CancellationToken ct)
    {
        var lista = await _repo.ObterPorTituloAsync(titulo, ct);
        return lista.Select(Map).ToList();
    }

    public async Task<List<TarefaDto>> ExecutarAsync(DateTime data, CancellationToken ct)
    {
        var lista = await _repo.ObterPorDataAsync(data, ct);
        return lista.Select(Map).ToList();
    }

    public async Task<List<TarefaDto>> ExecutarAsync(StatusTarefa status, CancellationToken ct)
    {
        var lista = await _repo.ObterPorStatusAsync(status, ct);
        return lista.Select(Map).ToList();
    }

    private static TarefaDto Map(Tarefa t) => new()
    {
        Id = t.Id,
        Titulo = t.Titulo.Valor,
        Descricao = t.Descricao.Valor,
        Data = t.Data,
        Status = t.Status
    };
}