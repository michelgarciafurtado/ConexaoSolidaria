using ConexaoSolidaria.Aplicacao.EventosIntegracao;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Mensageria;

public sealed class RabbitMQTopologia(RabbitMQConexao conexao)
{
    public const string Exchange = "pagamentos.exchange";
    public const string FilaSolicitacoes = "pagamentos.solicitados";
    public const string FilaResultados = "pagamentos.resultados";
    public const string PagamentoSolicitado = EventosRoutingKeys.PagamentoSolicitado;
    public const string PagamentoAprovado = EventosRoutingKeys.PagamentoAprovado;
    public const string PagamentoRecusado = EventosRoutingKeys.PagamentoRecusado;

    public async Task ConfigurarAsync(CancellationToken ct = default)
    {
        var connection = await conexao.ObterConexaoAsync(ct);

        await using var channel = await connection.CreateChannelAsync(cancellationToken: ct);

        await channel.ExchangeDeclareAsync(
            exchange: Exchange,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: ct
            );
        await channel.QueueDeclareAsync(
            queue: FilaSolicitacoes,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-queue-type"] = "classic"
            },
            cancellationToken: ct);

        // Criação da fila de resultados
        await channel.QueueDeclareAsync(
            queue: FilaResultados,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-queue-type"] = "classic"
            },
            cancellationToken: ct);

        // Binding de solicitação
        await channel.QueueBindAsync(
            queue: FilaSolicitacoes,
            exchange: Exchange,
            routingKey: PagamentoSolicitado,
            cancellationToken: ct);

        // Binding de aprovação
        await channel.QueueBindAsync(
            queue: FilaResultados,
            exchange: Exchange,
            routingKey: PagamentoAprovado,
            cancellationToken: ct);

        // Binding de recusa
        await channel.QueueBindAsync(
            queue: FilaResultados,
            exchange: Exchange,
            routingKey: PagamentoRecusado,
            cancellationToken: ct);
    }
}
