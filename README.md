# KrtBank Accounts API

API REST desenvolvida em .NET 8 para gerenciamento de contas de clientes.

O projeto foi estruturado seguindo princípios de Clean Architecture, SOLID e separação de responsabilidades, com foco em escalabilidade, baixo acoplamento e preparação para ambientes distribuídos.

---

## Funcionalidades

- Criar conta
- Buscar conta por ID
- Atualizar conta
- Deletar conta
- Controle de status da conta
- Tratamento global de exceções
- Cache para otimização de consultas
- Publicação de eventos para integração entre áreas

---

## Arquitetura

O projeto foi estruturado em camadas:

- **Domain**
  - Entidades
  - Regras de negócio
  - Enum de Status

- **Application**
  - UseCases
  - DTOs
  - Interfaces
  - Contratos de eventos

- **Infrastructure**
  - EF Core
  - DbContext
  - Repository
  - Implementação do Event Publisher

- **API**
  - Controllers
  - Middleware global de exceções
  - Configuração de DI

- **Tests**
  - Testes unitários de UseCases
  - Fakes de Repository
  - Fakes de EventPublisher

Essa separação garante baixo acoplamento e alta coesão.

---

## Decisões Técnicas

### Repository Pattern
Separação entre regra de negócio e acesso a dados.

### UseCases
Cada ação (Create, Update, Delete, Get) é isolada, facilitando testes e manutenção.

### Injeção de Dependência
Toda dependência é abstraída por interfaces.

### Middleware Global
Exceções são tratadas de forma centralizada, retornando:
- 404 para recurso não encontrado
- 400 para operações inválidas
- 500 apenas para erros inesperados

---

## Otimização de Custos (AWS)

Para evitar consultas desnecessárias ao banco (reduzindo custo de leitura):

- Implementado `IMemoryCache`
- TTL de 24 horas para consultas
- Invalidação automática de cache em:
  - Update
  - Delete

Em ambiente produtivo, poderia ser substituído por:
- Redis
- ElastiCache (AWS)

---

## Comunicação entre áreas

Foi implementado um `IAccountEventPublisher` desacoplado da infraestrutura.

Eventos disparados:
- AccountCreated
- AccountUpdated
- AccountDeleted

Atualmente implementado como Console Publisher.

Em produção poderia ser substituído por:
- Kafka
- AWS SNS/SQS
- RabbitMQ

Sem alterar regra de negócio (princípio Open/Closed).

---

## Banco de Dados

- SQLite
- EF Core
- Migrations habilitadas

---

## Testes

- Testes unitários para UseCases
- Fake Repository
- Fake EventPublisher
- Cache injetado nos testes

Executar testes:

```bash
dotnet test
