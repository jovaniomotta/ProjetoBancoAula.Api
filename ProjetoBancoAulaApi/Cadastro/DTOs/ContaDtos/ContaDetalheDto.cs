public record ContaDetalheDto()
{
    public ContaDetalheDto(int id, TipoConta tipo, decimal saldo, int numero, bool ativa)
    {
        Id = id;
        Tipo = tipo;
        Saldo = saldo;
        Numero = numero;
        Ativa = ativa;
    }

    public int Id { get; init; }
    public TipoConta Tipo { get; init; }
    public decimal Saldo { get; init; }
    public int Numero { get; init; }
    public bool Ativa { get; init; }
    // public ClienteResponseDto Cliente { get; init; }
    // public AgenciaResponseDto Agencia { get; init; }
}