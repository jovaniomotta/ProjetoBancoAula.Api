public static class Mapeamentos
{
    public static ContaResponseDto toResponse(this Conta c) => new(c.Id, c.Tipo, c.Saldo, c.Numero, c.Ativa, c.ClienteId, c.AgenciaId);
   
    
    public static ContaDetalheDto toDetalhe(this Conta c) => new(c.Id, c.Tipo, c.Saldo, c.Numero, c.Ativa);
    //cliente response dto e agencia response dto
}
