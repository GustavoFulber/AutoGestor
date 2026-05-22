# Área Logada — AutoGestor Oficinas

> Funcionalidades acessíveis somente após autenticação. Todas as rotas são protegidas pelo `AuthGuard`, que verifica a presença de um token JWT válido no `localStorage`. Requisições sem token recebem `401 Unauthorized` e o sistema executa logout automático.

---

## Dashboard

### Resumo
Painel principal do sistema após o login. Exibe um resumo operacional da oficina: estatísticas de clientes, veículos, ordens de serviço, saldo financeiro e alertas de manutenção vencida ou próxima do vencimento.

### Onde fica
- Rota frontend: `/dashboard`
- Página/componente: `src/app/pages/dashboard/`
- Controller/backend: Múltiplos controllers (agregação no frontend)
- Service: `ApiService`
- Endpoints/API (chamados em paralelo com `forkJoin`):
  - `GET /api/clientes`
  - `GET /api/veiculos`
  - `GET /api/servicos`
  - `GET /api/movimentacoesfinanceiras/saldo`
  - `GET /api/manutencoesperiodicas/alertas`
- Tabelas relacionadas: `Clientes`, `Veiculos`, `Servicos`, `MovimentacoesFinanceiras`, `ManutencoesPeriodicas`

### Quem pode acessar
Qualquer usuário autenticado (todos os perfis).

### Regras de negócio
- Os dados são carregados em paralelo ao inicializar o componente.
- O saldo exibido é calculado com base nas movimentações do mês corrente: `totalEntradas - totalSaidas`.
- Os alertas de manutenção retornam:
  - `vencidas`: manutenções com status `Vencida`
  - `vencendo`: manutenções com status `ProximaVencimento`
  - `manutencoesVencidas[]`: lista detalhada para exibição
- Os últimos 5 serviços abertos ou em andamento são listados em "Serviços Recentes".
- Cards de estatísticas exibidos: Total de Clientes, Total de Veículos, OS Abertas, OS Em Andamento, OS Finalizadas, Entradas do mês, Saídas do mês, Saldo do mês, Alertas Vencidas, Alertas Próximas.
- Ao clicar em um serviço recente, o sistema navega para os detalhes do serviço.
- Alertas de manutenção possuem ação de envio via WhatsApp (link `wa.me`).

### Fluxo principal
1. Usuário faz login e é redirecionado para `/dashboard`.
2. Componente carrega todos os dados em paralelo.
3. Dashboard exibe cards de estatísticas, lista de serviços recentes e alertas de manutenção.
4. Usuário pode clicar nos cards ou serviços para navegar para as respectivas telas.

### Fluxos alternativos
- Se algum endpoint falhar: o card correspondente exibe `0` ou vazio sem travar a tela.
- Se não houver alertas: a seção de manutenções exibe mensagem vazia.
- Se não houver serviços recentes: a lista exibe mensagem de lista vazia.

### Integrações
- **WhatsApp**: Link direto `wa.me` para enviar mensagem ao cliente sobre manutenção vencida ou próxima.

### Dados utilizados
- Totais de clientes, veículos e serviços por status
- `ValorTotal`, `DataEntrada`, `Status` dos serviços
- Saldo financeiro mensal
- `DataPrevistaProximaManutencao`, `QuilometragemProximaManutencao`, `TipoManutencao`
- `WhatsApp` do cliente para alertas

### Observações técnicas
- Usa `forkJoin` do RxJS para carregar 5 endpoints em paralelo.
- Serviços clicáveis no dashboard navegam para `/servicos/:id`.

---

## Clientes

### Resumo
Módulo completo de gestão de clientes da oficina: listagem, cadastro, edição, visualização e exclusão.

### Onde fica
- Rota frontend: `/clientes`, `/clientes/novo`, `/clientes/:id`, `/clientes/:id/editar`
- Página/componente: `src/app/pages/clientes/`
- Controller/backend: `ClientesController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/clientes` — lista todos (com parâmetro `apenasAtivos`)
  - `GET /api/clientes/:id` — detalhe de um cliente
  - `POST /api/clientes` — criar cliente
  - `PUT /api/clientes/:id` — atualizar cliente
  - `DELETE /api/clientes/:id` — excluir/desativar cliente
- Tabelas relacionadas: `Clientes`, `Veiculos`, `Servicos`

### Quem pode acessar
Qualquer usuário autenticado.

### Regras de negócio
- `CpfCnpj` deve ser único — o banco possui índice único na coluna.
- Novo cliente é criado com `Ativo = true` por padrão.
- A busca/filtro funciona por nome, telefone, CPF/CNPJ e WhatsApp.
- O formulário formata o telefone e o CPF/CNPJ em tempo real.
- Ao excluir, o sistema solicita confirmação antes de prosseguir.
- É possível alternar o status `Ativo/Inativo` diretamente na listagem.
- Cliente inativo não pode ter novo serviço criado.
- A listagem suporta filtro `apenasAtivos` para exibir somente clientes ativos.
- Clientes com veículos ou serviços vinculados: a regra de exclusão deve ser confirmada.

