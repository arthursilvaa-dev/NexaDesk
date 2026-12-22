# NexaDesk — Plataforma Inteligente de Gestão de Serviços

**Uma plataforma de gerenciamento de serviços desenvolvida para organizar operações internas de TI, otimizar fluxos de atendimento e melhorar a gestão de incidentes.**

O NexaDesk é um projeto de engenharia de software voltado ao gerenciamento de solicitações internas e incidentes de TI. Seu objetivo é centralizar as operações de suporte, proporcionar visibilidade sobre o ciclo de vida dos chamados e estabelecer uma base para serviços confiáveis, sustentáveis e escaláveis.

O projeto está sendo desenvolvido com **C#, .NET 10, princípios de Clean Architecture e uma arquitetura orientada a microsserviços**, priorizando limites claros de domínio, separação de responsabilidades e facilidade de manutenção.

> **Status do projeto:** Em desenvolvimento ativo. O Ticket Service está atualmente na etapa de implementação da persistência e da API.

---

## Visão Geral

Em muitas organizações, o suporte interno de TI depende de ferramentas desconectadas, planilhas e canais informais de comunicação. Isso dificulta o acompanhamento das solicitações, o gerenciamento de prioridades, a preservação do histórico e o monitoramento do desempenho operacional.

O NexaDesk busca solucionar esses desafios por meio de uma plataforma centralizada de gerenciamento de serviços.

### Objetivos principais

- Centralizar as solicitações internas de serviços de TI.
- Gerenciar o ciclo de vida dos chamados e suas regras de negócio.
- Organizar prioridades e atribuições técnicas.
- Preservar o histórico dos chamados e garantir rastreabilidade.
- Permitir comunicação assíncrona entre serviços independentes quando necessário.
- Proporcionar visibilidade operacional por meio de painéis e indicadores.

## Arquitetura

O NexaDesk adota uma abordagem orientada a microsserviços, com serviços organizados de acordo com responsabilidades distintas do negócio.

A arquitetura está sendo projetada com foco na autonomia dos serviços, na definição clara de seus limites e na comunicação controlada entre componentes.

### Serviços planejados

| Serviço | Responsabilidade | Status |
|---|---|---|
| Ticket Service | Ciclo de vida dos chamados, regras de negócio, prioridades e atribuições | Em desenvolvimento |
| Identity Service | Autenticação, usuários, perfis e permissões | Planejado |
| Notification Service | Notificações e comunicação orientada a eventos | Planejado |

### Princípios arquiteturais

- **Regras de negócio centralizadas no domínio:** a lógica principal do negócio deve pertencer à camada Domain, e não ficar distribuída entre controllers e interfaces.
- **Separação de responsabilidades:** cada camada possui uma função bem definida.
- **Limites entre serviços:** cada serviço deve ser responsável por suas capacidades de negócio e seus próprios dados.
- **Baixo acoplamento:** componentes independentes devem se comunicar por contratos bem definidos.
- **Comunicação assíncrona:** mensageria deve ser introduzida quando oferecer valor arquitetural real.
- **Resiliência e observabilidade:** a evolução do projeto considerará tratamento de falhas, monitoramento e visibilidade operacional.

O RabbitMQ está planejado para comunicação assíncrona entre serviços. A adoção de um API Gateway ainda está em avaliação arquitetural.

## Tecnologias

### Atualmente implementadas

- C#
- .NET 10
- ASP.NET Core
- Entity Framework Core
- SQL Server
- Docker Compose
- xUnit
- Git e GitHub

### Planejadas

- React e TypeScript
- RabbitMQ
- Autenticação JWT
- API Gateway (em avaliação)
- Testes automatizados de integração
- OpenTelemetry e logs estruturados
- Pipelines de CI/CD

## Progresso do Desenvolvimento

O desenvolvimento está sendo realizado de forma incremental, validando cada decisão arquitetural e técnica antes de expandir o sistema.

### Implementado

- Estrutura da solução .NET e organização dos projetos.
- Arquitetura em camadas para o Ticket Service.
- Entidade de domínio com ciclo de vida e regras de negócio dos chamados.
- Gerenciamento de prioridades e status.
- 16 testes unitários utilizando xUnit.
- SQL Server executando por meio do Docker Compose.
- Configuração do Entity Framework Core.
- Migration inicial do banco de dados.
- Repository Pattern com `ITicketRepository` e `TicketRepository`.
- Injeção de dependência para os serviços de infraestrutura.

### Em desenvolvimento

- Camada Application e casos de uso.
- Fluxos de criação e consulta de chamados.
- Endpoints da API REST.
- Validação completa da persistência e comunicação com a API.

### Planejado

- Identity Service e autenticação JWT.
- Notification Service.
- Integração com RabbitMQ.
- Frontend com React.
- Testes de integração.
- Monitoramento e observabilidade operacional.
- Automação de CI/CD.

## Estrutura do Projeto

