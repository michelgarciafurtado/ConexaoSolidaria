# Conexão Solidária

Projeto desenvolvido para o Tech Challenge — Fase 5 da Pós-Graduação FIAP.

## Objetivo

Plataforma de gerenciamento de campanhas solidárias e doações, com processamento assíncrono de pagamentos por meio de mensageria.

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- RabbitMQ
- JWT e RBAC
- Docker

## Arquitetura

A solução é composta pelos seguintes serviços:

- **ConexaoSolidaria:** API responsável pelo gerenciamento de usuários, campanhas e doações.
- **PagamentoFake:** microsserviço responsável pelo processamento assíncrono dos pagamentos.
- **RabbitMQ:** broker responsável pela comunicação entre os serviços.

## Pré-requisitos

- Git
- Docker Desktop
- Docker Compose
- PowerShell

## 1. Clonar o repositório

```powershell
git clone https://github.com/michelgarciafurtado/ConexaoSolidaria.git
cd ConexaoSolidaria
```

## 2. Configurar as variáveis de ambiente

Crie um arquivo .env com base no arquivo .env.example usando o seguinte comando:

```powershell
Copy-Item .env.example .env
```

Edite o arquivo `.env` e preencha:

- `Jwt__Key`: chave JWT gerada anteriormente.
- `RabbitMQ__UserName`: usuário configurado no RabbitMQ.
- `RabbitMQ__Password`: senha configurada no RabbitMQ.

O arquivo `.env` não deve ser enviado ao controle de versão.

Gere uma chave JWT utilizando o PowerShell:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
[Convert]::ToBase64String($bytes)
```

## 3. Construir a imagem Docker

Na raiz do repositório, execute:

```powershell
docker build -t conexaosolidaria:1.0 .
```

## 4. Executar a aplicação

Antes de iniciar a API, disponibilize uma instância do RabbitMQ, configure a rede compartilhada e prepare o banco SQLite com as migrations necessárias.

A execução integrada dos serviços por Docker Compose será documentada após a conclusão da configuração de infraestrutura.

## 5. Acessar a documentação da API

Após iniciar o container em ambiente Development:

http://localhost:8080/swagger

## Segurança

As credenciais são fornecidas durante a execução dos containers por meio de variáveis de ambiente.

Nenhuma senha ou chave JWT deve ser incorporada ao código-fonte ou à imagem Docker.

## Projeto acadêmico

FIAP — Pós-Graduação — Tech Challenge Fase 5.