### Fluxo principal
1. Usuário acessa `/clientes`.
2. Sistema carrega a lista de clientes via `GET /api/clientes`.
3. Usuário pode pesquisar pelo campo de busca (filtra localmente ou via API).
4. Usuário clica em "Novo" para acessar `/clientes/novo`.
5. Preenche o formulário e salva via `POST /api/clientes`.
6. Sistema exibe mensagem de sucesso e retorna para a lista.

### Fluxos alternativos
- Se `CpfCnpj` já estiver cadastrado: backend retorna erro, frontend exibe mensagem.
- Se cliente estiver vinculado a serviços ativos: confirmar regra de exclusão.
- Busca sem resultados: exibe mensagem de lista vazia.
- Edição: `PUT /api/clientes/:id` com dados atualizados.

### Integrações
- **WhatsApp**: Campo `WhatsApp` pode gerar link direto `wa.me` para contato.

### Dados utilizados
- `Nome` (obrigatório), `Telefone`, `WhatsApp`, `CpfCnpj`, `Endereco`, `Observacoes`, `Ativo`

### Observações técnicas
- Status exibido com cores: verde = ativo, verde petróleo = inativo.
- Formatação de telefone e CPF/CNPJ em tempo real no frontend.

---

## Veículos

### Resumo
Módulo de gestão de veículos. Cada veículo pertence a um cliente. Permite cadastrar, editar, visualizar e excluir veículos, além de atualizar a quilometragem.

### Onde fica
- Rota frontend: `/veiculos`, `/veiculos/novo`, `/veiculos/:id`
- Página/componente: `src/app/pages/veiculos/`
- Controller/backend: `VeiculosController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/veiculos` — lista todos
  - `GET /api/veiculos/:id` — detalhe
  - `GET /api/veiculos/placa/:placa` — busca por placa
  - `GET /api/veiculos/cliente/:clienteId` — veículos de um cliente
  - `POST /api/veiculos` — criar
  - `PUT /api/veiculos/:id` — atualizar
  - `PATCH /api/veiculos/:id/quilometragem` — atualizar apenas KM
  - `DELETE /api/veiculos/:id` — excluir/desativar
- Tabelas relacionadas: `Veiculos`, `Clientes`, `Servicos`, `ManutencoesPeriodicas`

### Quem pode acessar
Qualquer usuário autenticado.

### Regras de negócio
- `Placa` deve ser única — índice único no banco.
- O veículo deve estar vinculado a um `ClienteId` existente e ativo.
- Novo veículo criado com `Ativo = true` por padrão.
- `QuilometragemAtual` é atualizado manualmente pela equipe ou ao registrar uma OS.
- Veículo inativo não pode ter nova OS criada.
- Veículo deve pertencer ao mesmo cliente da OS ao criar um serviço.

### Fluxo principal
1. Usuário acessa `/veiculos`.
2. Sistema carrega a lista de veículos.
3. Usuário seleciona cliente e preenche dados do veículo.
4. Sistema salva via `POST /api/veiculos`.

### Fluxos alternativos
- Se a placa já estiver cadastrada: backend retorna erro.
- Se o cliente não existir ou estiver inativo: sistema impede o cadastro.
- Atualização de quilometragem: endpoint dedicado `PATCH /api/veiculos/:id/quilometragem`.

### Integrações
Nenhuma integração externa.

### Dados utilizados
- `ClienteId` (obrigatório), `Placa` (obrigatório), `Marca`, `Modelo`, `Ano`, `Cor`
- `QuilometragemAtual`, `Observacoes`, `Ativo`

---

## Serviços (Ordens de Serviço)

### Resumo
Módulo central do sistema. Gerencia as Ordens de Serviço (OS): abertura, acompanhamento, adição de itens de mão de obra e peças, finalização e registro de pagamento. Cada OS está vinculada a um cliente e a um veículo.

### Onde fica
- Rota frontend: `/servicos`, `/servicos/novo`, `/servicos/:id`
- Página/componente: `src/app/pages/servicos/`
- Controller/backend: `ServicosController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/servicos` — lista todas as OS
  - `GET /api/servicos/:id` — detalhe de uma OS
  - `GET /api/servicos/cliente/:clienteId` — OS de um cliente
  - `GET /api/servicos/veiculo/:veiculoId` — OS de um veículo
  - `GET /api/servicos/status/:status` — OS por status
  - `POST /api/servicos` — criar OS
  - `PUT /api/servicos/:id` — atualizar OS
  - `PATCH /api/servicos/:id/status` — alterar status
  - `POST /api/servicos/:id/finalizar` — finalizar OS
  - `POST /api/servicos/:id/registrar-pagamento` — registrar pagamento
  - `DELETE /api/servicos/:id` — cancelar/excluir OS
  - `POST /api/servicos/:id/itens-servico` — adicionar item de mão de obra
  - `PUT /api/servicos/:id/itens-servico/:itemId` — atualizar item
  - `DELETE /api/servicos/:id/itens-servico/:itemId` — remover item
  - `POST /api/servicos/:id/itens-peca` — adicionar peça
  - `PUT /api/servicos/:id/itens-peca/:itemId` — atualizar peça
  - `DELETE /api/servicos/:id/itens-peca/:itemId` — remover peça
- Tabelas relacionadas: `Servicos`, `ItensServico`, `ItensPeca`, `Clientes`, `Veiculos`, `MovimentacoesFinanceiras`

