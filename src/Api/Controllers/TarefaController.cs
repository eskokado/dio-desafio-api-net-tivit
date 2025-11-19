using DioTivit.Tarefas.Application.Dtos;
using DioTivit.Tarefas.Application.UseCases.Interfaces;
using DioTivit.Tarefas.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DioTivit.Tarefas.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TarefaController : ControllerBase
{
    private readonly ICriarTarefa _criar;
    private readonly IAtualizarTarefa _atualizar;
    private readonly IExcluirTarefa _excluir;
    private readonly IObterTarefaPorId _obterPorId;
    private readonly IObterTodos _obterTodos;
    private readonly IObterPorTitulo _obterPorTitulo;
    private readonly IObterPorData _obterPorData;
    private readonly IObterPorStatus _obterPorStatus;

    public TarefaController(
        ICriarTarefa criar,
        IAtualizarTarefa atualizar,
        IExcluirTarefa excluir,
        IObterTarefaPorId obterPorId,
        IObterTodos obterTodos,
        IObterPorTitulo obterPorTitulo,
        IObterPorData obterPorData,
        IObterPorStatus obterPorStatus)
    {
        _criar = criar;
        _atualizar = atualizar;
        _excluir = excluir;
        _obterPorId = obterPorId;
        _obterTodos = obterTodos;
        _obterPorTitulo = obterPorTitulo;
        _obterPorData = obterPorData;
        _obterPorStatus = obterPorStatus;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TarefaDto>> ObterPorId(int id, CancellationToken ct)
    {
        var dto = await _obterPorId.ExecutarAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("ObterTodos")]
    public async Task<ActionResult<List<TarefaDto>>> ObterTodos(CancellationToken ct)
    {
        var lista = await _obterTodos.ExecutarAsync(ct);
        return Ok(lista);
    }

    [HttpGet("ObterPorTitulo")]
    public async Task<ActionResult<List<TarefaDto>>> ObterPorTitulo([FromQuery] string titulo, CancellationToken ct)
    {
        var lista = await _obterPorTitulo.ExecutarAsync(titulo, ct);
        return Ok(lista);
    }

    [HttpGet("ObterPorData")]
    public async Task<ActionResult<List<TarefaDto>>> ObterPorData([FromQuery] DateTime data, CancellationToken ct)
    {
        var lista = await _obterPorData.ExecutarAsync(data, ct);
        return Ok(lista);
    }

    [HttpGet("ObterPorStatus")]
    public async Task<ActionResult<List<TarefaDto>>> ObterPorStatus([FromQuery] string status, CancellationToken ct)
    {
        if (!Enum.TryParse<StatusTarefa>(status, true, out var st))
            return BadRequest("Status inválido. Use 'Pendente' ou 'Finalizado'.");
        var lista = await _obterPorStatus.ExecutarAsync(st, ct);
        return Ok(lista);
    }

    [HttpPost]
    public async Task<ActionResult<TarefaDto>> Criar([FromBody] TarefaDto dto, CancellationToken ct)
    {
        var id = await _criar.ExecutarAsync(dto, ct);
        dto.Id = id;
        return CreatedAtAction(nameof(ObterPorId), new { id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] TarefaDto dto, CancellationToken ct)
    {
        var ok = await _atualizar.ExecutarAsync(id, dto, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        var ok = await _excluir.ExecutarAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}