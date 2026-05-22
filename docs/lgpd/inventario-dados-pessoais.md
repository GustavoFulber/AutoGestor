# Inventário de Dados Pessoais — AutoGestor Oficinas

**Versão:** 1.0  
**Data:** 2026-05-15  
**Responsável:** DPO / Administrador do Sistema

---

## 1. Usuários do Sistema (Funcionários/Colaboradores)

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Nome | Cadastro de usuário | Tabela `Usuarios` | Identificação do colaborador | Sim | `POST /usuarios` | — |
| E-mail | Cadastro de usuário | Tabela `Usuarios` | Login e comunicação | Sim | `POST /usuarios`, `POST /auth/login` | Índice único; exposto no JWT |
| Senha (hash) | Cadastro de usuário | Tabela `Usuarios` (hash SHA256) | Autenticação | Sim | `POST /usuarios`, `POST /auth/login` | **RISCO:** SHA256 não é adequado para senhas — recomenda-se bcrypt/Argon2 |
| Perfil/Função | Cadastro de usuário | Tabela `Usuarios` | Controle de acesso (RBAC) | Sim | `POST /usuarios` | Exposto no JWT |
| Último login | Automático no login | Tabela `Usuarios` | Auditoria de acesso | Não | `POST /auth/login` | Dado comportamental |
| Status (ativo) | Cadastro/Edição | Tabela `Usuarios` | Controle de acesso | Sim | `PUT /usuarios/{id}` | — |
| Data de criação | Automático | Tabela `Usuarios` | Auditoria | Não | — | — |

---

## 2. Clientes da Oficina

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Nome | Cadastro de cliente | Tabela `Clientes` | Identificação do cliente | Sim | `POST /clientes`, Tela Clientes | — |
| Telefone | Cadastro de cliente | Tabela `Clientes` | Contato | Não | `POST /clientes` | — |
| WhatsApp | Cadastro de cliente | Tabela `Clientes` | Comunicação via app | Não | `POST /clientes` | — |
| CPF/CNPJ | Cadastro de cliente | Tabela `Clientes` | Identificação fiscal | Não | `POST /clientes` | **RISCO:** Dado sensível; índice único; armazenado sem criptografia |
| Endereço | Cadastro de cliente | Tabela `Clientes` | Localização/Entrega | Não | `POST /clientes` | — |
| Observações | Cadastro de cliente | Tabela `Clientes` | Notas internas | Não | `POST /clientes` | Pode conter dados sensíveis não mapeados |

---

## 3. Veículos (vinculados a clientes)

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Placa | Cadastro de veículo | Tabela `Veiculos` | Identificação do veículo | Sim | `POST /veiculos` | Índice único; identifica indiretamente o proprietário |
| Marca/Modelo/Ano | Cadastro de veículo | Tabela `Veiculos` | Dados técnicos | Sim | `POST /veiculos` | — |
| Cor | Cadastro de veículo | Tabela `Veiculos` | Dados técnicos | Não | `POST /veiculos` | — |
| Quilometragem | Serviços/Manutenção | Tabela `Veiculos` | Controle de manutenção | Não | `PUT /veiculos/{id}` | Dado comportamental do proprietário |
| Observações | Cadastro de veículo | Tabela `Veiculos` | Notas técnicas | Não | `POST /veiculos` | Pode conter dados pessoais |
| ClienteId (FK) | Automático | Tabela `Veiculos` | Vínculo proprietário | Sim | — | Liga veículo ao titular dos dados |

---

## 4. Agendamentos

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Nome | Formulário público de agendamento | Tabela `Agendamentos` | Identificação do solicitante | Sim | `POST /agendamentos`, Consulta Pública | **RISCO:** Coletado sem autenticação — verificar se há consentimento explícito |
| CPF | Formulário público | Tabela `Agendamentos` | Identificação | Não | `POST /agendamentos` | **RISCO:** CPF coletado anonimamente sem consentimento registrado |
| Telefone | Formulário público | Tabela `Agendamentos` | Contato para confirmação | Não | `POST /agendamentos` | — |
| WhatsApp | Formulário público | Tabela `Agendamentos` | Contato via app | Não | `POST /agendamentos` | — |
| Placa | Formulário público | Tabela `Agendamentos` | Identificação do veículo | Não | `POST /agendamentos` | — |
| Descrição do problema | Formulário público | Tabela `Agendamentos` | Triagem do serviço | Não | `POST /agendamentos` | Pode conter dados médicos/saúde do veículo associado à pessoa |
| Data/Horário desejado | Formulário público | Tabela `Agendamentos` | Planejamento | Sim | `POST /agendamentos` | Dado comportamental |
| Observações | Formulário público | Tabela `Agendamentos` | Notas adicionais | Não | `POST /agendamentos` | — |

---