### Quem pode acessar
Qualquer usuário autenticado. Ações de finalização e pagamento podem ser restritas por perfil.

### Regras de negócio
- Cliente deve estar ativo para criar uma OS.
- Veículo deve estar ativo e pertencer ao cliente informado.
- Valores de mão de obra e peças não podem ser negativos.
- `ValorTotal` é calculado automaticamente: `ValorMaoDeObra + ValorPecas`.
- Status possíveis e transições:
  - `Aberto (1)` → `EmAndamento (2)` → `AguardandoPeca (3)` → `Finalizado (4)`
  - Qualquer status → `Cancelado (5)`
- `DataEntrada` é definida automaticamente no momento da criação (`DateTime.UtcNow`).
- `DataConclusao` é definida automaticamente ao finalizar.
- Ao finalizar com `GerarMovimentacaoFinanceira = true`: cria automaticamente uma `MovimentacaoFinanceira` do tipo `Entrada` na categoria `Servico`.
- Não é possível finalizar uma OS sem itens de serviço ou valor maior que zero.
- Não é possível finalizar ou alterar uma OS já `Finalizada` ou `Cancelada`.
- `ItemServico.ValorTotal = Quantidade * ValorUnitario` (calculado no backend).
- `ItemPeca.ValorTotal = Quantidade * ValorUnitario` (calculado no backend).
- Ao adicionar/remover itens, o `ValorTotal` da OS é recalculado.

### Fluxo principal
1. Usuário acessa `/servicos/novo`.
2. Seleciona cliente e veículo.
3. Preenche descrição do problema, quilometragem e observações.
4. Sistema cria OS com status `Aberto`.
5. Equipe adiciona itens de mão de obra e peças.
6. Status vai evoluindo conforme execução.
7. Ao concluir, usuário finaliza a OS.
8. Sistema cria movimentação financeira automaticamente.

### Fluxos alternativos
- Se cliente ou veículo estiverem inativos: sistema impede a criação.
- Se OS não tiver itens ao finalizar: sistema bloqueia.
- Cancelamento: qualquer OS pode ser cancelada com justificativa.
- Geração de Pix: ao finalizar, pode gerar QR code Pix para pagamento.

### Integrações
- **Pix**: Geração de QR code para pagamento da OS via `PixService`.
- **Financeiro**: Criação automática de movimentação financeira ao finalizar.
- **Agendamento**: OS pode ser criada a partir de um agendamento aprovado.
- **Orçamento**: OS pode ser criada a partir de um orçamento aprovado.

### Dados utilizados
- `ClienteId`, `VeiculoId`, `DescricaoProblema`, `ServicosRealizados`
- `PecasUtilizadas`, `ValorMaoDeObra`, `ValorPecas`, `ValorTotal`
- `Status`, `DataEntrada`, `DataPrevista`, `DataConclusao`
- `Quilometragem`, `Observacoes`, `ObservacoesCliente`
- `ItemServico`: `Descricao`, `Quantidade`, `ValorUnitario`, `ValorTotal`, `Observacao`
- `ItemPeca`: `Descricao`, `Referencia`, `Quantidade`, `ValorUnitario`, `ValorTotal`, `Observacao`

### Observações técnicas
- `ValorTotal` é calculado pelo C# como propriedade computada: `ValorMaoDeObra + ValorPecas`.
- A propriedade computada `ValorTotal` é ignorada pelo Entity Framework (`Ignore()` no `AppDbContext`).

---

## Orçamentos

### Resumo
Módulo de orçamentos enviados a clientes antes da execução do serviço. Permite criar, editar, adicionar itens (serviços e peças), acompanhar status de aprovação e converter o orçamento aprovado em Ordem de Serviço.

### Onde fica
- Rota frontend: `/orcamentos`, `/orcamentos/novo`, `/orcamentos/:id`
- Página/componente: `src/app/pages/orcamentos/`
- Controller/backend: `OrcamentosController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/orcamentos` — lista (filtros: `clienteId`, `status`)
  - `GET /api/orcamentos/:id` — detalhe
  - `POST /api/orcamentos` — criar
  - `PUT /api/orcamentos/:id` — atualizar
  - `POST /api/orcamentos/:id/itens-servico` — adicionar item de serviço
  - `PUT /api/orcamentos/:id/itens-servico/:itemId` — atualizar item
  - `DELETE /api/orcamentos/:id/itens-servico/:itemId` — remover item
  - `POST /api/orcamentos/:id/itens-peca` — adicionar peça
  - `PUT /api/orcamentos/:id/itens-peca/:itemId` — atualizar peça
  - `DELETE /api/orcamentos/:id/itens-peca/:itemId` — remover peça
  - `POST /api/orcamentos/:id/converter-os` — converter em OS
- Tabelas relacionadas: `Orcamentos`, `ItensServicoOrcamento`, `ItensPecaOrcamento`, `Clientes`, `Veiculos`, `Servicos`

### Quem pode acessar
Qualquer usuário autenticado.

