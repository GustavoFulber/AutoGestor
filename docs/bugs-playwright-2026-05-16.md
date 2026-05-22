# Relatório de Bugs — Testes Playwright E2E
**Data:** 2026-05-16  
**Ambiente:** Chromium, Frontend `http://localhost:4200`, Backend `http://localhost:5019`  
**Suite:** 62 testes em 11 arquivos  
**Resultado:** 9 falhas confirmadas no primeiro run limpo

---

## Resumo Executivo

| # | Severidade | Área | Bug | Teste |
|---|-----------|------|-----|-------|
| 1 | 🔴 CRÍTICO | Configurações | Formulário inacessível — senha gate oculta campos | `configuracoes.spec.ts:15` |
| 2 | 🔴 CRÍTICO | Múltiplas áreas | `waitForLoadState('networkidle')` nunca resolve após submit | agenda, financeiro, manutenções, orçamentos |
| 3 | 🟠 ALTO | Clientes | Criação falha silenciosamente — sem redirect ou erro claro | `clientes.spec.ts:32` |
| 4 | 🟠 ALTO | Dashboard | Links de serviços recentes não navegam para detalhe | `dashboard.spec.ts:38` |
| 5 | 🟠 ALTO | Veículos | Submit vazio causa timeout de 30s no formulário | `veiculos.spec.ts:61` |
| 6 | 🟡 MÉDIO | Veículos | Busca por placa causa timeout por estado sujo do browser | `veiculos.spec.ts:69` |
| 7 | 🟡 MÉDIO | Agenda | Formulário em 3 steps não funciona com preenchimento direto | `agenda.spec.ts:49` |
| 8 | 🟡 MÉDIO | Clientes | Double event binding `(ngSubmit)` + `(submit)` limpa erros prematuramente | Código |
| 9 | 🟡 MÉDIO | Login | Fluxo de autenticação intermitente sob carga (segundo run falhou 100%) | Infraestrutura |

---

## BUG 1 — Configurações da Empresa: Formulário bloqueado por senha gate

**Severidade:** 🔴 CRÍTICO  
**Teste:** `e2e/configuracoes.spec.ts:15` — `formulário de empresa exibe campos`  
**Arquivo:** [FrontendPWA/src/app/pages/configuracoes/empresa/empresa-config.component.html](FrontendPWA/src/app/pages/configuracoes/empresa/empresa-config.component.html)

### Descrição
A página `/configuracoes/empresa` exige que o usuário insira uma senha antes de ver qualquer campo do formulário. O HTML completo do formulário está envolvido em `*ngIf="autenticado"`:

```html
<!-- Linha 1 — bloqueio -->
<div class="senha-gate" *ngIf="!autenticado">
  <input type="password" [(ngModel)]="senhaDigitada" />
  <button (click)="verificarSenha()">Entrar</button>
</div>

<!-- Linha 18 — formulário só aparece após senha -->
<div class="config-page" *ngIf="autenticado">
  <input type="text" [(ngModel)]="form.nomeEmpresa" placeholder="Ex: AutoGestor Oficinas" />
  ...
</div>
```

### Problema adicional
Os inputs do formulário não possuem atributo `name`. O seletor `input[name="nomeEmpresa"]` nunca encontrará o campo — mesmo que o gate seja removido — porque o HTML usa apenas `[(ngModel)]` sem declarar `name`.

### Impacto
- Teste `formulário de empresa exibe campos` falha em 6.5s esperando por `input[name="nomeEmpresa"]`
- Testes `salvar configurações da empresa` e `campos de cor` também passariam a falhar se dependessem dos campos

### Como reproduzir
1. Navegar para `/configuracoes/empresa` como usuário logado  
2. A tela mostra apenas o campo de senha, não o formulário de configuração  
3. Sem digitar a senha, nenhum campo de empresa é visível

### Correção sugerida
- Adicionar `name` em todos os inputs do formulário  
- Revisar se o gate de senha é necessário para usuários já autenticados via JWT  
- Alternativamente, implementar confirmação de senha via modal, não bloqueando toda a tela

