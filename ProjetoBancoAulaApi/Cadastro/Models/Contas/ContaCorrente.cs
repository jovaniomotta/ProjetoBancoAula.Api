public class ContaCorrente : Conta
{
    protected ContaCorrente() {}
    public ContaCorrente(int numero, int clienteId, int agenciaId) : base(TipoConta.Corrente, clienteId, agenciaId, numero) {}
    
}