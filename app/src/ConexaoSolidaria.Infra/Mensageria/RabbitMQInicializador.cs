using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Mensageria;

public sealed class RabbitMQInicializador(RabbitMQTopologia topologia,
                                         ILogger<RabbitMQInicializador> logger) 
                                         : IHostedService
{

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Inicializando RabbitMQ");

        await topologia.ConfigurarAsync(cancellationToken);

        logger.LogInformation("Topologia configurada com sucesso");
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