### Regras de negócio
- Orçamento criado com status `Rascunho (1)` por padrão.
- `Numero` do orçamento é gerado automaticamente pelo backend.
- `DataValidade` deve ser definida na criação.
- `ValorTotal = TotalServicos + TotalPecas - Desconto`.
- O método `RecalcularTotais()` na entidade recalcula os totais ao adicionar/remover itens.
- Status possíveis:
  - `Rascunho (1)` → `Enviado (2)` → `AguardandoAprovacao (3)` → `Aprovado (4)` ou `Reprovado (5)`
  - `Aprovado` → `ConvertidoEmOS (7)` (ao converter para OS)
  - Qualquer status → `Cancelado (8)`
  - `Vencido (6)`: quando a `DataValidade` passa sem aprovação
- Apenas orçamentos `Aprovado` podem ser convertidos em OS.
- Ao converter em OS: cria `Servico` com dados do orçamento e vincula `OrdemServicoId` no orçamento.
- Cliente e veículo podem ser informados como ID (cadastrado) ou dados avulsos (sem ID).
- `FormasPagamento` é um campo texto livre.

### Fluxo principal
1. Usuário acessa `/orcamentos/novo`.
2. Informa cliente, veículo e dados do orçamento.
3. Adiciona itens de serviço e peças.
4. Salva como `Rascunho`.
5. Envia ao cliente (muda status para `Enviado` ou `AguardandoAprovacao`).
6. Se aprovado: converte em OS via `POST /api/orcamentos/:id/converter-os`.

### Fluxos alternativos
- Orçamento reprovado: status `Reprovado`, sem criação de OS.
- Orçamento vencido: status `Vencido` quando passa da `DataValidade`.
- Filtro por status na listagem.

### Integrações
- **Serviços**: Conversão gera uma OS automaticamente.
- **Pix**: Possível geração de Pix para adiantamento do orçamento.

### Dados utilizados
- `Numero`, `DataCriacao`, `DataValidade`, `Status`
- `ClienteId?`, `NomeCliente`, `CpfCnpjCliente`, `TelefoneCliente`
- `VeiculoId?`, `Placa`, `MarcaVeiculo`, `ModeloVeiculo`, `AnoVeiculo?`
- `TotalServicos`, `TotalPecas`, `Desconto`, `ValorTotal`
- `FormasPagamento`, `ObservacaoCliente`, `ObservacaoInterna`
- `ItemServicoOrcamento`: `Descricao`, `Quantidade`, `ValorUnitario`, `ValorTotal`, `Observacao`
- `ItemPecaOrcamento`: `Descricao`, `Referencia`, `Quantidade`, `ValorUnitario`, `ValorTotal`, `Observacao`

---

## Agenda

### Resumo
Módulo de agenda e calendário com visualização de agendamentos por mês, semana e dia. Permite criar agendamentos internamente, aprovar, reagendar, cancelar e converter em OS.

### Onde fica
- Rota frontend: `/agenda`
- Página/componente: `src/app/pages/agenda/`
- Controller/backend: `AgendamentosController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/agendamentos` — lista (filtros: `status`, `data`, `dataInicio`, `dataFim`, `clienteNome`, `placa`, `tipoServico`)
  - `GET /api/agendamentos/:id` — detalhe
  - `POST /api/agendamentos` — criar agendamento interno
  - `PUT /api/agendamentos/:id` — editar agendamento
  - `POST /api/agendamentos/:id/aprovar` — aprovar agendamento
  - `POST /api/agendamentos/:id/cancelar` — cancelar agendamento
  - `POST /api/agendamentos/:id/reagendar` — reagendar
  - `POST /api/agendamentos/:id/criar-os` — criar OS a partir do agendamento
- Tabelas relacionadas: `Agendamentos`, `Clientes`, `Veiculos`, `Servicos`

### Quem pode acessar
Qualquer usuário autenticado. Ações de aprovação e criação de OS podem ser restritas por perfil.

### Regras de negócio
- Agendamento criado internamente recebe `CriadoInternamente = true` e status `Agendado (6)`.
- Agendamento criado pelo público recebe `CriadoInternamente = false` e status `Solicitado (1)`.
- Status e transições possíveis:
  - `Solicitado (1)` → `Aprovado (2)` ou `Cancelado (4)` ou `Reagendado (3)`
  - `Agendado (6)` → `Aprovado (2)` ou `Cancelado (4)` ou `Reagendado (3)`
  - `Aprovado (2)` → `Concluido (5)` (ao criar OS)
  - Qualquer status ativo → `Cancelado (4)`
- Não é possível aprovar um agendamento já `Cancelado` ou `Concluído`.
- Ao criar OS a partir de um agendamento: usa `CreateOSFromAgendamentoCommand`, status muda para `Concluido`.
- `HorarioDesejado` e `HorarioFim` definem o bloco de tempo no calendário.
- Filtros disponíveis na listagem: status, data, intervalo de datas, nome do cliente, placa e tipo de serviço.

### Fluxo principal
1. Usuário acessa `/agenda`.
2. Sistema exibe calendário com agendamentos do mês atual.
3. Usuário pode alternar entre visualizações (mês, semana, dia).
4. Ao clicar em um agendamento: modal de detalhes.
5. Ao aprovar: `POST /api/agendamentos/:id/aprovar` → status `Aprovado`.
6. Ao criar OS: `POST /api/agendamentos/:id/criar-os` → OS criada, agendamento `Concluído`.

