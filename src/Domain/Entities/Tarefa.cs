using DioTivit.Tarefas.Domain.Enums;
using DioTivit.Tarefas.Domain.ValueObjects;

namespace DioTivit.Tarefas.Domain.Entities;

public class Tarefa
{
    public int Id { get; private set; }
    public Titulo Titulo { get; private set; }
    public Descricao Descricao { get; private set; }
    public DateTime Data { get; private set; }
    public StatusTarefa Status { get; private set; }

    private Tarefa() { }

    public Tarefa(Titulo titulo, Descricao descricao, DateTime data, StatusTarefa status)
    {
        Titulo = titulo;
        Descricao = descricao;
        Data = DateTime.SpecifyKind(data, DateTimeKind.Utc);
        Status = status;
    }

    public void Atualizar(Titulo titulo, Descricao descricao, DateTime data, StatusTarefa status)
    {
        Titulo = titulo;
        Descricao = descricao;
        Data = DateTime.SpecifyKind(data, DateTimeKind.Utc);
        Status = status;
    }
}