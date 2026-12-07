public abstract class Conta
{
    protected Conta () {}
    protected Conta(TipoConta tipo, int clienteId, int agenciaId, int numero)
    {
        Tipo = tipo;
        ClienteId = clienteId;
        AgenciaId = agenciaId;
        Numero = numero;
    }
    public int Id { get; private set; }
    public TipoConta Tipo { get; private set; }
    public decimal Saldo { get; private set; }
     public int Numero { get; private set; }
     public bool Ativa { get; private set; } = true;
    
    

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int AgenciaId { get; set; }
    public Agencia? Agencia { get; set; }
    // public List<Transacao> Transacoes { get; set; } = new ();
    // public List<Emprestimo> Emprestimos { get; set; } = new ();
    // public List<Cartao> Cartoes { get; set; } = new ();

    public void Depositar(decimal valor)
    {
        if(valor <= 0)
            //throw new ArgumentException("Valor de depósito deve ser maior que zero.");
            if (!Ativa) //throw new InvalidOperationException("Conta encerrada.");
            Saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        if(valor <= 0)
            //throw new ArgumentException("Valor de saque deve ser maior que zero.");
            if (!Ativa) //throw new InvalidOperationException("Conta encerrada.");
            if (valor > Saldo)
                //throw new InvalidOperationException("Saldo insuficiente.");
            Saldo -= valor;

    }
    
    public void Encerrar()
    {
        if (!Ativa)
            //throw new InvalidOperationException("Conta já encerrada.");
        if (Saldo != 0)
            //throw new InvalidOperationException("Conta não pode ser encerrada com saldo diferente de zero.");
            Ativa = false;
    }


}