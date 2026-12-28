using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.EventosIntegracao;

public sealed record PagamentosSolicitado
(
    Guid EventoId,
    Guid DoacaoId,
    Guid DoadorId,
    Guid CampanhaId,
    decimal Valor,
    DateTimeOffset DataSolicitacao
);
