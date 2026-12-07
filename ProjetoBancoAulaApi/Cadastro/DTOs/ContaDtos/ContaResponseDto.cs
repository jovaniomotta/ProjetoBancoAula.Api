public record ContaResponseDto()
{
    public ContaResponseDto(int id, TipoConta tipo, decimal saldo, int numero, bool ativa, int clienteId, int agenciaId) : this()
    {
        Id = id;
        Tipo = tipo;
        Saldo = saldo;
        Numero = numero;
        Ativa = ativa;
        ClienteId = clienteId;
        AgenciaId = agenciaId;
    }

    public int Id { get; init; }
    public TipoConta Tipo { get; init; }
    public decimal Saldo { get; init; }
    public int Numero { get; init; }
    public bool Ativa { get; init; }
    public int ClienteId { get; init; }
    public int AgenciaId { get; init; }
}