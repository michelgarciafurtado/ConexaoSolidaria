using ConexaoSolidaria.Aplicacao.EventosIntegracao;
using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ConexaoSolidaria.Infra.Mensageria.Consumers;

public sealed class PagamentoResultadoConsumer(RabbitMQConexao conexao, 
                                  IProcessarResultadoPagamentoUseCase useCase,
                                  RabbitMQTopologia topologia,
                                  IServiceScopeFactory scopeFactory,
                                  ILogger<PagamentoResultadoConsumer> logger): BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await topologia.ConfigurarAsync(stoppingToken);

        var conn = await conexao.ObterConexaoAsync(stoppingToken);

        await using var channel = await conn.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.BasicQosAsync(
           prefetchSize: 0,
           prefetchCount: 1,
           global: false,
           cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            await ProcessarMensagemAsync(
                channel, ea, stoppingToken);
        };

        var consumerTag = await channel.BasicConsumeAsync(
          queue: RabbitMQTopologia.FilaResultados,
          autoAck: false,
          consumer: consumer,
          cancellationToken: stoppingToken);

        logger.LogInformation(
            "Consumer de resultados iniciado. " +
            "Fila: {Fila}, ConsumerTag: {ConsumerTag}",
            RabbitMQTopologia.FilaResultados,
            consumerTag);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }

    private static PagamentoAprovado DesserializarAprovacao(ReadOnlyMemory<byte> body)
    {
        var evento = JsonSerializer
            .Deserialize<PagamentoAprovado>(
                body.Span, JsonOptions);

        if (evento is null)
            throw new JsonException(
                "Evento de pagamento aprovado inválido.");

        if (evento.EventoId == Guid.Empty ||
            evento.DoacaoId == Guid.Empty ||
            evento.PagamentoId == Guid.Empty)
        {
            throw new JsonException(
                "Identificadores do evento inválidos.");
        }

        if (evento.Valor <= 0)
            throw new JsonException(
                "Valor do pagamento inválido.");

        if (evento.DataProcessamento == default)
            throw new JsonException(
                "Data de processamento inválida.");

        return evento;
    }

    private static PagamentoRecusado DesserializarRecusa(
    ReadOnlyMemory<byte> body)
    {
        var evento = JsonSerializer
            .Deserialize<PagamentoRecusado>(
                body.Span, JsonOptions);

        if (evento is null)
            throw new JsonException("Evento de pagamento recusado inválido.");

        if (evento.EventoId == Guid.Empty ||
            evento.DoacaoId == Guid.Empty)
        {
            throw new JsonException("Identificadores do evento inválidos.");
        }

        if (string.IsNullOrWhiteSpace(evento.Motivo))
            throw new JsonException("Motivo da recusa não informado.");

        if (evento.DataProcessamento == default)
            throw new JsonException("Data de processamento inválida.");

        return evento;
    }

    private async Task ProcessarEventoAsync(
    BasicDeliverEventArgs ea,
    CancellationToken ct)
    {
        switch (ea.RoutingKey)
        {
            case EventosRoutingKeys.PagamentoAprovado:
                {
                    var evento = DesserializarAprovacao(ea.Body);

                    await using var scope =
                        scopeFactory.CreateAsyncScope();

                    var useCase = scope.ServiceProvider
                        .GetRequiredService<
                            IProcessarResultadoPagamentoUseCase>();

                    await useCase.ProcessarAprovacaoAsync(
                        evento, ct);

                    break;
                }

            case EventosRoutingKeys.PagamentoRecusado:
                {
                    var evento = DesserializarRecusa(ea.Body);

                    await using var scope = scopeFactory.CreateAsyncScope();

                    var useCase = scope.ServiceProvider
                        .GetRequiredService<IProcessarResultadoPagamentoUseCase>();

                    await useCase.ProcessarRecusaAsync(evento, ct);

                    break;
                }

            default:
                throw new JsonException(
                    $"Routing key não suportada: {ea.RoutingKey}");
        }
    }

    private async Task ProcessarMensagemAsync(
    IChannel channel,
    BasicDeliverEventArgs ea,
    CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            logger.LogInformation(
                "Resultado de pagamento recebido. " +
                "RoutingKey: {RoutingKey}, " +
                "DeliveryTag: {DeliveryTag}, " +
                "Redelivered: {Redelivered}",
                ea.RoutingKey,
                ea.DeliveryTag,
                ea.Redelivered);

            await ProcessarEventoAsync(ea, ct);
        }
        catch (OperationCanceledException)
            when (ct.IsCancellationRequested)
        {
            logger.LogInformation(
                "Processamento interrompido pelo encerramento do serviço.");

            return;
        }
        catch (JsonException ex)
        {
            logger.LogError(
                ex,
                "Mensagem de resultado inválida. DeliveryTag: {DeliveryTag}",ea.DeliveryTag);

            await channel.BasicNackAsync(
                deliveryTag: ea.DeliveryTag,
                multiple: false,
                requeue: false,
                cancellationToken: ct);

            return;
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Falha ao processar resultado do pagamento. DeliveryTag: {DeliveryTag}",ea.DeliveryTag);

            await Task.Delay(TimeSpan.FromSeconds(5), ct);

            await channel.BasicNackAsync(
                deliveryTag: ea.DeliveryTag,
                multiple: false,
                requeue: true,
                cancellationToken: ct);

            return;
        }

        await channel.BasicAckAsync(
            deliveryTag: ea.DeliveryTag,
            multiple: false,
            cancellationToken: ct);

        logger.LogInformation("Resultado de pagamento processado. RoutingKey: {RoutingKey}, DeliveryTag: {DeliveryTag}",
            ea.RoutingKey,ea.DeliveryTag);
    }
}
