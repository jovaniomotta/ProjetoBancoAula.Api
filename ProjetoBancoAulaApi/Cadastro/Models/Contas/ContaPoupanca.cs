public class ContaPoupanca : Conta
{
    protected ContaPoupanca() {}
    public ContaPoupanca(int numero, int clienteId, int agenciaId) : base(TipoConta.Poupanca, clienteId, agenciaId, numero) {}
    
}