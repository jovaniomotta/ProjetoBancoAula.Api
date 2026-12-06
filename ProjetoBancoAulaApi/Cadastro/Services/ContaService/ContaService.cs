public class ContaService : IContaService
{
    private readonly IContaRepository _contaRepository;
    // private readonly IClienteRepository _clienteRepository;
    // private readonly IAgenciaRepository _agenciaRepository;
    public ContaService(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
        // _clienteRepository = clienteRepository;
        // _agenciaRepository = agenciaRepository;
    }
    
        public async Task<IEnumerable<ContaResponseDto>> ListarContasAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var contas = await _contaRepository.ListarAsync(clienteId, agenciaId, tipo, ativa);
        return contas.Select(c => c.toResponse()).ToList();
    }
     public async Task<ContaDetalheDto> ObterAsync(int id)
    {
        var conta = await _contaRepository.ObterAsync(id) ?? throw new KeyNotFoundException($"Conta com ID {id} não encontrada.")/*To do criar middleware e tratar*/;
        return conta.toDetalhe();
    }
    public async Task<ContaResponseDto> AbrirAsync(AbrirContaDto dto)
    {
        var tipo = dto.Tipo;
        if (!Enum.IsDefined(tipo))
            throw new ArgumentException($"Tipo de conta inválido");
        if (await _contaRepository.ExisteContaComNumeroAsync(dto.Numero))
            throw new InvalidOperationException($"Já existe uma conta com o número {dto.Numero}.");
        // To do criar cliente repository e agencia repository e validar se existe cliente e agencia com os ids passados
        // if (await _clienteRepository.ExisteContaComClienteIdAsync(dto.ClienteId))
        //     throw new InvalidOperationException($"O cliente com ID {dto.ClienteId} já possui uma conta.");
        // if (await _agenciaRepository.ExisteContaComAgenciaIdAsync(dto.AgenciaId))
        //     throw new InvalidOperationException($"A agência com ID {dto.AgenciaId} já possui uma conta.");



        // Validar se o cliente e a agência existem
        // var cliente = await _clienteRepository.ObterAsync(contaCreateDto.ClienteId);
        // if (cliente == null)
        //     throw new KeyNotFoundException($"Cliente com ID {contaCreateDto.ClienteId} não encontrado.");
        
        // var agencia = await _agenciaRepository.ObterAsync(contaCreateDto.AgenciaId);
        // if (agencia == null)
        //     throw new KeyNotFoundException($"Agência com ID {contaCreateDto.AgenciaId} não encontrada.");

        Conta conta = tipo switch
        {
            TipoConta.Corrente => new ContaCorrente(dto.ClienteId, dto.AgenciaId, dto.Numero),
            TipoConta.Poupanca => new ContaPoupanca(dto.ClienteId, dto.AgenciaId, dto.Numero),
            TipoConta.Salario => new ContaSalario(dto.ClienteId, dto.AgenciaId, dto.Numero),
            _ => throw new ArgumentException($"Tipo de conta inválido.")
        };
        await _contaRepository.AdicionarAsync(conta);
        return conta.toResponse();
    }

    public async Task<bool> EncerrarContaAsync(int id)
    {
        var conta = await _contaRepository.ObterAsync(id);
        //To do criar middleware e tratar exceção
        if (conta == null)
        {
            return false;
        }
        conta.Encerrar();
        await _contaRepository.AtualizarAsync(conta);
        return conta;
    }
}