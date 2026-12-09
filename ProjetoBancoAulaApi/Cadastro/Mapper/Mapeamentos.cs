public static class Mapeamentos
{
    public static ContaResponseDto ToResponse(this Conta c) => new (c.Id, c.Tipo, c.Saldo, c.Numero, c.Ativa, c.ClienteId, c.AgenciaId);
   
    public static ContaDetalheDto ToDetalhe(this Conta c) => new()
    {
        Id = c.Id,
        Tipo = c.Tipo,
        Saldo = c.Saldo,
        Numero = c.Numero,
        Ativa = c.Ativa,
        Cliente = c.Cliente?.ToResponse()!,
        Agencia = c.Agencia?.ToResponse()!
    };


     public static ClienteResponseDto ToResponse(this Cliente c) => new (c.Id, c.Nome, c.Cpf, c.Email, c.Cidade);

       public static AgenciaResponseDto ToResponse(this Agencia c) => new (c.Id, c.Nome, c.Cidade);
   

}
