# LGPD — Documentação de Conformidade

**Versão:** 1.0  
**Data:** 2026-05-15  
**Projeto:** AutoGestor Oficinas

---

## Resumo das Alterações

Este módulo implementa os requisitos da Lei Geral de Proteção de Dados (LGPD — Lei nº 13.709/2018) no sistema AutoGestor Oficinas.

---

## Telas Impactadas

| Tela | O que mudou |
|------|-------------|
| Login (`/login`) | Adicionados links para Política de Privacidade e Termos de Uso |
| Cadastro (`/cadastro`) | Aceite explícito com links clicáveis para Política e Termos |
| Política de Privacidade (`/politica-privacidade`) | Nova página pública |
| Termos de Uso (`/termos-de-uso`) | Nova página pública |
| Preferências de Privacidade (`/preferencias-privacidade`) | Nova página para gerenciar consentimento de cookies |
| Solicitação LGPD (`/lgpd/solicitacao`) | Nova página para titular solicitar direitos |
| Painel LGPD (`/lgpd/admin`) | Nova área administrativa para visualizar e responder solicitações |
| Rodapé (todas as telas autenticadas) | Adicionados links LGPD |
| Cookie Banner | Novo componente exibido no primeiro acesso |

---

## Endpoints Criados

| Método | Endpoint | Descrição | Auth |
|--------|----------|-----------|------|
| `POST` | `/lgpd/aceite-termos` | Registra aceite de Política e Termos pelo usuário | Sim |
| `GET` | `/lgpd/aceite-termos/meu` | Retorna o aceite mais recente do usuário logado | Sim |
| `POST` | `/lgpd/solicitacoes` | Cria solicitação LGPD do titular | Sim |
| `GET` | `/lgpd/solicitacoes` | Lista todas as solicitações (admin) | Sim (Admin) |
| `GET` | `/lgpd/solicitacoes/minhas` | Lista solicitações do usuário logado | Sim |
| `PUT` | `/lgpd/solicitacoes/{id}/responder` | Admin responde a uma solicitação | Sim (Admin) |
| `GET` | `/lgpd/exportar-dados` | Exporta dados pessoais do usuário em JSON | Sim |
| `POST` | `/lgpd/anonimizar-usuario/{id}` | Anonimiza dados de um usuário | Sim (Admin) |
| `POST` | `/lgpd/anonimizar-cliente/{id}` | Anonimiza dados de um cliente | Sim (Admin) |

---

## Tabelas Criadas

| Tabela | Descrição |
|--------|-----------|
| `AceitesTermos` | Registra cada aceite de Política e Termos com versão, data, IP e user-agent |
| `SolicitacoesLgpd` | Registra pedidos dos titulares (acesso, correção, exclusão, etc.) |

---

## Campos Adicionados a Tabelas Existentes

| Tabela | Campo | Tipo | Descrição |
|--------|-------|------|-----------|
| `Usuarios` | `Anonimizado` | bool | Indica se o usuário foi anonimizado |
| `Usuarios` | `DataAnonimizacao` | DateTime? | Data da anonimização |
| `Clientes` | `Anonimizado` | bool | Indica se o cliente foi anonimizado |
| `Clientes` | `DataAnonimizacao` | DateTime? | Data da anonimização |

---

## Como Alterar a Versão da Política/Termos

As versões são controladas pelo arquivo:

```
BackendAPI/src/Aplicacao/Settings/LgpdSettings.cs
```

```csharp
public static class LgpdVersoes
{
    public const string PoliticaPrivacidade = "1.0";
    public const string TermosUso = "1.0";
}
```

Ao alterar a versão:
1. Atualize a constante em `LgpdVersoes`
2. O sistema automaticamente identificará que o usuário não aceitou a nova versão no próximo login
3. O usuário será redirecionado para aceitar os novos termos antes de continuar

---

## Como o Usuário Solicita seus Direitos

1. Usuário acessa o menu > "Minha Privacidade"
2. Clica em "Nova Solicitação"
3. Seleciona o tipo (Acesso, Correção, Exclusão, Anonimização, Portabilidade, etc.)
4. Descreve o pedido
5. Administrador recebe a solicitação no painel `/lgpd/admin`
6. Administrador responde e atualiza o status

---

## Controle de Cookies

As preferências de cookies são salvas no `localStorage` sob a chave `cookie_preferences`:

```json
{
  "essenciais": true,
  "analytics": false,
  "marketing": false,
  "dataAceite": "2026-05-15T12:00:00Z"
}
```

Scripts de analytics e marketing (quando houver) devem verificar essa preferência antes de carregar.

---

## Pontos que Precisam de Validação Jurídica

Veja o arquivo detalhado: [pontos-para-validacao.md](pontos-para-validacao.md)

Resumo dos principais pontos:
- Nomear formalmente o DPO/Encarregado
- Definir prazos de retenção com assessoria jurídica
- Confirmar base legal para cada finalidade de tratamento
- Completar dados da empresa nos textos de Política e Termos
- Validar coleta de CPF no formulário público de agendamento

---

## Checklist LGPD

- [x] Inventário de dados pessoais (`inventario-dados-pessoais.md`)
- [x] Política de Privacidade (texto-base + página no sistema)
- [x] Termos de Uso (texto-base + página no sistema)
- [x] Aceite explícito de termos e política no cadastro
- [x] Versionamento dos aceites
- [x] Registro do aceite no backend (tabela `AceitesTermos`)
- [x] Banner de cookies
- [x] Página de Preferências de Privacidade
- [x] Solicitação de direitos do titular (tabela `SolicitacoesLgpd`)
- [x] Painel administrativo para solicitações LGPD
- [x] Exportação de dados pessoais do usuário
- [x] Anonimização de usuário/cliente
- [x] Estratégia de exclusão documentada
- [x] Links LGPD no login, rodapé e menu
- [x] Migrations aplicadas
- [x] Documentação completa
- [ ] Nomear DPO e publicar contato
- [ ] Completar dados legais nos textos de Política e Termos
- [ ] Validar prazos de retenção com jurídico
- [ ] Avaliar migração do hash de senha para BCrypt
- [ ] Treinar colaboradores

---

## Como Testar Manualmente

1. **Aceite de termos:** criar novo usuário > verificar que o aceite é gravado na tabela `AceitesTermos`
2. **Versionamento:** alterar versão em `LgpdVersoes` > fazer login > sistema deve solicitar novo aceite
3. **Solicitação LGPD:** acessar `/lgpd/solicitacao` > criar solicitação > verificar no painel admin
4. **Exportação:** acessar menu > "Exportar meus dados" > verificar JSON com dados do usuário
5. **Anonimização:** no painel admin, anonimizar cliente > verificar que campos pessoais foram substituídos
6. **Cookie banner:** abrir sistema em aba anônima > banner deve aparecer > aceitar/recusar > preferência salva no localStorage
7. **Páginas públicas:** acessar `/politica-privacidade` e `/termos-de-uso` sem autenticação