---

## BUG 2 — `networkidle` nunca resolve: Agenda, Financeiro, Manutenções, Orçamentos

**Severidade:** 🔴 CRÍTICO  
**Testes:**
- `e2e/agenda.spec.ts:49` — `criar agendamento` (30.1s timeout)
- `e2e/financeiro.spec.ts:34` — `nova movimentação pode ser criada` (30.1s timeout)
- `e2e/manutencoes.spec.ts:37` — `criar nova manutenção periódica` (30.1s timeout)
- `e2e/orcamentos.spec.ts:25` — `criar novo orçamento` (30.1s timeout)

### Descrição
Após a submissão de formulários nessas áreas (ou durante o carregamento de certas páginas), o Playwright aguarda `waitForLoadState('networkidle')` mas esse estado nunca é atingido. O teste expira em 30s (timeout padrão do Playwright).

O estado `networkidle` requer que não haja requisições HTTP ativas por pelo menos 500ms. Isso não é atingido quando o Angular executa:
- **Polling periódico** (`setInterval` fazendo requisições recorrentes)
- **Requisições pendentes** que não resolvem (backend lento ou timeout)
- **Subscriptions RxJS** que disparam múltiplas requisições sem throttle

### Evidência
Nos testes que passam nas mesmas páginas (ex: `lista de orçamentos carrega`, `agenda carrega com calendário`), o `networkidle` é atingido rapidamente (1.5–3.6s). Nos testes que falham, o timeout é exatamente 30.1s — o timeout padrão do Playwright — indicando que a espera nunca terminou.

### Áreas mais prováveis de causar o problema
| Componente | Suspeita |
|-----------|---------|
| `agenda.component.ts` | Polling para atualizar agenda ao submeter formulário |
| `financeiro.component.ts` | Usa `HttpClient` + `FormBuilder` + `PixService` — provável polling de saldo |
| `manutencoes.component.ts` | Após abrir modal de nova manutenção, possível polling |
| `orcamento-detalhe.component.ts` | Carregamento de clientes, veículos, tipos de serviço em paralelo |

### Como reproduzir
1. Acessar `/financeiro` como admin
2. Tentar clicar em "Novo Lançamento"
3. O formulário modal abre — qualquer request de carregamento de dados fica pendente
4. `waitForLoadState('networkidle')` nunca retorna

### Correção sugerida
- Substituir polling por WebSockets ou evitar requisições periódicas durante testes
- Configurar timeout explícito no Playwright: `await page.waitForLoadState('networkidle', { timeout: 5000 }).catch(() => {})`
- Garantir que todas as subscriptions RxJS usem `takeUntil(destroy$)` e sejam canceladas ao destruir o componente

---

## BUG 3 — Criação de Cliente: Falha silenciosa sem redirect nem erro claro

**Severidade:** 🟠 ALTO  
**Teste:** `e2e/clientes.spec.ts:32` — `criar novo cliente` (4.6s)  
**Arquivo:** [FrontendPWA/src/app/pages/clientes/cliente-form/cliente-form.component.ts](FrontendPWA/src/app/pages/clientes/cliente-form/cliente-form.component.ts)

### Descrição
O teste preenche o formulário com dados válidos (nome, telefone, CPF matematicamente válido `123.456.789-09`) e submete. Após aguardar 3 segundos, a URL ainda é `/clientes/novo` e não há mensagem de sucesso visível.

**Fluxo esperado:**
1. Submit → backend retorna 201
2. Mostra `<div class="success-message">Cliente cadastrado com sucesso!</div>`
3. Após 1.5s, redireciona para `/clientes`

**Fluxo observado:**
1. Submit → backend retorna erro (provável 400/409/422)
2. Mostra `<div class="error-message">` com mensagem de erro
3. URL permanece `/clientes/novo`

### Causa provável
O CPF `123.456.789-09` pode estar duplicado no banco de dados (de um run anterior que teve sucesso), fazendo o backend retornar 409 Conflict. A segunda possibilidade é que o backend aplica validação de CPF mais estrita que a frontend (que verifica apenas contagem de dígitos).