### Fluxos alternativos
- Criar agendamento interno: `POST /api/agendamentos` com `criadoInternamente = true`.
- Reagendar: `POST /api/agendamentos/:id/reagendar` com nova data e horário.
- Cancelar: `POST /api/agendamentos/:id/cancelar` com motivo opcional.
- Filtros: busca por data, cliente ou placa.

### Integrações
- **WhatsApp**: Possível envio de confirmação via link `wa.me` após aprovação.
- **Serviços**: Criação de OS a partir do agendamento.

### Dados utilizados
- `Nome`, `CPF`, `Telefone`, `WhatsApp`
- `Placa`, `Marca`, `Modelo`
- `TipoServico`, `DescricaoProblema`
- `DataDesejada`, `HorarioDesejado`, `HorarioFim`
- `Status`, `Observacoes`
- `ClienteId?`, `VeiculoId?`, `ServicoId?`

### Observações técnicas
- O componente implementa calendário próprio (mês, semana, dia) sem biblioteca externa.
- A agenda aceita filtros combinados na query string.

---

## Financeiro

### Resumo
Módulo de controle financeiro da oficina. Registra entradas e saídas de dinheiro, exibe saldo mensal e permite geração de QR code Pix para recebimento.

### Onde fica
- Rota frontend: `/financeiro`
- Página/componente: `src/app/pages/financeiro/`
- Controller/backend: `MovimentacoesFinanceirasController`
- Service: `ApiService`, `PixService`
- Endpoints/API:
  - `GET /api/movimentacoesfinanceiras` — lista movimentações
  - `GET /api/movimentacoesfinanceiras/saldo` — saldo do mês corrente
  - `POST /api/movimentacoesfinanceiras` — criar movimentação
  - `PUT /api/movimentacoesfinanceiras/:id` — atualizar movimentação
  - `DELETE /api/movimentacoesfinanceiras/:id` — excluir movimentação
  - `POST /api/pix/gerar` — gerar QR code Pix
- Tabelas relacionadas: `MovimentacoesFinanceiras`, `Servicos`

### Quem pode acessar
Usuários autenticados. Recomendado perfil `Financeiro` ou `Administrador`.

### Regras de negócio
- Tipos de movimentação: `Entrada (1)` e `Saída (2)`.
- Categorias de entrada: `Servico (1)`, `Pecas (2)`, `Adiantamento (3)`, `OutrosRecebimentos (4)`.
- Categorias de saída: `CompraPecas (5)`, `Ferramentas (6)`, `Aluguel (7)`, `Energia (8)`, `Agua (9)`, `Salarios (10)`, `OutrasDespesas (11)`.
- Ao finalizar uma OS com `GerarMovimentacaoFinanceira = true`, o sistema cria automaticamente uma movimentação de `Entrada` na categoria `Servico`.
- `Saldo = TotalEntradas - TotalSaidas` calculado para o mês corrente.
- Movimentação pode estar vinculada a uma OS (`ServicoId` opcional).
- `Data` da movimentação é definida pelo usuário (não é automática).

### Fluxo principal
1. Usuário acessa `/financeiro`.
2. Sistema carrega todas as movimentações e o saldo do mês corrente.
3. Usuário registra nova movimentação manualmente.
4. Para recebimento via Pix: clica em "Gerar Pix", preenche valor e descrição, sistema exibe QR code.

### Fluxos alternativos
- Movimentação automática criada ao finalizar OS.
- Edição ou exclusão de movimentação manual.
- Geração de Pix com dados do cliente para compartilhamento via WhatsApp.

### Integrações
- **Pix**: Geração de QR code Pix para recebimento. O `PixService` chama `POST /api/pix/gerar` e retorna `pixCopiaECola`, `txid`, `valor`, `descricao`.
- **WhatsApp**: Compartilhamento do link Pix com o cliente.
- **Serviços**: Movimentações vinculadas automaticamente às OS finalizadas.

### Dados utilizados
- `Tipo` (Entrada/Saída), `Data`, `Descricao`, `Categoria`, `Valor`, `Observacoes`
- `ServicoId?` (vínculo com OS)

### Observações técnicas
- Modal de Pix (`PixModal`) é um componente compartilhado usado também em outros módulos.
- `PixSettings` no backend contém configurações da chave Pix (configuradas via `appsettings`).

### Filtros disponíveis
- **De / Até**: filtro por período (`dataInicial` e `dataFinal`) enviado ao backend.
- **Categoria**: filtro por categoria da movimentação (entrada ou saída).
- **Tipo**: filtro por tipo (`Entrada` ou `Saída`).
- Todos os filtros são enviados juntos ao backend via query string ao clicar em "Filtrar".
- O botão "Limpar" reseta todos os filtros e recarrega sem filtros.
- Os cards de saldo (Entradas, Saídas, Saldo) também refletem os filtros aplicados.

### Observações sobre limitações atuais
- Não há relatórios ou exportação. O único indicador financeiro disponível são os cards de saldo filtrado.

---

## Manutenções Periódicas

### Resumo
Módulo de controle de manutenções preventivas dos veículos. Registra as últimas manutenções realizadas, calcula a próxima data/quilometragem prevista e emite alertas quando vencidas ou próximas do vencimento.

