# Pontos para Validação Jurídica e Técnica — LGPD

**Versão:** 1.0  
**Data:** 2026-05-15

---

## 1. Pontos que Exigem Validação Jurídica

| # | Ponto | Descrição | Urgência |
|---|-------|-----------|----------|
| 1 | **Prazo de retenção de dados** | Definir exatamente por quanto tempo cada tipo de dado deve ser mantido, balanceando LGPD com obrigações fiscais e cíveis. | Alta |
| 2 | **Base legal para o tratamento** | Confirmar qual base legal do art. 7º da LGPD se aplica a cada finalidade (consentimento, legítimo interesse, cumprimento de obrigação legal, execução de contrato). | Alta |
| 3 | **Coleta de CPF no agendamento público** | O formulário público coleta CPF sem autenticação. Verificar se há base legal adequada e se o aviso de privacidade é suficiente. | Alta |
| 4 | **Encarregado (DPO)** | A LGPD exige indicação de encarregado. Nomear formalmente e publicar o contato. | Alta |
| 5 | **Menores de idade** | Se algum cliente puder ser menor de 18 anos, definir política específica (LGPD art. 14). | Média |
| 6 | **Compartilhamento de dados com terceiros** | Listar todos os fornecedores que terão acesso a dados pessoais (ex: servidor de hospedagem) e firmar cláusulas de proteção de dados. | Alta |
| 7 | **Transferência internacional** | Se o servidor estiver fora do Brasil, verificar adequação à LGPD para transferências internacionais. | Média |
| 8 | **Dados de pagamento** | O campo "Formas de Pagamento" em Orçamentos pode conter dados bancários. Avaliar se requer tratamento específico. | Média |

---

## 2. Pontos Técnicos que Precisam de Decisão

| # | Ponto | Descrição | Recomendação |
|---|-------|-----------|--------------|
| 1 | **Algoritmo de hash de senha** | SHA256 não é adequado para senhas (sem salt, rápido demais). | Migrar para BCrypt (requer atualização de todas as senhas existentes no próximo login). |
| 2 | **Token JWT no localStorage** | Vulnerável a ataques XSS. | Avaliar uso de HttpOnly cookies em produção. |
| 3 | **Dados duplicados em Orcamentos** | CPF/CNPJ e telefone do cliente são duplicados na tabela de orçamentos. | Avaliar se devem referenciar sempre a tabela Clientes. |
| 4 | **Logs de auditoria** | Atualmente não há log de auditoria estruturado para ações sensíveis. | Implementar EventLog/AuditLog para rastrear alterações em dados pessoais. |
| 5 | **HTTPS em produção** | O backend só força HTTPS fora do Development. | Confirmar que o ambiente de produção tem certificado TLS válido e redirecionamento forçado. |
| 6 | **Campo de observações livre** | Campos de observação em todas as entidades podem armazenar dados pessoais não mapeados. | Orientar operadores e considerar avisos na interface. |

---

## 3. Campos Opcionais que Merecem Avaliação

| Campo | Entidade | Situação Atual | Sugestão |
|-------|----------|---------------|----------|
| CPF/CNPJ | Cliente | Opcional (sem obrigatoriedade no código) | Confirmar se realmente é necessário para a maioria dos casos |
| Endereço | Cliente | Opcional | Verificar se é usado operacionalmente |
| CPF | Agendamento | Opcional | Avaliar se é realmente necessário no agendamento público |
| Telefone | Usuário/Colaborador | Não coletado atualmente | Não coletar se não houver finalidade |

---

## 4. Campos Obrigatórios sem Justificativa Visível

| Campo | Entidade | Observação |
|-------|----------|------------|
| Telefone | Cadastro de usuário (frontend) | Obrigatório no formulário, mas não mapeado na entidade Usuario — verificar consistência |

---

## 5. Textos que Precisam de Revisão Profissional

- `docs/lgpd/politica-privacidade-base.md` — revisar prazos, bases legais e completar dados da empresa
- `docs/lgpd/termos-uso-base.md` — revisar limitações de responsabilidade e foro competente
- Textos exibidos nas telas de aceite de termos e política de privacidade do sistema

---

## 6. Próximos Passos Recomendados

1. Nomear encarregado de dados (DPO)
2. Definir prazos de retenção com assessoria jurídica
3. Completar dados da empresa nos documentos de base
4. Avaliar migração do hash de senha para BCrypt
5. Realizar treinamento dos colaboradores sobre uso correto dos dados
6. Publicar Política de Privacidade e Termos de Uso oficiais
7. Registrar a implementação na ANPD, se aplicável
