# Estratégia de Exclusão e Anonimização — AutoGestor Oficinas

**Versão:** 1.0  
**Data:** 2026-05-15

---

## 1. Princípio Geral

A exclusão completa de dados pessoais pode comprometer a integridade de registros contábeis, histórico de serviços e obrigações legais. Por isso, a estratégia adotada é:

- **Exclusão física:** apenas para dados sem dependências críticas
- **Anonimização:** substituição de dados pessoais por valores não identificáveis, mantendo a integridade dos registros
- **Desativação lógica:** manter o registro, bloquear acesso e marcar como inativo

---

## 2. Estratégia por Entidade

### 2.1 Usuário do Sistema (colaborador)

**Situação:** solicitação de exclusão ou desligamento do colaborador

**Ação:** Anonimização + Desativação

```
Nome          → "Usuário Removido"
Email         → "removido_<id>@anonimizado.interno"
SenhaHash     → valor inválido (string vazia ou hash de string aleatória)
Ativo         → false
Anonimizado   → true
DataAnonimizacao → DateTime.UtcNow
```

**O que é mantido:** registros de aceite de termos, logs de auditoria (sem dados pessoais), ID do usuário para integridade referencial.

**Por que não excluir:** o usuário pode ter criado registros de OS, agendamentos e movimentações financeiras cujo histórico precisa ser preservado.

---

### 2.2 Cliente da Oficina

**Situação:** solicitação de exclusão pelo titular ou por inatividade prolongada

**Ação:** Anonimização (não exclusão física)

```
Nome          → "Cliente Removido"
Telefone      → ""
WhatsApp      → ""
CpfCnpj       → ""
Endereco      → ""
Observacoes   → ""
Ativo         → false
Anonimizado   → true
DataAnonimizacao → DateTime.UtcNow
```

**O que é mantido:** IDs de serviços, ordens de serviço, movimentações financeiras e manutenções (necessários para auditoria e obrigações fiscais).

**Por que não excluir:** histórico de serviços tem valor contábil e pode ser exigido por obrigação legal.

---

### 2.3 Agendamentos

**Situação:** após conclusão do agendamento ou por solicitação do titular

**Ação:** Exclusão física (se não vinculado a OS) ou Anonimização (se vinculado a OS já criada)

```
Nome      → "Anônimo"
Cpf       → ""
Telefone  → ""
WhatsApp  → ""
```

**O que é mantido:** data, tipo de serviço, status (para histórico operacional).

---

### 2.4 Orçamentos

**Situação:** solicitação de exclusão de cliente

**Ação:** Anonimização dos campos pessoais

```
NomeCliente    → "Cliente Anonimizado"
CpfCnpjCliente → ""
TelefoneCliente → ""
```

**O que é mantido:** valores, itens, datas (para registros contábeis).

---

## 3. Fluxo de Solicitação

```
Titular solicita exclusão/anonimização
        ↓
Sistema cria SolicitacaoLgpd com tipo "Exclusao" ou "Anonimizacao"
        ↓
Administrador recebe notificação (painel LGPD)
        ↓
Administrador avalia: existem obrigações legais que impedem a exclusão?
        ↓
SIM: anonimizar + responder ao titular com justificativa
NÃO: excluir + responder ao titular com confirmação
        ↓
Status da solicitação → "Concluída"
        ↓
Registrar evento no log de auditoria
```

---

## 4. Retenção de Dados por Prazo Legal

| Tipo de Dado | Prazo Sugerido | Base Legal |
|---|---|---|
| Notas fiscais e dados contábeis | 5 anos | Código Tributário Nacional |
| Contratos de serviço | 5 anos | Código Civil |
| Dados de agendamento sem OS gerada | 90 dias após o agendamento | — |
| Logs de autenticação | 6 meses | — |
| Registros de aceite de termos | Duração da relação + 5 anos | LGPD art. 16 |

> Os prazos acima são sugestões. Devem ser validados com assessoria jurídica.

---

## 5. O que NÃO pode ser excluído

- Movimentações financeiras vinculadas a obrigações fiscais
- Notas fiscais emitidas
- Registros de aceite de termos (prova de consentimento)
- Logs de auditoria de ações críticas

---

## 6. Implementação Técnica

A anonimização é executada pelo endpoint:

```
POST /lgpd/anonimizar-usuario/{id}   (requer perfil Administrador)
POST /lgpd/anonimizar-cliente/{id}   (requer perfil Administrador)
```

Os campos são substituídos conforme a tabela acima e os campos `Anonimizado = true` e `DataAnonimizacao` são preenchidos automaticamente.

---

## 7. Registros que Devem ser Mantidos Após Anonimização

Após anonimizar um cliente ou usuário, os seguintes dados permanecem no banco:
- ID do registro (para integridade referencial)
- Datas de criação e modificação (para auditoria)
- Registros de aceite de termos (sem dados pessoais além do ID)
- Histórico de serviços (sem identificação da pessoa)
- Movimentações financeiras (sem identificação da pessoa)