### Onde fica
- Rota frontend: `/manutencoes`
- Página/componente: `src/app/pages/manutencoes/`
- Controller/backend: `ManutencoesPeriodicasController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/manutencoesperiodicas` — lista todas
  - `GET /api/manutencoesperiodicas/:id` — detalhe
  - `GET /api/manutencoesperiodicas/alertas` — alertas de vencimento
  - `POST /api/manutencoesperiodicas` — criar
  - `PUT /api/manutencoesperiodicas/:id` — atualizar
  - `DELETE /api/manutencoesperiodicas/:id` — excluir
- Tabelas relacionadas: `ManutencoesPeriodicas`, `Clientes`, `Veiculos`, `Servicos`

### Quem pode acessar
Qualquer usuário autenticado.

### Regras de negócio
- Cada manutenção está vinculada a um veículo (`VeiculoId`) e a um cliente (`ClienteId`).
- `PeriodicidadeDias` define o intervalo em dias para a próxima manutenção.
- `IntervaloKm` define o intervalo em quilômetros (opcional, complementar ao prazo).
- `DataPrevistaProximaManutencao` é calculada: `DataUltimaManutencao + PeriodicidadeDias`.
- `QuilometragemProximaManutencao` é calculada: `QuilometragemUltimaManutencao + IntervaloKm`.
- Status possíveis: `EmDia (1)`, `ProximaVencimento (2)`, `Vencida (3)`, `Realizada (4)`, `Cancelada (5)`.
- `KmAvisoAntecipado` define margem de KM para alertar antes de atingir o limite.
- O endpoint `/alertas` retorna as manutenções `Vencidas` e `ProximaVencimento` para exibição no Dashboard.
- A manutenção pode ser opcionalmente vinculada a uma OS (`ServicoId?`).

### Fluxo principal
1. Usuário acessa `/manutencoes`.
2. Sistema lista todas as manutenções registradas.
3. Usuário cria nova manutenção para um veículo.
4. Preenche tipo de manutenção, data da última, periodicidade.
5. Sistema calcula e salva a data/KM prevista da próxima manutenção.
6. Quando a data ou KM se aproximam: status muda para `ProximaVencimento`.
7. Quando passa: status muda para `Vencida`.
8. Dashboard exibe alertas com botão de WhatsApp.

### Fluxos alternativos
- Manutenção realizada: status muda para `Realizada`, nova manutenção pode ser criada.
- Cancelamento de manutenção: status `Cancelada`.
- Alerta no Dashboard: link WhatsApp para notificar o cliente.

### Integrações
- **WhatsApp**: Alertas de manutenção vencida/próxima com link `wa.me` para o cliente.
- **Serviços**: Manutenção pode ser vinculada a uma OS executada.

### Dados utilizados
- `ClienteId`, `VeiculoId`, `ServicoId?`
- `TipoManutencao`, `Descricao`
- `DataUltimaManutencao`, `QuilometragemUltimaManutencao?`
- `PeriodicidadeDias`, `IntervaloKm?`, `KmAvisoAntecipado?`
- `DataPrevistaProximaManutencao`, `QuilometragemProximaManutencao?`
- `Status`, `MotivoStatus`, `Observacoes`

---

## Configurações da Empresa

### Resumo
Tela de configuração dos dados e identidade visual da oficina: nome, logo, cores, dados de contato e horário de funcionamento. As configurações são aplicadas dinamicamente em todo o sistema.

### Onde fica
- Rota frontend: `/configuracoes/empresa`
- Página/componente: `src/app/pages/configuracoes/`
- Controller/backend: `EmpresaController`
- Service: `EmpresaConfigService`, `ApiService`
- Endpoints/API:
  - `GET /api/empresa/configuracao` — carregar configurações
  - `POST /api/empresa/configuracao` — salvar configurações (cria ou atualiza)
- Tabelas relacionadas: `EmpresaConfiguracoes`

### Quem pode acessar
Usuários autenticados. Recomendado perfil `Administrador`.

### Regras de negócio
- Apenas um registro de configuração existe por vez na tabela `EmpresaConfiguracoes`.
- `POST /api/empresa/configuracao` cria ou atualiza (upsert) o único registro.
- Valores padrão aplicados se configuração não estiver salva: `CorPrimaria = #0f766e`, `CorSecundaria = #000000`, `CorTexto = #ffffff`.
- As cores são aplicadas como CSS custom properties no elemento raiz (`document.documentElement`).
- Alterações nas cores e no logo refletem imediatamente em todo o frontend via `BehaviorSubject`.
- `UpdatedAt` é atualizado a cada salvamento.

### Fluxo principal
1. Usuário acessa `/configuracoes/empresa`.
2. Sistema carrega as configurações atuais via `GET /api/empresa/configuracao`.
3. Usuário edita os campos desejados.
4. Salva via `POST /api/empresa/configuracao`.
5. `EmpresaConfigService` aplica as novas CSS variables.
6. Interface atualiza visualmente em tempo real.

### Fluxos alternativos
- Se a API de configuração falhar: valores padrão são mantidos.
- Se nenhuma configuração existir: formulário exibe campos em branco com valores padrão.

### Integrações
Nenhuma integração externa.

### Dados utilizados
- `NomeEmpresa`, `NomeCurto`, `Slogan`
- `CorPrimaria`, `CorSecundaria`, `CorTexto`
- `LogoUrl`
- `Telefone`, `WhatsApp`, `Email`, `Endereco`
- `HorarioFuncionamento`

