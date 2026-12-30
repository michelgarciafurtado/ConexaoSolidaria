using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Mensageria;

public sealed class RabbitMQConexao : IAsyncDisposable
{
    private readonly ConnectionFactory _factory;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private IConnection? _conn;

    public RabbitMQConexao(IOptions<RabbitMQConfiguracao> options)
    {
        var configuracao = options.Value;

        _factory = new ConnectionFactory
        {
            HostName = configuracao.HostName,
            Port = configuracao.Port,
            UserName = configuracao.UserName,
            Password = configuracao.Password,
            VirtualHost = configuracao.VirtualHost,

            ClientProvidedName = "ConexaoSolidaria",

            AutomaticRecoveryEnabled = true,
            TopologyRecoveryEnabled = true,

            NetworkRecoveryInterval = TimeSpan.FromSeconds(5)
        };
    }

    public async Task<IConnection> ObterConexaoAsync(CancellationToken ct = default)
    {
        await _semaphore.WaitAsync(ct);

        try
        {
            if (_conn is { IsOpen: true })
                return _conn;

            if (_conn is not null)
                await _conn.DisposeAsync();

            _conn = await _factory.CreateConnectionAsync(cancellationToken: ct);

            return _conn;
        }
        finally
        {
            _semaphore.Release();
        }
    }


    public async ValueTask DisposeAsync()
    {
        if (_conn is not null)
            await _conn.DisposeAsync();

        _semaphore.Dispose();
    }
}