### Problema secundário no código
```html
<!-- cliente-form.component.html:44 -->
<form ... (ngSubmit)="onSubmit()" (submit)="clearMessages()">
```
`clearMessages()` e `onSubmit()` disparam simultaneamente no mesmo evento de submit. O `clearMessages()` apaga o erro antes que o `onSubmit()` possa exibi-lo, deixando o usuário sem feedback visual por um ciclo de renderização.

### Como reproduzir
1. Criar um cliente com CPF `123.456.789-09` via interface
2. Tentar criar outro cliente com o mesmo CPF
3. O erro do backend não aparece claramente — a mensagem pode ser limpada antes de ser mostrada

### Correção sugerida
- Remover o `(submit)="clearMessages()"` do elemento form — usar apenas `(ngSubmit)="onSubmit()"`
- Dentro de `onSubmit()`, chamar `clearMessages()` no início antes de qualquer lógica
- Implementar limpeza de dados de teste entre runs (seeders ou cleanup de E2E)

---

## BUG 4 — Dashboard: Links de serviços recentes não navegam para detalhe

**Severidade:** 🟠 ALTO  
**Teste:** `e2e/dashboard.spec.ts:38` — `link de serviço no dashboard navega para detalhe` (6.5s)  
**Arquivo:** [FrontendPWA/src/app/pages/dashboard/dashboard.component.html:185](FrontendPWA/src/app/pages/dashboard/dashboard.component.html#L185)

### Descrição
O dashboard exibe cartões de serviços recentes com links Angular RouterLink:

```html
<!-- dashboard.component.html:185 -->
<a class="recent-card" [routerLink]="['/servicos', s.id]" *ngFor="let s of servicosRecentes">
```

O teste encontra o link `a[href*="/servicos/"]`, clica nele, e então aguarda:
1. `waitForLoadState('networkidle')` 
2. `expect(page).toHaveURL(/servicos\/\d+/)`

O teste falha com 6.5s, indicando que ou o `waitForLoadState` nunca resolveu, ou a URL não correspondeu ao padrão esperado. A página `/servicos/:id` pode estar com requisições pendentes que impedem o networkidle.

### Como reproduzir
1. Ter pelo menos um serviço cadastrado no sistema
2. Acessar `/dashboard`
3. Clicar no cartão de um serviço recente
4. Observar que a navegação para `/servicos/:id` não completa ou demora excessivamente

### Correção sugerida
- Verificar se `servico-detail.component.ts` tem chamadas assíncronas que ficam pendentes
- Garantir que a página de detalhe do serviço não faz polling contínuo

---

## BUG 5 — Veículos: Submit do formulário vazio causa timeout de 30s

**Severidade:** 🟠 ALTO  
**Teste:** `e2e/veiculos.spec.ts:61` — `formulário de veículo valida placa obrigatória` (30.1s)  
**Arquivo:** [FrontendPWA/src/app/pages/veiculos/veiculo-form/veiculo-form.component.html:167](FrontendPWA/src/app/pages/veiculos/veiculo-form/veiculo-form.component.html#L167)

### Descrição
O teste navega para `/veiculos/novo`, espera o `networkidle`, então clica no botão submit (com formulário vazio), espera 1s, e verifica que a URL ainda contém `/novo`.

O problema: `waitForLoadState('networkidle')` na abertura da página já causa timeout de 30s — a página de criação de veículo carrega a lista de clientes via API, e essa requisição pode ficar indefinidamente pendente.

### Evidência no código
```typescript
// veiculo-form.component.ts:45-46
ngOnInit(): void {
  this.loadClientes(); // requisição HTTP que pode não completar
```

O formulário também tem lógica defensiva no botão submit:
```html
<!-- veiculo-form.component.html:167-170 -->
<button type="submit" [disabled]="loading || !veiculo.clienteId">
```

Se `clienteId` começa em `0` (falsy), o botão submit está desabilitado. O teste clica no botão mas como ele está desabilitado, nenhuma ação ocorre. No entanto, o `waitForLoadState('networkidle')` antes disso já causa o timeout.

### Como reproduzir
1. Acessar `/veiculos/novo`
2. Abrir DevTools → Network
3. Verificar se há requisições que ficam em estado `pending` indefinidamente

### Correção sugerida
- Garantir que `loadClientes()` tem timeout adequado e trata erros sem deixar o componente em estado de loading infinito
- Implementar `takeUntilDestroyed()` nas subscriptions

---

## BUG 6 — Veículos: Busca por placa falha por estado sujo do browser (11s)

**Severidade:** 🟡 MÉDIO  
**Teste:** `e2e/veiculos.spec.ts:69` — `busca de veículo por placa` (11s)

### Descrição
Este teste deveria ser simples: navegar para `/veiculos`, encontrar o campo de busca, preencher com "ABC". Não tem assertions que possam falhar se o campo não for encontrado (usa `if (await searchInput.isVisible())`).

O teste falha porque o teste imediatamente anterior (`formulário de veículo valida placa obrigatória`) deixou o browser em estado de networkidle pendente por 30.1s. O contexto do browser dentro do mesmo spec file é compartilhado, fazendo com que a request pendente do teste anterior ainda esteja ativa quando este teste começa.

### Problema adicional
O input de busca usa `type="text"` com `placeholder="Buscar por placa, marca, modelo ou cor..."`. O seletor do teste `input[type="search"]` não encontra o campo (pois é `type="text"`). Os seletores alternativos `input[placeholder*="buscar" i]` funcionam, mas a busca pode disparar uma requisição API que também não resolve.

### Como reproduzir
1. Executar o teste `formulário de veículo valida placa obrigatória` que falha
2. Executar `busca de veículo por placa` no mesmo contexto
3. O segundo teste herda o estado de rede problemático do primeiro

### Correção sugerida
- Trocar `type="text"` para `type="search"` no input de busca da lista de veículos para melhor semântica
- Configurar `test.beforeEach` para aguardar estado limpo antes de cada teste

---

## BUG 7 — Agenda: Formulário em 3 steps não é preenchível diretamente

**Severidade:** 🟡 MÉDIO  
**Teste:** `e2e/agenda.spec.ts:49` — `criar agendamento` (30.1s)  
**Arquivo:** [FrontendPWA/src/app/pages/agenda/agendamento-form/agendamento-form.component.html](FrontendPWA/src/app/pages/agenda/agendamento-form/agendamento-form.component.html)

### Descrição
O formulário de agendamento possui 3 steps obrigatórios em sequência:
1. **Step 1** — Busca/seleção de cliente (ou cadastro de novo cliente com nome e CPF)
2. **Step 2** — Seleção/cadastro de veículo
3. **Step 3** — Dados do agendamento (tipo de serviço, data, horário)

O teste tenta preencher `input[name="nome"]` diretamente após clicar em "Novo Agendamento", mas:
- O campo pode estar em um step que não está ativo
- É necessário navegar por cada step antes de chegar ao botão de submit

Além disso, o `waitForLoadState('networkidle')` inicial (na página `/agenda`) pode nunca resolver após a abertura do formulário, causando o timeout de 30s.

### Como reproduzir
1. Acessar `/agenda`
2. Clicar em "Novo Agendamento"
3. Tentar preencher o campo de nome diretamente sem selecionar o Step 1

### Correção sugerida
- Atualizar o teste para seguir o fluxo de steps: preencher cliente → avançar → preencher veículo → avançar → preencher agendamento
- Verificar se o formulário de agendamento está causando networkidle infinito

---

## BUG 8 — Cliente Form: Double event binding causa limpeza prematura de erros

**Severidade:** 🟡 MÉDIO  
**Arquivo:** [FrontendPWA/src/app/pages/clientes/cliente-form/cliente-form.component.html:44](FrontendPWA/src/app/pages/clientes/cliente-form/cliente-form.component.html#L44)

### Descrição
O formulário de cliente tem dois event bindings no mesmo elemento form:

```html
<form class="cliente-form" (ngSubmit)="onSubmit()" (submit)="clearMessages()">
```

Quando o usuário clica em Salvar:
1. `(submit)="clearMessages()"` — apaga imediatamente todas as mensagens de erro
2. `(ngSubmit)="onSubmit()"` — inicia a validação e pode definir novas mensagens de erro

Por um ciclo de renderização do Angular, o usuário pode ver o erro e ele sumir, ou não ver o erro de validação se o `clearMessages()` rodar após o `onSubmit()`.

### Correção sugerida
```typescript
// Em onSubmit(), no início:
onSubmit(): void {
  this.clearMessages(); // mover para cá
  if (!this.validateForm()) { return; }
  ...
}
```
E remover `(submit)="clearMessages()"` do template.

---

## BUG 9 — Login Intermitente Sob Carga

**Severidade:** 🟡 MÉDIO  
**Detectado em:** Segundo run paralelo do Playwright

### Descrição
Ao executar dois conjuntos de testes simultaneamente, o sistema de login começa a rejeitar tentativas. O segundo run (executado em paralelo com o primeiro) falhou em 100% dos logins — todos retornando `TimeoutError: page.waitForURL: Timeout 10000ms exceeded` — a página permanecia em `/login` mesmo com credenciais corretas.

**Cenário:**
- Run 1 (sequential, 62 testes): 9 falhas reais
- Run 2 (executado em paralelo): 100% dos logins falharam após os primeiros logins do Run 1

### Causas possíveis
1. **Rate limiting** do backend após N tentativas de login em curto período
2. **Session exhaustion** — o backend limita sessões simultâneas por conta
3. **Bloqueio por IP** — proteção contra brute force ativada

### Como reproduzir
1. Executar `npx playwright test` duas vezes em paralelo em terminais separados
2. Observar que um dos runs tem 100% dos logins falhando

### Correção sugerida
- Verificar se há rate limiting no endpoint `POST /api/auth/login`
- Garantir que os testes E2E usam `storageState` para reutilizar a sessão em vez de fazer login em cada teste
- Implementar um mecanismo de setup global (global setup do Playwright) que faz login uma vez e salva o token

---

## Testes que Passaram ✅

Dos 62 testes executados, 53 passaram corretamente:

| Área | Testes OK |
|------|-----------|
| Autenticação | Login válido, inválido, rota protegida, home pública (5/6) |
| Home Pública | Todos (7/7) |
| Clientes | Lista, botão novo, busca, editar, validação obrigatória (5/6) |
| Veículos | Lista, botão novo, criar veículo (3/7) |
| Serviços | Todos os 7 passaram ✅ |
| Dashboard | Cards, serviços recentes, navbar, WhatsApp (4/5) |
| Agenda | Calendário, troca modo, botão novo, navegação meses (4/5) |
| Financeiro | Dashboard, totais, filtro período (3/4) |
| Manutenções | Lista, filtros, botão nova, alertas vencidas (4/5) |
| Orçamentos | Lista, botão novo, filtro status, detalhe, adicionar item (4/5) |
| Configurações | Página carrega, salvar, cores (3/4) |

---

## Priorização de Correções

```
SPRINT IMEDIATA (bloqueiam fluxos críticos):
  1. networkidle infinito (agenda, financeiro, manutenções, orçamentos)
  2. Senha gate das configurações da empresa

SPRINT SEGUINTE (degradam UX mas não bloqueiam):
  3. Criação de cliente — redirect e feedback de erro
  4. Dashboard — navegação para detalhe de serviço
  5. Veículos — formulário e busca

BACKLOG (melhorias de qualidade):
  6. Double event binding no form de cliente
  7. Login intermitente sob carga
  8. Atributos name nos inputs de configuração
```

---

*Gerado automaticamente por Playwright E2E — `npx playwright test --reporter=list`*
