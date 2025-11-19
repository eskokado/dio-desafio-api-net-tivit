namespace DioTivit.Tarefas.Domain.ValueObjects;

public sealed class Titulo
{
    public const int MaxLength = 200;
    public string Valor { get; }

    public Titulo(string valor)
    {
        valor = valor?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("Título é obrigatório");
        if (valor.Length > MaxLength)
            throw new ArgumentException($"Título deve ter até {MaxLength} caracteres");
        Valor = valor;
    }

    public override string ToString() => Valor;
}