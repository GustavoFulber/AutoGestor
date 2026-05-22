# AutoGestor

<p align="center">
  <strong>Sistema web completo para gestao de oficinas mecanicas</strong>
</p>

<p align="center">
  <img alt="CI" src="https://img.shields.io/github/actions/workflow/status/GustavoFulber/AutoGestor/ci.yml?branch=main&style=for-the-badge&label=CI">
  <img alt="Angular" src="https://img.shields.io/badge/Angular-21-c3002f?style=for-the-badge&logo=angular&logoColor=white">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10-512bd4?style=for-the-badge&logo=dotnet&logoColor=white">
  <img alt="MySQL" src="https://img.shields.io/badge/MySQL-8-4479a1?style=for-the-badge&logo=mysql&logoColor=white">
  <img alt="Tests" src="https://img.shields.io/badge/tests-435%20passing-0f766e?style=for-the-badge">
</p>

AutoGestor e uma aplicacao full stack para oficinas mecanicas, com area publica para clientes, painel interno autenticado, controle de agenda, clientes, veiculos, ordens de servico, orcamentos, financeiro, manutencoes periodicas, LGPD e cobrancas Pix.

O projeto foi estruturado para portfolio publico: arquitetura em camadas, padrao CQRS, testes automatizados, PWA/SSR no frontend e documentacao funcional separada por area logada e deslogada.

## Destaques

- Area publica com apresentacao da oficina, consulta por CPF/placa e solicitacao de agendamento.
- Area interna com dashboard, agenda, clientes, veiculos, servicos, orcamentos, financeiro e configuracoes.
- Orcamentos com itens de servico/pecas, aprovacao, conversao em OS, exportacao PDF/PNG e envio por WhatsApp.
- Manutencoes periodicas por data e quilometragem.
- Fluxos LGPD com aceite de termos, preferencias de privacidade e solicitacoes do titular.
- Identidade visual configuravel com nome, logo, cores, contatos e horario de atendimento.
- Testes unitarios no backend e frontend, alem de cenarios e2e no frontend.

## Stack

| Camada | Tecnologias |
| --- | --- |
| Frontend | Angular 21, TypeScript, SCSS, RxJS, PWA, SSR |
| Backend | ASP.NET Core 10, C#, MediatR, CQRS, Clean Architecture |
| Banco | MySQL, Entity Framework Core, migrations |
| Testes | xUnit, Moq, Vitest, Playwright |
| Qualidade | TypeScript strict, nullable C#, budgets Angular, npm audit |

## Arquitetura

```text
BackendAPI/
  AutoGestor.sln   Solution do backend
  Dockerfile.Prod  Build de producao da API
  src/
    Dominio/        Entidades, DTOs e contratos
    Aplicacao/      Commands, Queries, Handlers, Settings e Helpers
    Infra/          DbContext, repositorios e servicos externos
    Apresentacao/   Controllers, migrations, Program.cs e configuracoes da API
  BackendAPI.Tests/ Testes unitarios e de controllers

FrontendPWA/
  src/app/
    core/           Models, services, guards, interceptors e help
    pages/          Telas por dominio
    shared/         Componentes reutilizaveis
    components/     Componentes de fluxo especifico
  e2e/              Testes Playwright
```

O backend segue Clean Architecture com separacao entre dominio, aplicacao, infraestrutura e apresentacao. Leituras passam por Queries, escritas passam por Commands e os controllers ficam finos, delegando para o MediatR.

## Como Rodar

### Requisitos

- .NET SDK 10
- Node.js compativel com Angular 21
- npm 11+
- MySQL 8+

### Backend

```bash
cd BackendAPI/src/Apresentacao
dotnet restore
dotnet run
```

A API usa a connection string `DefaultConnection`. Configure em `BackendAPI/src/Apresentacao/appsettings.Development.json`, variaveis de ambiente ou arquivo local ignorado pelo Git.

### Frontend

```bash
cd FrontendPWA
npm install
npm start
```

Por padrao, o frontend em desenvolvimento conversa com a API em `http://localhost:5019/api`. Em producao, o build usa `/api` para permitir deploy com reverse proxy no mesmo dominio.

## Configuracao

Para uma instalacao real, configure pelo ambiente:

```bash
ConnectionStrings__DefaultConnection="Server=localhost;Database=autogestor;User=root;Password=senha;"
Jwt__SecretKey="troque-por-uma-chave-grande-e-segura"
Jwt__Issuer="AutoGestorAPI"
Jwt__Audience="AutoGestorApp"
PixSettings__ChavePix="sua-chave-pix"
PixSettings__NomeRecebedor="Nome da oficina"
PixSettings__CidadeRecebedor="Cidade"
```

Nunca publique credenciais reais, connection strings de producao, chaves Pix privadas ou dados de clientes.

## Testes e Qualidade

Rodar tudo:

```bash
dotnet test BackendAPI/AutoGestor.sln
cd FrontendPWA
npm test
npm run build
npm audit
```

Estado atual validado:

- Backend: `284` testes passando.
- Frontend: `151` testes passando.
- Build Angular: passando.
- Audit npm: `0` vulnerabilidades.

Os pipelines do GitHub Actions rodam automaticamente em pushes e pull requests para a `main`:

- `ci.yml`: restaura, compila e testa o backend; instala, testa, audita e builda o frontend.
- `docker.yml`: valida o build da imagem Docker de producao da API.

## Scripts Uteis

| Comando | Descricao |
| --- | --- |
| `dotnet test BackendAPI/AutoGestor.sln` | Executa os testes do backend |
| `cd FrontendPWA && npm test` | Executa testes unitarios do frontend em modo CI |
| `cd FrontendPWA && npm run test:watch` | Executa testes do frontend em modo observacao |
| `cd FrontendPWA && npm run build` | Gera build SSR/PWA de producao |
| `cd FrontendPWA && npm run test:e2e` | Executa testes e2e com Playwright |

## Documentacao

- [Requisitos do sistema](docs/requisitos_autogestor_oficinas.md)
- [Implementacao tecnica](docs/IMPLEMENTACAO_SISTEMA.md)
- [Area deslogada](docs/funcionalidades/area-deslogada.md)
- [Area logada](docs/funcionalidades/area-logada.md)
- [Ajuda ao usuario](docs/ajuda/README.md)
- [LGPD](docs/lgpd/README.md)

## Padroes do Projeto

- Codigo novo em portugues, exceto termos tecnicos naturais como `Id`, `Token`, `Email` e `Status`.
- Controllers devem apenas receber a requisicao e chamar MediatR.
- Dominio nao depende de Infra, EF ou detalhes de banco.
- Toda mudanca funcional deve atualizar documentacao em `docs/funcionalidades` e conteudo de ajuda em `FrontendPWA/src/app/core/help`.
- Telas devem funcionar em mobile a partir de 360px, sem rolagem horizontal.

## Seguranca

Este repositorio nao deve conter dados reais. Antes de publicar:

- Revise `appsettings*.json`.
- Confira se nao ha `.env`, dumps de banco, relatorios privados ou prints sensiveis.
- Rode `npm audit`.
- Rode os testes.
- Use uma chave JWT forte fora do codigo-fonte.

## Licenca

Projeto criado para estudo, portfolio e evolucao tecnica. Defina uma licenca antes de aceitar contribuicoes externas.
