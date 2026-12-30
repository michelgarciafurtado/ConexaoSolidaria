using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ConexaoSolidaria.Infra.Autenticacao;

public static class JwtExtensions
{
    public static IServiceCollection AddJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ConfiguracaoJwt>()
            .Bind(configuration.GetSection(ConfiguracaoJwt.Secao))
            .Validate(config => ChaveValida(config.Key), "A chave JWT deve estar em Base64 e possuir n minimo 32 bytes")
            .Validate(config => !string.IsNullOrWhiteSpace(config.Issuer), "JWT Issuer não configurado.")
            .Validate(config => !string.IsNullOrWhiteSpace(config.Audience), "JWT Audience não configurado.")
            .Validate(config => config.ExpiracaoEmMinutos > 0, "O tempo de expiração do JWT deve ser positivo.")
            .ValidateOnStart();

        services.AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<ConfiguracaoJwt>>(
                (options, jwtOptions) =>
                {
                    var config = jwtOptions.Value;

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer = config.Issuer,
                            ValidAudience = config.Audience,

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Convert.FromBase64String(
                                        config.Key)),

                            ValidAlgorithms =
                                [SecurityAlgorithms.HmacSha256],

                            RoleClaimType = ClaimTypes.Role,
                            NameClaimType = ClaimTypes.Name,

                            ClockSkew = TimeSpan.Zero
                        };
                });


        return services;
    }

    private static bool ChaveValida(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        try
        {
            return Convert.FromBase64String(key).Length >= 32;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
