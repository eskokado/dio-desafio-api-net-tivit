namespace DioTivit.Tarefas.Domain.ValueObjects;

public sealed class Descricao
{
    public const int MaxLength = 1000;
    public string? Valor { get; }

    public Descricao(string? valor)
    {
        valor = valor?.Trim();
        if (!string.IsNullOrEmpty(valor) && valor.Length > MaxLength)
            throw new ArgumentException($"Descrição deve ter até {MaxLength} caracteres");
        Valor = valor;
    }

    public override string? ToString() => Valor;
}