## 5. Orçamentos

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Nome do cliente | Formulário de orçamento | Tabela `Orcamentos` | Identificação | Não | `POST /orcamentos` | **RISCO:** Duplica dado já presente em `Clientes` |
| CPF/CNPJ do cliente | Formulário de orçamento | Tabela `Orcamentos` | Identificação fiscal | Não | `POST /orcamentos` | **RISCO:** Dado duplicado sem controle centralizado |
| Telefone do cliente | Formulário de orçamento | Tabela `Orcamentos` | Contato | Não | `POST /orcamentos` | Dado duplicado |
| Placa | Formulário de orçamento | Tabela `Orcamentos` | Identificação do veículo | Não | `POST /orcamentos` | — |
| Formas de pagamento | Orçamento | Tabela `Orcamentos` | Registro financeiro | Não | `POST /orcamentos` | Pode conter dados bancários |
| Observação do cliente | Orçamento | Tabela `Orcamentos` | Notas do cliente | Não | `POST /orcamentos` | — |

---

## 6. Ordens de Serviço

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Descrição do problema | Abertura da OS | Tabela `Servicos` | Diagnóstico técnico | Sim | `POST /servicos` | — |
| Serviços realizados | Execução | Tabela `Servicos` | Histórico técnico | Não | `PUT /servicos/{id}` | — |
| Peças utilizadas | Execução | Tabela `Servicos` | Histórico técnico | Não | `PUT /servicos/{id}` | — |
| Quilometragem | Abertura da OS | Tabela `Servicos` | Registro técnico | Não | `POST /servicos` | Dado comportamental |
| Observações do cliente | Abertura da OS | Tabela `Servicos` | Notas internas | Não | `POST /servicos` | — |
| ClienteId / VeiculoId | Automático | Tabela `Servicos` | Vínculo ao titular | Sim | — | Toda a OS é vinculada ao titular dos dados |

---

## 7. Manutenções Periódicas

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Tipo de manutenção | Registro | Tabela `ManutencoesPeriodicas` | Controle preventivo | Sim | `POST /manutencoes-periodicas` | — |
| Km última/próxima manutenção | Registro | Tabela `ManutencoesPeriodicas` | Alertas preventivos | Não | `POST /manutencoes-periodicas` | Dado comportamental do titular |
| Data última/próxima manutenção | Registro | Tabela `ManutencoesPeriodicas` | Alertas preventivos | Não | `POST /manutencoes-periodicas` | — |
| Observações | Registro | Tabela `ManutencoesPeriodicas` | Notas técnicas | Não | `POST /manutencoes-periodicas` | — |

---

## 8. Movimentações Financeiras

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Descrição | Geração automática | Tabela `MovimentacoesFinanceiras` | Registro contábil | Sim | Automático ao finalizar OS | — |
| Valor | Geração automática | Tabela `MovimentacoesFinanceiras` | Registro contábil | Sim | — | — |
| Data | Geração automática | Tabela `MovimentacoesFinanceiras` | Registro contábil | Sim | — | — |
| Tipo (entrada/saída) | Geração automática | Tabela `MovimentacoesFinanceiras` | Classificação | Sim | — | — |
| ServicoId (FK) | Automático | Tabela `MovimentacoesFinanceiras` | Vínculo à OS | Sim | — | Liga indiretamente ao titular dos dados |

---

## 9. Dados de Autenticação / Sessão

| Campo | Onde é coletado | Onde é armazenado | Finalidade | Obrigatório | Telas/Endpoints | Risco/Observação |
|-------|----------------|-------------------|------------|-------------|-----------------|-----------------|
| Token JWT | Login | `localStorage` no navegador | Manter sessão autenticada | Sim | `POST /auth/login` | **RISCO:** localStorage vulnerável a XSS — considerar HttpOnly cookie |
| Dados decodificados do JWT | Automático | Memória do navegador | Identificar usuário atual | — | — | Contém nome, email, perfil |

---

## 10. Dados Criados pela LGPD (Novos)

| Dado | Tabela | Finalidade | Observação |
|------|--------|------------|------------|
| AceiteTermos | `AceitesTermos` | Registrar consentimento do usuário | Inclui versão aceita, data, IP, user-agent |
| SolicitacaoLgpd | `SolicitacoesLgpd` | Registrar pedidos dos titulares (acesso, exclusão, etc.) | Inclui status, resposta |

---

## Pontos de Atenção

| # | Risco Identificado | Severidade | Recomendação |
|---|-------------------|------------|--------------|
| 1 | Senha armazenada com SHA256 (não é algoritmo de hash de senha) | Alta | Migrar para BCrypt ou Argon2 |
| 2 | CPF coletado no agendamento público sem consentimento registrado | Alta | Adicionar aviso de LGPD no formulário público |
| 3 | Dados duplicados de CPF/CNPJ em Orcamentos (vs. tabela Clientes) | Média | Avaliar uso de referência via ClienteId |
| 4 | Token JWT no localStorage | Média | Avaliar HttpOnly cookie para produção |
| 5 | Sem política de retenção de dados | Alta | Definir prazos de guarda para cada tipo de dado |
| 6 | Sem mecanismo de exclusão/anonimização automatizado | Alta | Implementado via SolicitacaoLgpd (manual) |
| 7 | Observações livres podem conter dados pessoais não mapeados | Baixa | Orientar operadores via treinamento |
| 8 | Dados de clientes podem ser acessados por qualquer usuário autenticado | Média | Avaliar segregação por perfil |
