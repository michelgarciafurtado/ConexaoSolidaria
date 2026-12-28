using ConexaoSolidaria.Aplicacao.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConexaoSolidaria.Infra.Mensageria;

public static class RabbitMQExtensions
{
    public static IServiceCollection AddRabbitMQ(
       this IServiceCollection services,
       IConfiguration configuration)
    {
        services.AddOptions<RabbitMQConfiguracao>()
            .Bind(configuration.GetSection(
                RabbitMQConfiguracao.Secao))
            .Validate(
                config => !string.IsNullOrWhiteSpace(
                    config.HostName),
                "HostName do RabbitMQ não configurado.")
            .Validate(
                config => !string.IsNullOrWhiteSpace(
                    config.UserName),
                "Usuário do RabbitMQ não configurado.")
            .Validate(
                config => !string.IsNullOrWhiteSpace(
                    config.Password),
                "Senha do RabbitMQ não configurada.")
            .Validate(
                config => config.Port is > 0 and <= 65535,
                "Porta do RabbitMQ inválida.")
            .ValidateOnStart();

        services.AddSingleton<RabbitMQConexao>();

        services.AddSingleton<RabbitMQTopologia>();

        services.AddSingleton<IPublicadorEventos,RabbitMQPublisher>();

        services.AddHostedService<
            RabbitMQInicializador>();

        return services;
    }
}
