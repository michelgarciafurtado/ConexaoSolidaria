using ConexaoSolidaria.Aplicacao.EventosIntegracao;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.Interfaces;

public interface IProcessarResultadoPagamentoUseCase
{
    Task ProcessarAprovacaoAsync(PagamentoAprovado evento, CancellationToken ct = default);

    Task ProcessarRecusaAsync(PagamentoRecusado evento, CancellationToken ct = default);
}
