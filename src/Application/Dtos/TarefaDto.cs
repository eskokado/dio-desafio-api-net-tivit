using DioTivit.Tarefas.Domain.Enums;

namespace DioTivit.Tarefas.Application.Dtos;

public class TarefaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime Data { get; set; }
    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
}