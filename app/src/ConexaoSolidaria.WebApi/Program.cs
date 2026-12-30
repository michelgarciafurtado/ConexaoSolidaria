using ConexaoSolidaria.Aplicacao.Interfaces;
using ConexaoSolidaria.Aplicacao.UseCases;
using ConexaoSolidaria.Dominio.Interfaces;
using ConexaoSolidaria.Infra.Autenticacao;
using ConexaoSolidaria.Infra.Conexao;
using ConexaoSolidaria.Infra.Mensageria;
using ConexaoSolidaria.Infra.Mensageria.Consumers;
using ConexaoSolidaria.Infra.Repositorios;
using ConexaoSolidaria.WebApi.Converters;
using ConexaoSolidaria.WebApi.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A connection string DefaultConnection não foi configurada.");
}

builder.Services.AddDbContext<AppDbConexao>(options =>
{
    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<ICampanhaRepository, CampanhaRepository>();
builder.Services.AddScoped<IDoacaoRepository, DoacaoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<IUsuarioUseCase, UsuarioUseCase>();
builder.Services.AddScoped<ICampanhaUseCase, CampanhaUseCase>();
builder.Services.AddScoped<IDoacaoUseCase, DoacaoUseCase>();

builder.Services.AddScoped<IServicoToken, ServicoToken>();
builder.Services.AddScoped<IServicoHashSenha, ServicoHashSenha>();

builder.Services.AddScoped<IProcessarResultadoPagamentoUseCase, ProcessarResultadoPagamentoUseCase>();

builder.Services.AddHostedService<PagamentoResultadoConsumer>();

builder.Services.AddJwt(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverter());
    });
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ConexaoSolidaria API",
        Version = "v1",
        Description = "API de gerenciamento de campanhas e doações."
    });

    options.AddSecurityDefinition("Bearer",
      new OpenApiSecurityScheme
      {
          Type = SecuritySchemeType.Http,
          Scheme = "bearer",
          BearerFormat = "JWT",
          In = ParameterLocation.Header,
          Description = "Informe o token JWT."
      });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer", document)] = []
        });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

builder.Services.AddRabbitMQ(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbConexao>();

    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())

{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
             "/swagger/v1/swagger.json",
             "ConexaoSolidaria API v1");

        options.RoutePrefix = "swagger";


    });

    
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

