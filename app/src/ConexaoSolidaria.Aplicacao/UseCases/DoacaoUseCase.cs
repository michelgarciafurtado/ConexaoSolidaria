using ConexaoSolidaria.Aplicacao.Dto;
using ConexaoSolidaria.Aplicacao.EventosIntegracao;
using ConexaoSolidaria.Aplicacao.Excecoes;
using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.UseCases;

public class DoacaoUseCase(IDoacaoRepository doacaoRepository, IPublicadorEventos publicador) : IDoacaoUseCase
{
    private readonly IDoacaoRepository _doacaoRepository = doacaoRepository;
    private readonly IPublicadorEventos _publicador = publicador;
    public async Task<bool> CriarDoacaoAsync(CadastrarDoacaoDto doacao)
    {
        var doacaoEntity = new Dominio.Entidades.Doacao
        (
            doacao.CampanhaId,
            doacao.DoadorId,
            doacao.ValorDoacao,
            doacao.DataDoacao
        );
        var doacaoSalva = await _doacaoRepository.AdicionarDoacaoAsync(doacaoEntity);
        if (doacaoSalva is null)
            return false;
        
            var pagamentoSolicitado = new PagamentosSolicitado
                (
                    Guid.NewGuid(),
                    doacaoSalva.Id,
                    doacaoSalva.DoadorId,
                    doacaoSalva.CampanhaId,
                    doacaoSalva.Valor,
                    DateTimeOffset.UtcNow
                );
            await _publicador.PublicarAsync(
                pagamentoSolicitado,
                EventosRoutingKeys.PagamentoSolicitado);
        
        return true;
    }

    public async Task<IEnumerable<DoacaoDto>> ObterDoacoesPorCampanhaAsync(Guid id)
    {
        var doacoes = await _doacaoRepository.ObterDoacoesPorCampanhaAsync(id);
        if (doacoes == null || !doacoes.Any())
            throw new NaoEncontradoException("Nenhuma doação encontrada para a campanha especificada.");
        return doacoes.Select(d => new DoacaoDto
        {
            CampanhaId = d.CampanhaId,
            DoadorId = d.DoadorId,
            Valor = d.Valor,
            DataDoacao = d.DataDoacao,
            StatusDoacao = d.StatusDoacao
        });
    }

    public async Task<IEnumerable<DoacaoDto>> ObterDoacoesPorUsuarioAsync(Guid id)
    {
        var doacoes = await _doacaoRepository.ObterDoacoesPorUsuarioAsync(id);
        if (doacoes == null || !doacoes.Any())
            throw new NaoEncontradoException("Nenhuma doação encontrada para o usuário especificado.");
        return doacoes.Select(d => new DoacaoDto
        {
            CampanhaId = d.CampanhaId,
            DoadorId = d.DoadorId,
            Valor = d.Valor,
            DataDoacao = d.DataDoacao,
            StatusDoacao = d.StatusDoacao
        });
    }
}
