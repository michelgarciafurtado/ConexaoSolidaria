# Etapa 1 - Compilação e publicação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore app/ConexaoSolidaria.slnx

RUN dotnet publish \
    app/src/ConexaoSolidaria.WebApi/ConexaoSolidaria.WebApi.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Etapa 2 - Ambiente de execução
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "ConexaoSolidaria.WebApi.dll"]