using ConexaoSolidaria.Aplicacao.EventosIntegracao;
using ConexaoSolidaria.Aplicacao.Excecoes;
using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Dominio.Excecoes;
using ConexaoSolidaria.Dominio.Interfaces;

namespace ConexaoSolidaria.Aplicacao.UseCases;

public class ProcessarResultadoPagamentoUseCase(IDoacaoRepository doacaoRepository) : IProcessarResultadoPagamentoUseCase
{
    private readonly IDoacaoRepository _doacaoRepository = doacaoRepository;
    public async Task ProcessarAprovacaoAsync(PagamentoAprovado evento, CancellationToken ct = default)
    {
        var doacao = await doacaoRepository.ObterDoacaoPorIdAsync(evento.DoacaoId);

        if (doacao is null)
            throw new NaoEncontradoException(
                "Doação não encontrada.");

        if (doacao.Valor != evento.Valor)
            throw new RegraNegocioException("O valor do pagamento não corresponde ao valor da doação.");

        doacao.AprovarPagamento();

        await doacaoRepository.AtualizarDoacaoAsync(doacao);
    }

    public async Task ProcessarRecusaAsync(PagamentoRecusado evento, CancellationToken ct = default)
    {
        var doacao = await doacaoRepository.ObterDoacaoPorIdAsync(evento.DoacaoId);

        if (doacao is null)
            throw new NaoEncontradoException("Doação não encontrada.");

        doacao.RecusarPagamento();

        await doacaoRepository.AtualizarDoacaoAsync(doacao);
    }
}
