# Athlete Marketplace

Sistema de marketplace para atletas de triathlon, corrida e ciclismo comprarem, venderem e anunciarem equipamentos usados.

Este projeto foi criado para estudo pratico de backend, frontend, microsservicos, mensageria, Docker e boas praticas de arquitetura.

## Objetivo

Construir uma plataforma completa em etapas pequenas, para facilitar o aprendizado e permitir commits/PRs organizados no GitHub.

## Stack inicial

- C# com ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT
- RabbitMQ
- Docker Compose
- React no frontend

## Estrutura

```text
src/
  Gateway/
  Services/
    AuthService/
    ProductService/
    OrderService/
    NotificationService/
  Shared/
  FrontEnd/
    ReactApp/
docker-compose.yml
Dockerfile
AthleteMarketplace.sln
```

## Servicos

### AuthService

Responsavel por cadastro, login, JWT e permissoes.

Endpoints iniciais:

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me`

### ProductService

Responsavel por produtos, categorias, anuncios, fotos, filtros e paginacao.

### OrderService

Responsavel por compras, pedidos, status e pagamentos ficticios.

### NotificationService

Responsavel por consumir eventos do RabbitMQ e simular envio de e-mails/notificacoes.

## Plano de evolucao para GitHub

### Parte 1 - Fundacao do repositorio

- Criar solucao .NET
- Criar estrutura de pastas
- Criar servicos iniciais
- Adicionar Docker Compose
- Documentar arquitetura inicial

### Parte 2 - AuthService

- Criar entidade de usuario/atleta
- Configurar banco com EF Core
- Implementar cadastro
- Implementar login
- Gerar JWT
- Adicionar roles

### Parte 3 - ProductService

- Criar entidades de produto, categoria e imagem
- Criar DTOs
- Criar repositories e services
- Implementar filtros com LINQ
- Implementar paginacao

### Parte 4 - Mensageria com RabbitMQ

- Criar eventos de dominio
- Publicar evento de usuario registrado
- Publicar evento de produto cadastrado
- Consumir eventos no NotificationService

### Parte 5 - OrderService

- Criar pedido
- Simular pagamento
- Atualizar status
- Publicar evento de compra realizada

### Parte 6 - Frontend React

- Criar app React
- Criar telas de login, cadastro e anuncios
- Consumir APIs com Axios
- Criar rotas privadas
- Armazenar JWT no contexto da aplicacao

### Parte 7 - Diferenciais

- Middleware global de excecoes
- Serilog
- Health Checks
- API Gateway
- Testes automatizados
- README final profissional

## Como executar a infraestrutura

```powershell
docker compose up -d postgres rabbitmq
```

RabbitMQ Management:

```text
http://localhost:15672
usuario: guest
senha: guest
```

## Como executar uma API localmente

```powershell
dotnet run --project src\Services\AuthService\AuthService.csproj --urls http://localhost:5001
```

Swagger do AuthService:

```text
http://localhost:5001/swagger
```

## Como aplicar migrations

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project src\Services\AuthService\AuthService.csproj --startup-project src\Services\AuthService\AuthService.csproj
```

## Como compilar a solucao

```powershell
dotnet build
```