```text
NexaDesk/
├── backend/
│   ├── NexaDesk.slnx
│   ├── src/
│   │   └── Ticket/
│   │       ├── Ticket.API/
│   │       ├── Ticket.Application/
│   │       ├── Ticket.Domain/
│   │       └── Ticket.Infrastructure/
│   └── tests/
│       └── Ticket.Tests/
├── frontend/
├── infrastructure/
│   └── docker/
├── docs/
│   ├── architecture/
│   └── api/
├── global.json
├── .gitignore
└── README.md
```

### Camadas do Backend

| Camada | Responsabilidade |
|---|---|
| API | Comunicação HTTP e ponto de entrada da aplicação |
| Application | Casos de uso, DTOs e contratos da aplicação |
| Domain | Entidades, regras de negócio e comportamentos do domínio |
| Infrastructure | Acesso ao banco de dados, EF Core e implementações dos repositórios |

## Como Executar

### Pré-requisitos

- .NET 10 SDK
- Docker Desktop com Docker Compose
- Git

### 1. Clonar o repositório

```bash
git clone https://github.com/arthursilvaa-dev/NexaDesk.git
cd NexaDesk
```

### 2. Configurar as variáveis de ambiente

Crie um arquivo `.env` na raiz do repositório:

```env
MSSQL_SA_PASSWORD=SUA_SENHA_FORTE
```

Utilize uma senha forte que atenda aos requisitos do SQL Server. Nunca envie esse arquivo ao Git ou compartilhe credenciais reais.

### 3. Inicializar o SQL Server

Na raiz do repositório, execute:

```bash
docker compose --env-file .env -f infrastructure/docker/compose.yaml up -d
```

O SQL Server ficará disponível localmente na porta `1434`.

### 4. Configurar a conexão com o banco de dados

Configure a connection string utilizando o .NET User Secrets no projeto da API:

```bash
dotnet user-secrets set "ConnectionStrings:TicketDb" "Server=localhost,1434;Database=NexaDeskDb;User Id=sa;Password=SUA_SENHA_FORTE;Encrypt=True;TrustServerCertificate=True" --project backend/src/Ticket/Ticket.API/Ticket.API.csproj
```

Substitua o valor indicado pela mesma senha local configurada no arquivo `.env`.

### 5. Compilar e executar os testes

Para compilar a solução:

```bash
dotnet build backend/NexaDesk.slnx
```

Para executar os testes automatizados:

```bash
dotnet test backend/NexaDesk.slnx
```

### 6. Aplicar as migrations

Com o SQL Server em execução e o User Secrets configurado:

```bash
dotnet ef database update --project backend/src/Ticket/Ticket.Infrastructure/Ticket.Infrastructure.csproj --startup-project backend/src/Ticket/Ticket.API/Ticket.API.csproj
```

Para interromper a infraestrutura local:

```bash
docker compose --env-file .env -f infrastructure/docker/compose.yaml down
```

Esse comando preserva o volume do banco de dados.

> O projeto está em desenvolvimento ativo. Os comandos acima preparam o banco de dados e permitem validar a solução; o fluxo completo da API REST ainda está sendo implementado.

## Testes

O projeto utiliza **xUnit** para testes automatizados.

Atualmente, a suíte de testes valida os comportamentos do domínio, incluindo:

- Criação de chamados e validação de campos obrigatórios.
- Transições válidas e inválidas de status.
- Alterações de prioridade.
- Operações inválidas e aplicação das regras de negócio.

A suíte atual da camada Domain possui **16 testes unitários aprovados**. Os testes de integração serão introduzidos conforme a evolução da aplicação.

## Roadmap

- [x] Estrutura da solução e fundações dos projetos.
- [x] Domínio e regras de negócio dos chamados.
- [x] Testes unitários do domínio.
- [x] SQL Server em container Docker.
- [x] Configuração do Entity Framework Core.
- [x] Migration inicial do banco de dados.
- [x] Repository Pattern.
- [ ] Concluir e validar os fluxos da camada Application.
- [ ] Disponibilizar os endpoints da API REST.
- [ ] Adicionar testes de integração.
- [ ] Implementar o Identity Service.
- [ ] Introduzir comunicação assíncrona com RabbitMQ.
- [ ] Implementar o Notification Service.
- [ ] Desenvolver o frontend com React.
- [ ] Adicionar observabilidade e CI/CD.

---

## Abordagem de Engenharia

O NexaDesk não se resume à implementação de endpoints ou à utilização de tecnologias modernas.

O projeto também busca explorar decisões práticas de engenharia de software: definição de limites entre serviços, proteção das regras de negócio, gerenciamento da persistência, redução de acoplamento e compreensão dos desafios envolvidos em sistemas distribuídos.

A complexidade arquitetural deve ser introduzida quando resolve um problema real, e não simplesmente porque determinada tecnologia está disponível.

---

**NexaDesk — Construindo software confiável, um serviço por vez.**
