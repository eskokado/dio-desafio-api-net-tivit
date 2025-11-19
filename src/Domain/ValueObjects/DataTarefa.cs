namespace DioTivit.Tarefas.Domain.ValueObjects;

public readonly struct DataTarefa
{
    public DateTime Valor { get; }

    public DataTarefa(DateTime valor)
    {
        Valor = DateTime.SpecifyKind(valor, DateTimeKind.Utc);
    }

    public override string ToString() => Valor.ToString("O");
}