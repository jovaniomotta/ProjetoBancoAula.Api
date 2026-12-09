public record ContaDetalheDto
{
    public int Id { get; init; }
    public TipoConta Tipo { get; init; }
    public decimal Saldo { get; init; }
    public int Numero { get; init; }
    public bool Ativa { get; init; }
    public required ClienteResponseDto Cliente { get; init; }
    public required AgenciaResponseDto Agencia { get; init; }
}