### Observações técnicas
- `EmpresaConfigService` usa `BehaviorSubject<EmpresaConfiguracao>` para reatividade global.
- Suporta SSR: aplica CSS variables somente no browser.

---

## Peças Base (Catálogo)

### Resumo
CRUD completo de peças padrão do catálogo da oficina. Permite ao administrador manter uma base de peças com nome, referência, categoria, unidade, valor padrão, descrição e observação padrão.

### Onde fica
- Rota frontend: `/pecas-base`
- Componente: `src/app/pages/pecas-base/`
- Controller/backend: `PecasBaseController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/pecas-base?busca=` — lista todas (com filtro opcional por nome)
  - `GET /api/pecas-base/search?busca=&limite=` — busca rápida para autocomplete (legado)
  - `GET /api/pecas-base/:id` — detalhe
  - `POST /api/pecas-base` — criar `[Authorize(Roles = Administrador)]`
  - `PUT /api/pecas-base/:id` — atualizar `[Authorize(Roles = Administrador)]`
  - `DELETE /api/pecas-base/:id` — excluir `[Authorize(Roles = Administrador)]`
- Tabelas relacionadas: `PecasBase`

### Quem pode acessar
Apenas perfil `Administrador`. A rota é protegida pelo `AdminGuard` no frontend e `[Authorize(Roles = Administrador)]` no backend. Leitura (`GET`) é permitida a qualquer usuário autenticado.

### Regras de negócio
- `Nome` é obrigatório e único.
- `ValorPadrao` pode ser `null`.
- Filtro de busca por nome na listagem (campo de pesquisa).
- Edição via modal inline na mesma tela.
- Exclusão com confirmação de diálogo.

### Fluxo principal
1. Administrador acessa `/pecas-base`.
2. Sistema carrega a lista de peças base via `GET /api/pecas-base`.
3. Administrador pode buscar por nome no campo de pesquisa.
4. Clicar em "Nova Peça" abre modal de criação.
5. Clicar em editar abre modal preenchido com dados da peça.
6. Clicar em excluir exibe confirmação e remove a peça.

### Dados utilizados
- `Nome` (obrigatório), `Referencia`, `Categoria`, `Unidade`, `ValorPadrao`
- `Descricao`, `ObservacaoPadrao`

---

## Tipos de Serviço (Catálogo)

### Resumo
CRUD completo de tipos de serviço padrão do catálogo da oficina. Permite padronizar os serviços oferecidos com nome, categoria, valor padrão, tempo estimado, descrição e observação padrão.

### Onde fica
- Rota frontend: `/tipos-servico`
- Componente: `src/app/pages/tipos-servico/`
- Controller/backend: `TiposServicoController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/tipos-servico?busca=` — lista todos (com filtro opcional)
  - `GET /api/tipos-servico/search?busca=&limite=` — busca rápida para autocomplete (legado)
  - `GET /api/tipos-servico/:id` — detalhe
  - `POST /api/tipos-servico` — criar `[Authorize(Roles = Administrador)]`
  - `PUT /api/tipos-servico/:id` — atualizar `[Authorize(Roles = Administrador)]`
  - `DELETE /api/tipos-servico/:id` — excluir `[Authorize(Roles = Administrador)]`
- Tabelas relacionadas: `TiposServico`

### Quem pode acessar
Apenas perfil `Administrador`. Leitura (`GET`) permitida a qualquer autenticado.

### Regras de negócio
- `Nome` é obrigatório e único.
- `ValorPadrao` e `TempoEstimado` podem ser `null`.
- Mesmo padrão de UX de Peças Base: modal inline, busca, exclusão com confirmação.

### Dados utilizados
- `Nome` (obrigatório), `Categoria`, `ValorPadrao`, `TempoEstimado`
- `Descricao`, `ObservacaoPadrao`

---

## Cadastro de Usuário (admin)

### Resumo
Tela para criar novas contas de acesso no sistema. Restrita a administradores e protegida pelo `AdminGuard`.

### Onde fica
- Rota frontend: `/cadastro`
- Página/componente: `src/app/pages/cadastro/`
- Controller/backend: `UsuariosController`
- Service: `ApiService`
- Endpoints/API: `POST /api/usuarios`
- Tabelas relacionadas: `Usuarios`

### Quem pode acessar
Apenas perfil `Administrador`. Rota protegida por `AdminGuard` (redireciona para `/login` se não autenticado, para `/dashboard` se autenticado sem permissão).

### Regras de negócio
- E-mail deve ser único — índice único na tabela `Usuarios`.
- A senha é armazenada como hash (`SenhaHash`) — nunca em texto simples.
- Perfis disponíveis: `Administrador (1)`, `Atendente (2)`, `Mecanico (3)`, `Financeiro (4)`.
- Novo usuário criado com `Ativo = true` por padrão.
- Após criar, redireciona para `/usuarios`.

### Fluxo principal
1. Administrador acessa `/cadastro` (ou clica em "Novo Usuário" na tela de usuários).
2. Preenche nome, e-mail, senha e perfil.
3. Sistema cria o usuário no banco via `POST /api/usuarios`.
4. Sistema redireciona para `/usuarios`.

