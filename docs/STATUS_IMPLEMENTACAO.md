# Status de Implementação — AutoGestor Oficinas

> Gerado em: 10/05/2026 | Revisado por: Claude Code

---

## Resumo Executivo

| Módulo | Backend | Frontend | Testes | Status Geral |
|--------|---------|----------|--------|--------------|
| Auth/Login | ✅ Funcional | ⚠️ Mock (não chama API real) | ❌ | ⚠️ Parcial |
| Dashboard | ⚠️ Sem endpoint dedicado | ⚠️ Dados mockados | ❌ | ⚠️ Parcial |
| Clientes | ✅ CQRS completo | ⚠️ Sem serviço API real | ❌ | ⚠️ Parcial |
| Veículos | ✅ CQRS completo | ⚠️ Sem serviço API real | ❌ | ⚠️ Parcial |
| Serviços/OS | ❌ Sem CQRS (repository direto) | ⚠️ Só form, sem list | ❌ | ❌ Incompleto |
| Histórico | ❌ Não implementado | ❌ Não implementado | ❌ | ❌ Faltando |
| Financeiro | ⚠️ Repository direto, sem CQRS | ❌ Sem página | ❌ | ❌ Incompleto |
| Manutenções | ⚠️ Repository direto, sem CQRS | ❌ Sem página | ❌ | ❌ Incompleto |
| Alertas | ✅ Endpoint existe no controller | ❌ Sem página | ❌ | ⚠️ Parcial |
| Usuários | ⚠️ Sem autorização, sem hash | ❌ Sem página gerencial | ❌ | ❌ Incompleto |

---

## Segurança — Problemas Críticos

### 🔴 CRÍTICO — Controllers sem [Authorize]
- **ClientesController** — sem `[Authorize]`, qualquer um acessa a API
- **VeiculosController** — sem `[Authorize]`
- **ServicosController** — sem `[Authorize]`
- **UsuariosController** — sem `[Authorize]`, qualquer um pode criar usuários
- **AuthController** — correto, deve ser público

### 🔴 CRÍTICO — Hashing de senha inseguro
- `AuthService.HashPasswordAsync()` usa **SHA256** — algoritmo não apropriado para senhas
- SHA256 é rápido demais, vulnerável a ataques de força bruta/rainbow table
- Deve usar **BCrypt** ou **Argon2** com fator de custo

### 🔴 CRÍTICO — AuthService frontend usa autenticação mock
- `auth.service.ts` nunca chama a API real
- Qualquer email/senha funciona no frontend
- Token real do JWT não é armazenado

### 🟡 ALTO — UsuariosController sem hash na criação
- `Create()` tem comentário `// TODO: Implementar hash de senha`
- Senhas estão sendo salvas em texto puro

### 🟡 ALTO — JWT Secret hardcoded como fallback
- `AuthService.cs` e `Program.cs` têm fallback `"AutoGestorLocalDevelopmentSecretKey_ChangeMe_2026!"` no código
- Deve estar apenas em `appsettings.json` (e este fora do git)

### 🟡 ALTO — CORS permissivo demais em produção
- Produção precisará restringir o CORS além de `localhost:4200`

---

## Validações de Negócio Faltantes

### Serviços
- ❌ Não valida se `VeiculoId` pertence ao `ClienteId` informado
- ❌ Não impede criar serviço para cliente/veículo inativo
- ❌ Não impede deletar serviço com movimentações financeiras vinculadas

### Clientes
- ❌ Não valida formato de CPF/CNPJ (só unicidade no banco)
- ❌ Não impede desativação de cliente com serviços em aberto/andamento

### Veículos
- ❌ Não impede desativação de veículo com serviços em aberto/andamento

### Financeiro
- ❌ Não valida `Valor > 0`
- ❌ Não valida formato de data (datas futuras em movimentações)

### Manutenções
- ❌ Não valida `PeriodicidadeDias > 0`
- ❌ Não valida que `DataPrevistaProximaManutencao > DataUltimaManutencao`

### Usuários
- ❌ Sem validação de força de senha
- ❌ Sem rate limiting no endpoint de login (brute force)

---

## Backend — O que está implementado

### ✅ Domínio completo
Todas as entidades e interfaces existem:
- `Cliente`, `Veiculo`, `Servico`, `Usuario`, `MovimentacaoFinanceira`, `ManutencaoPeriodica`
- Enums: `StatusServico`, `StatusManutencao`, `TipoMovimentacao`, `CategoriaMovimentacao`, `PerfilUsuario`
- Todos os `IRepository` definidos em `Dominio/Interfaces/`

### ✅ CQRS implementado (Clientes e Veículos)
**Clientes:**
- `CreateClienteCommand` + Handler — valida CPF/CNPJ duplicado ✅
- `UpdateClienteCommand` + Handler
- `DeleteClienteCommand` + Handler
- `GetAllClientesQuery` + Handler
- `GetClienteByIdQuery` + Handler

