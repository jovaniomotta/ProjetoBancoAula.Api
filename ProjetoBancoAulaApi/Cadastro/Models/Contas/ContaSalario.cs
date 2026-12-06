public class ContaSalario : Conta
{
    protected ContaSalario() {}
    public ContaSalario(int numero, int clienteId, int agenciaId) : base(TipoConta.Salario, clienteId, agenciaId, numero) {}
    
}

