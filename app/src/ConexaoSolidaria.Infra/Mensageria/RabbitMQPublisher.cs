using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ConexaoSolidaria.Infra.Mensageria;

public sealed class RabbitMQPublisher(RabbitMQConexao conexao,
                                     ILogger<RabbitMQPublisher> logger) : IPublicadorEventos
{
    private static JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public async Task PublicarAsync<T>(T evento, string routingKey, CancellationToken ct = default) where T : class
    {
       var connection = await conexao.ObterConexaoAsync(ct);

        var channelOptions = new CreateChannelOptions(publisherConfirmationsEnabled: true,
                                 publisherConfirmationTrackingEnabled: true);

        await using var channel = await connection.CreateChannelAsync(channelOptions, ct);

        var body = JsonSerializer.SerializeToUtf8Bytes(evento, JsonOptions);

        var json = Encoding.UTF8.GetString(body);

        var tamanhoPayload = body.Length;

        var properties = new BasicProperties
        {
            ContentType = "application/json",
            Persistent = true,
            MessageId = Guid.NewGuid().ToString(),
            Type = typeof(T).Name
        };

        await channel.BasicPublishAsync(
            exchange:RabbitMQTopologia.Exchange,
            routingKey: routingKey,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: ct
            );

        logger.LogInformation(
           "Evento {Evento} publicado. " +
           "Exchange: {Exchange}, " +
           "RoutingKey: {RoutingKey}, " +
           "MessageId: {MessageId}",
           typeof(T).Name,
           RabbitMQTopologia.Exchange,
           routingKey,
           properties.MessageId);
    }
}