**Veículos:**
- `CreateVeiculoCommand` + Handler
- `UpdateVeiculoCommand` + Handler
- `DeleteVeiculoCommand` + Handler
- `GetAllVeiculosQuery` + Handler
- `GetVeiculoByIdQuery`, `GetVeiculoByPlacaQuery`, `GetVeiculosByClienteQuery` + Handlers

### ⚠️ Repositório direto (sem CQRS)
- `ServicosController` — chama `IServicoRepository` diretamente
- `MovimentacoesFinanceirasController` — chama `IMovimentacaoFinanceiraRepository` diretamente
- `ManutencoesPeriodicasController` — chama `IManutencaoPeriodicaRepository` diretamente
- `UsuariosController` — chama `IUsuarioRepository` diretamente

### ✅ Infraestrutura completa
- Todos os repositórios implementados em `Infra/Repositories/`
- `AppDbContext` configurado com todas as entidades
- Migration `InitialCreate` criada e funcional
- JWT configurado corretamente no `Program.cs`
- CORS configurado para Angular

### ❌ Faltando no backend
- CQRS para Serviços, Financeiro, Manutenções, Usuários
- Endpoint de dashboard (`/api/dashboard/resumo`)
- Testes unitários e de integração (zero testes de backend)
- Middleware global de tratamento de erros
- Logging estruturado

---

## Frontend — O que está implementado

### ✅ Estrutura e roteamento
- Angular 17+ com SSR configurado
- `AuthGuard` e `PublicGuard` funcionais
- Rotas protegidas: `/dashboard`, `/clientes`, `/veiculos`, `/servicos`
- Rotas públicas: `/`, `/login`, `/cadastro`

### ✅ Componentes existentes
- `navbar` — responsivo com hamburger
- `login` — formulário reativo com validação visual
- `home` — página institucional com identidade visual
- `dashboard` — cards de stats, ações rápidas, lista de serviços recentes
- `clientes` — listagem + `cliente-form`
- `veiculos` — `veiculo-list` + `veiculo-form`
- `servicos` — só `servico-form` (sem list)

### ❌ Faltando no frontend
| Página | Status |
|--------|--------|
| `/financeiro` | ❌ Não existe |
| `/manutencoes` | ❌ Não existe |
| `/alertas` | ❌ Não existe (só cards no dashboard) |
| `/usuarios` | ❌ Não existe |
| `/historico` | ❌ Não existe |
| `/servicos` (list) | ❌ Só form, sem listagem |

### ❌ AuthService não chama API real
- `auth.service.ts` usa `mock-jwt-token-` + timestamp
- Qualquer credencial aceita no frontend
- Token JWT real do backend nunca é armazenado

### ⚠️ Dashboard com dados mockados
- `dashboard.component.ts` busca dados mockados ou não conecta à API real
- Exibe "Cliente ID: X" em vez do nome do cliente (join não feito)

### ⚠️ Rotas do dashboard inválidas
- Botões de "Ações Rápidas" apontam para `/clientes/novo`, `/veiculos/novo`, `/servicos/novo`
- Essas rotas não existem no `app.routes.ts`

---

## Banco de Dados

### ✅ Migration inicial criada
- `20260510123608_InitialCreate` — cria todas as tabelas

### ❌ Faltando
- Seed do usuário administrador (não há nenhum usuário para logar)
- **Nenhum usuário admin existe no banco atualmente**

---

## Arquitetura — Conformidade com Clean Architecture

| Regra | Status |
|-------|--------|
| Domínio sem dependências externas | ✅ |
| Controllers usando MediatR | ⚠️ Só Clientes e Veículos |
| Repositórios implementando interfaces do Domínio | ✅ |
| Commands para escrita, Queries para leitura | ⚠️ Só Clientes e Veículos |
| Migrations para mudanças no banco | ✅ |
| Controllers finos | ⚠️ Alguns com lógica de negócio |

---

## Itens Implementados Nesta Revisão

- [x] Documento de status criado (`docs/STATUS_IMPLEMENTACAO.md`)
- [x] `[Authorize]` adicionado em ClientesController, VeiculosController, ServicosController
- [x] UsuariosController protegido (somente Admin pode gerenciar)
- [x] CQRS completo para Serviços (Create, Update, Delete, GetAll, GetById)
- [x] ServicosController refatorado para MediatR
- [x] Migration `SeedAdminUsuario` com admin@autogestor.local / Admin123@@@
- [x] AuthService frontend conectado à API real
- [x] Página Financeiro criada
- [x] Página Manutenções criadas
- [x] Serviço-list criado, rotas corrigidas
- [x] Design renovado significativamente (design system, dashboard, login, navbar)

---

## Próximos Passos Recomendados

1. **Instalar BCrypt.Net** e migrar hashing de SHA256 para BCrypt
2. **Testes unitários**: mínimo handlers de Clientes e Serviços
3. **Testes de integração**: controllers via WebApplicationFactory
4. **Rate limiting** no endpoint `/api/auth/login`
5. **Historico page**: tela de histórico por cliente/veículo
6. **Usuarios page**: CRUD gerencial de usuários (Admin only)
7. **Dashboard endpoint** `/api/dashboard/resumo` com dados reais agregados
8. **appsettings de produção** com JWT secret via variável de ambiente