### Fluxos alternativos
- Se o e-mail já estiver em uso: backend retorna erro, frontend exibe mensagem.
- Se campos obrigatórios estiverem vazios: validação impede envio.

### Dados utilizados
- `Nome`, `Email`, `Senha`, `Perfil`

---

## Gestão de Usuários

### Resumo
Tela de administração de usuários do sistema. Permite listar, editar, ativar/desativar e excluir usuários. Exclusivo para administradores.

### Onde fica
- Rota frontend: `/usuarios`
- Componente: `src/app/pages/usuarios/`
- Controller/backend: `UsuariosController`
- Service: `ApiService`
- Endpoints/API:
  - `GET /api/usuarios` — lista todos os usuários
  - `PUT /api/usuarios/:id` — atualizar usuário (nome, perfil, ativo, opcional: nova senha)
  - `DELETE /api/usuarios/:id` — excluir usuário
- Tabelas relacionadas: `Usuarios`

### Quem pode acessar
Apenas perfil `Administrador`. Rota protegida por `AdminGuard`.

### Regras de negócio
- O administrador logado não pode se excluir ou se desativar (ações bloqueadas na UI com badge "Você").
- Edição via modal inline com campos: nome, perfil, ativo/inativo e nova senha (opcional).
- Ao deixar "nova senha" em branco, a senha atual é mantida.
- Exclusão exige confirmação via diálogo.
- Ativar/desativar faz `PUT` com o campo `ativo` atualizado.
- Perfis exibidos com labels: Administrador, Atendente, Mecânico, Financeiro.

### Fluxo principal
1. Administrador acessa `/usuarios`.
2. Sistema carrega a lista de usuários.
3. Pode editar clicando no ícone de edição → modal abre com dados do usuário.
4. Pode ativar/desativar com o toggle ao lado do nome.
5. Pode excluir clicando no ícone de lixeira (com confirmação).
6. Botão "Novo Usuário" navega para `/cadastro`.

### Dados utilizados
- `Id`, `Nome`, `Email`, `Perfil`, `Ativo`, `UltimoLogin`
- `NovaSenha` (opcional na edição)

---

---

## Minha Privacidade (LGPD)

### Resumo
Página onde o usuário logado pode exercer seus direitos previstos na LGPD: solicitar acesso, correção, exclusão, portabilidade ou anonimização de seus dados pessoais. Também exibe o histórico de solicitações feitas.

### Onde fica
- Rota frontend: `/lgpd/solicitacao`
- Página/componente: `src/app/pages/lgpd/solicitacao-lgpd/`
- Controller/backend: `LgpdController`
- Service: `LgpdService`
- Endpoints/API:
  - `GET /api/lgpd/minhas-solicitacoes` — lista solicitações do usuário logado
  - `POST /api/lgpd/solicitacoes` — cria nova solicitação

### Quem pode acessar
Qualquer usuário autenticado. Protegido por `AuthGuard`.

### Regras de negócio
- O usuário pode abrir uma nova solicitação escolhendo o tipo (9 opções: Confirmação de tratamento, Acesso, Correção, Exclusão, Anonimização, Revogação de consentimento, Informações de compartilhamento, Portabilidade, Outro).
- Descrição obrigatória com mínimo de 20 e máximo de 2000 caracteres.
- O usuário vê o histórico de todas as solicitações que fez, com status e resposta da empresa.
- Status possíveis: `Aberta`, `Em Análise`, `Concluída`, `Recusada (com justificativa)`.
- O prazo legal para resposta é de 15 dias úteis (exibido na tela como informação).

### Dados utilizados
- `TipoSolicitacao`, `Descricao`
- `Status`, `Resposta`, `CriadoEm`, `ConcluidoEm`

---

## Painel LGPD (admin)

### Resumo
Painel exclusivo para administradores com todas as solicitações LGPD de todos os usuários. Permite responder e alterar o status de cada solicitação.

### Onde fica
- Rota frontend: `/lgpd/admin`
- Página/componente: `src/app/pages/lgpd/admin-lgpd/`
- Controller/backend: `LgpdController`
- Service: `LgpdService`
- Endpoints/API:
  - `GET /api/lgpd/solicitacoes` — lista todas as solicitações (admin)
  - `PUT /api/lgpd/solicitacoes/:id/responder` — responde e atualiza status

### Quem pode acessar
Apenas perfil `Administrador`. Protegido por `AdminGuard` no frontend e `[Authorize(Roles = Administrador)]` no backend.

### Regras de negócio
- Administrador pode responder solicitações com status `Aberta` ou `Em Análise`.
- Ao responder, o admin seleciona o novo status (Em análise, Concluída, Recusada) e digita o texto da resposta.
- Se o status for `Concluída` ou `Recusada`, o campo `ConcluidoEm` é preenchido automaticamente.

---

*Última atualização: 2026-05-15 (módulo LGPD completo: solicitação do titular, painel admin)*
*Arquivos de referência: `FrontendPWA/src/app/app.routes.ts`, `FrontendPWA/src/app/core/services/`, `FrontendPWA/src/app/pages/`, `BackendAPI/src/Apresentacao/Controllers/`, `BackendAPI/src/Dominio/Entities/`, `BackendAPI/src/Aplicacao/Commands/`*
