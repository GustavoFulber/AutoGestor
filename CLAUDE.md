# AutoGestor — AutoGestor Oficinas LTDA

## Projeto
Sistema web de gerenciamento para oficina mecânica. Veja docs completos em:
- `docs/requisitos_gf_manutencao_automotiva.md` — requisitos e regras de negócio
- `docs/IMPLEMENTACAO_SISTEMA.md` — documentação técnica da implementação

## Stack
- **Frontend:** Angular 17+ (TypeScript, SCSS, RxJS, Standalone Components, SSR)
- **Backend:** C# com Clean Architecture, CQRS, MediatR, Entity Framework
- **Identidade visual:** Preto, Verde petróleo (#0f766e) e Branco — mobile-first obrigatório
- **Repositório:** https://github.com/seu-usuario/AutoGestor

## Arquitetura — Clean Architecture + CQRS (obrigatório)

### Backend
```
Dominio/Entities/       → Entidades e regras de negócio (sem dependências externas)
Dominio/Interfaces/     → Contratos de repositórios e serviços
Aplicacao/Commands/     → Operações de escrita (POST, PUT, DELETE)
Aplicacao/Queries/      → Operações de leitura (GET)
Aplicacao/Handlers/     → Processadores de Commands e Queries
Infra/Repositories/     → Implementações concretas dos repositórios
Infra/Data/             → DbContext e migrations
API/Controllers/        → Controllers finos, apenas MediatR.Send()
```

### Frontend
```
src/app/core/models/        → Interfaces e modelos
src/app/core/services/      → Serviços de API e negócio
src/app/core/guards/        → AuthGuard, PublicGuard
src/app/features/           → Features por domínio (clientes, veiculos, servicos...)
src/app/shared/             → Componentes reutilizáveis
```

## Padrão de Nomenclatura — Português obrigatório

Todo código novo deve seguir o padrão em **português**, sem exceções:

| Camada | Exemplo correto | Exemplo errado |
|--------|----------------|----------------|
| Entidade | `Cliente`, `Veiculo`, `Servico` | `Customer`, `Vehicle`, `Service` |
| Propriedade | `Nome`, `DataEntrada`, `ValorTotal` | `Name`, `EntryDate`, `TotalValue` |
| Tabela (EF) | `Clientes`, `Veiculos`, `Servicos` | `Customers`, `Vehicles`, `Services` |
| DbSet | `DbSet<Cliente> Clientes` | `DbSet<Client> Clients` |
| Repositório | `IClienteRepository`, `ClienteRepository` | `ICustomerRepository` |
| Command/Query | `CreateClienteCommand`, `GetAllServicosQuery` | `CreateCustomerCommand` |
| Controller | `ClientesController`, `ServicosController` | `CustomersController` |
| Variável local | `var clientes = ...` | `var customers = ...` |

**Exceções permitidas** (somente): palavras técnicas sem tradução natural (`Id`, `Status`, `Hash`, `Token`, `Email`, `WhatsApp`).

## Regras Inegociáveis

1. Todo código novo deve ter testes (unitários para handlers/entidades, integração para controllers)
2. Controllers são finos — apenas recebem request e chamam `_mediator.Send()`
3. Domínio não tem dependências externas (sem imports de Infra ou EF)
4. CQRS: Commands para escrita, Queries para leitura, sempre separados
5. Migrations obrigatórias — nunca alterar banco diretamente
6. Mobile-first obrigatório — toda tela deve funcionar em 360px sem rolagem horizontal
7. Sem comentários no código — nomes descritivos fazem esse trabalho
8. **Nomenclatura em português** — ver tabela acima; nunca criar entidades/tabelas em inglês

## Padrões de Commit
```
feat: nova funcionalidade
fix: correção de bug
test: adicionar ou corrigir testes
refactor: refatoração sem mudança de comportamento
docs: atualização de documentação
```

## Documentação de Funcionalidades (obrigatório manter atualizada)

Os arquivos abaixo documentam todas as funcionalidades do sistema. Devem ser atualizados **na mesma tarefa** quando houver qualquer mudança funcional:

- `docs/funcionalidades/area-deslogada.md` — funcionalidades acessíveis sem login
- `docs/funcionalidades/area-logada.md` — funcionalidades acessíveis após login

Atualizar quando houver mudança em: rotas, telas, formulários, regras de negócio, permissões, endpoints, fluxos de status, integrações, campos obrigatórios, validações ou mensagens ao usuário.

Classificação: sem autenticação → `area-deslogada.md` | com autenticação → `area-logada.md` | ambas → atualizar os dois.

Junto com cada arquivo `.md`, atualizar também o arquivo de conteúdo da tela de ajuda correspondente:

- `FrontendPWA/src/app/core/help/area-deslogada-help.ts` — conteúdo da ajuda pública (`/ajuda`)
- `FrontendPWA/src/app/core/help/area-logada-help.ts` — conteúdo da ajuda interna (`/ajuda-interna`)

A ajuda usa linguagem para o usuário final — sem termos técnicos, sem nomes de tabelas ou endpoints. Ver estrutura completa em `docs/ajuda/README.md`.

## Checklist antes de considerar qualquer demanda concluída
- [ ] Testes criados e passando
- [ ] Controller usa apenas MediatR
- [ ] Domínio sem dependências externas
- [ ] Tela responsiva validada no mobile (360px)
- [ ] Migration criada se houve mudança no banco
- [ ] Documentação de funcionalidades atualizada (`docs/funcionalidades/`)
- [ ] Conteúdo da tela de ajuda atualizado (`FrontendPWA/src/app/core/help/`)
