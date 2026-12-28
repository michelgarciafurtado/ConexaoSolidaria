using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Aplicacao.EventosIntegracao;

public static class EventosRoutingKeys
{
    public const string PagamentoSolicitado = "pagamento.solicitado";
    public const string PagamentoAprovado = "pagamento.aprovado";
    public const string PagamentoRecusado = "pagamento.recusado";
}
