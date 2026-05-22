# Área Deslogada — AutoGestor Oficinas

> Funcionalidades acessíveis sem autenticação. Qualquer visitante pode utilizar estas telas sem precisar de login.

---

## Página Inicial (Home)

### Resumo
Página institucional pública da oficina. Apresenta informações da empresa, serviços oferecidos e um ponto de entrada para o cliente solicitar agendamento.

### Onde fica
- Rota frontend: `/` (raiz)
- Página/componente: `src/app/pages/home/`
- Controller/backend: `EmpresaController` (configuração visual)
- Service: `EmpresaConfigService`
- Endpoint/API: `GET /api/empresa/configuracao`
- Tabelas relacionadas: `EmpresaConfiguracoes`

### Quem pode acessar
Público — qualquer visitante sem necessidade de autenticação.

### Regras de negócio
- Se o usuário já estiver autenticado, o `PublicGuard` redireciona automaticamente para `/dashboard`.
- As configurações visuais (nome, cores, logo, telefone, slogan) são carregadas da tabela `EmpresaConfiguracoes` e aplicadas como variáveis CSS.
- Se a API falhar ao carregar configurações, o `EmpresaConfigService` aplica valores padrão (verde petróleo `#0f766e`, preto, branco).

### Fluxo principal
1. Visitante acessa a URL raiz do sistema.
2. `PublicGuard` verifica se o usuário está logado; se sim, redireciona para `/dashboard`.
3. O `EmpresaConfigService` carrega as configurações da empresa via `GET /api/empresa/configuracao`.
4. A página exibe identidade visual, dados de contato, botão de agendamento e botões de **Ajuda** e **Entrar** no header fixo.

### Fluxos alternativos
- Se o usuário já estiver autenticado: redirecionamento automático para `/dashboard`.
- Se a API de configuração falhar: exibe valores padrão da identidade visual.

### Integrações
- Configuração visual dinâmica aplicada via CSS custom properties.

### Dados utilizados
- `NomeEmpresa`, `NomeCurto`, `Slogan`
- `CorPrimaria`, `CorSecundaria`, `CorTexto`
- `LogoUrl`
- `Telefone`, `WhatsApp`, `Email`, `Endereco`
- `HorarioFuncionamento`

### Observações técnicas
- Usa `EmpresaConfigService` com `BehaviorSubject` para reatividade.
- Aplica CSS variables dinamicamente no `document.documentElement`.
- Suporta SSR (verifica `isPlatformBrowser` antes de acessar `localStorage` e DOM).

### Pontos para validação
- Confirmar se a home exibe serviços/portfólio além dos dados de contato.

---

## Central de Ajuda (Área Pública)

### Resumo
Página de ajuda acessível sem login, com explicações sobre todas as funcionalidades da área deslogada. Acessível pelo botão "Ajuda" no header fixo da home.

### Onde fica
- Rota frontend: `/ajuda`
- Página/componente: `src/app/pages/ajuda/`
- Sem backend (conteúdo estático)
- Conteúdo: `src/app/core/help/area-deslogada-help.ts`

### Quem pode acessar
Público — qualquer visitante sem autenticação.

### Como acessar
- Botão "Ajuda" no header fixo da Home (ícone de interrogação `?`).
- No mobile: exibe apenas o ícone; no desktop (≥1024px): exibe ícone + texto "Ajuda".

### Conteúdo disponível
- Página inicial, Login, Consulta de histórico, Pagamento PIX, Agendamento público.

---

## Login

### Resumo
Tela de autenticação do sistema. O usuário informa e-mail e senha para acessar a área logada.

### Onde fica
- Rota frontend: `/login`
- Página/componente: `src/app/pages/login/`
- Controller/backend: `AuthController`
- Service: `AuthService`
- Endpoint/API: `POST /api/auth/login`
- Tabelas relacionadas: `Usuarios`

### Quem pode acessar
Público — qualquer visitante sem autenticação. Se já estiver logado, o `PublicGuard` redireciona para `/dashboard`.

### Regras de negócio
- E-mail e senha são obrigatórios.
- O backend valida as credenciais e retorna um JWT com validade de 5 dias.
- O JWT é armazenado no `localStorage` do navegador.
- O token contém as informações do usuário: `id`, `nome`, `email`, `perfil`.
- Se as credenciais forem inválidas, o sistema exibe mensagem de erro sem revelar qual campo está incorreto.
- O campo `UltimoLogin` do usuário é atualizado no banco a cada autenticação bem-sucedida.
- Usuário com `Ativo = false` não consegue autenticar.
- Ao receber `401 Unauthorized` em qualquer chamada autenticada, o sistema executa logout automático e redireciona para `/login`.

### Fluxo principal
1. Usuário acessa `/login`.
2. `PublicGuard` verifica se já está logado; se sim, redireciona para `/dashboard`.
3. Usuário preenche e-mail e senha e clica em "Entrar".
4. Frontend chama `POST /api/auth/login` com as credenciais.
5. Backend valida e-mail, verifica senha (hash), confirma que o usuário está ativo.
6. Backend retorna JWT com dados do usuário.
7. Frontend armazena o token no `localStorage`.
8. Frontend redireciona para `/dashboard`.

### Fluxos alternativos
- Se e-mail ou senha forem inválidos: backend retorna `401`, frontend exibe mensagem de erro e para o loading.
- Se o usuário estiver inativo: backend retorna `401`.
- Se o token expirar durante uso: `AuthInterceptor` detecta `401` e executa logout automático.

### Integrações
Nenhuma integração externa. Autenticação interna com JWT.

### Dados utilizados
- `Email`
- `Senha` (não armazenada — apenas verificada via hash)
- `Token` (JWT retornado pelo backend)
- `Perfil` (extraído do JWT: Administrador, Atendente, Mecânico, Financeiro)

### Observações técnicas
- `AuthService` decodifica o payload do JWT manualmente (sem biblioteca).
- `AuthInterceptor` adiciona o token `Bearer` automaticamente em todas as requisições autenticadas.
- `AuthInterceptor` intercepta respostas `401` e executa logout automático.
- Suporta SSR (`isPlatformBrowser` para acesso ao `localStorage`).

### Pontos para validação
- Confirmar se há bloqueio por tentativas de login excessivas.

### Link de recuperação
A tela de login exibe o link "Esqueci minha senha" abaixo do botão Entrar, que direciona para `/recuperar-senha`.

---

## Solicitação de Agendamento (Consulta Pública)

### Resumo
Fluxo público que permite ao cliente da oficina solicitar um agendamento de serviço sem precisar de login. O cliente informa seus dados pessoais, dados do veículo e o tipo de serviço desejado.

### Onde fica
- Rota frontend: `/` (não tem rota própria — é um modal aberto a partir da Home)
- Página/componente: `src/app/pages/home/` (modal de agendamento embutido na home)
- Controller/backend: `ConsultaPublicaController`
- Service: `ApiService` (métodos `getClientePublico`, `getVeiculoPublico`, `criarAgendamento`)
- Endpoints/API:
  - `GET /api/consulta-publica/cliente?cpf={cpf}` — busca cliente por CPF (sem JWT)
  - `GET /api/consulta-publica/veiculo?placa={placa}` — busca veículo por placa (sem JWT)
  - `POST /api/consulta-publica/agendamentos` — cria agendamento (sem JWT)
- Tabelas relacionadas: `Agendamentos`, `Clientes`, `Veiculos`

### Quem pode acessar
Público — qualquer visitante sem autenticação.

### Regras de negócio
- O agendamento criado pelo público recebe status `Solicitado` automaticamente.
- O sistema tenta localizar o cliente pelo CPF informado (normalizado — remove pontos e traços).
- O sistema tenta localizar o veículo pela placa informada (normalizada para maiúsculas).
- Se cliente ou veículo não forem encontrados, os campos `ClienteId` e `VeiculoId` ficam nulos no agendamento.
- `CriadoInternamente = false` para agendamentos feitos pelo público.
- Campos obrigatórios: `Nome`, `CPF`, `Telefone`, `Placa`, `Marca`, `Modelo`, `TipoServico`, `DescricaoProblema`, `DataDesejada`, `HorarioDesejado`.
- A data desejada não pode ser no passado.

### Fluxo principal
1. Visitante acessa a home e clica em "Agendar".
2. Modal de agendamento é aberto na mesma página.
3. Visitante informa CPF — sistema busca cliente por CPF via `GET /api/consulta-publica/cliente`.
4. Se cliente encontrado, pré-preenche nome e telefone.
5. Visitante informa placa — sistema busca veículo por placa via `GET /api/consulta-publica/veiculo`.
6. Se veículo encontrado, pré-preenche marca e modelo.
7. Visitante preenche tipo de serviço, descrição do problema, data e horário desejados.
8. Sistema envia `POST /api/consulta-publica/agendamentos`.
9. Agendamento criado com status `Solicitado`.
10. Sistema exibe confirmação para o visitante.

### Fluxos alternativos
- Se o CPF não for encontrado: formulário fica em branco, visitante preenche manualmente.
- Se a placa não for encontrada: visitante preenche marca e modelo manualmente.
- Se a data desejada for inválida: sistema exibe mensagem de erro.
- Se campos obrigatórios estiverem vazios: validação impede envio.

### Integrações
- **WhatsApp**: Após criação do agendamento, pode haver integração via link `wa.me` para confirmação.

### Dados utilizados
- `Nome`, `CPF`, `Telefone`, `WhatsApp`
- `Placa`, `Marca`, `Modelo`
- `TipoServico`, `DescricaoProblema`
- `DataDesejada`, `HorarioDesejado`, `HorarioFim`
- `Observacoes`

### Observações técnicas
- Endpoints sob `/api/consulta-publica/` não possuem `[Authorize]` no controller.
- O handler `CreateAgendamentoCommandHandler` normaliza CPF (remove `.` e `-`) e placa (maiúsculas) antes de buscar.
- `CriadoInternamente = false` distingue agendamentos públicos de agendamentos criados pela equipe interna.

### Pontos para validação
- Confirmar se há mensagem de confirmação exibida no modal após o envio ou se o modal fecha sem feedback.
- Confirmar se o `HorarioFim` é calculado automaticamente ou preenchido pelo visitante.

---

## Recuperação de Senha

### Resumo
Fluxo de recuperação de senha para usuários que esqueceram as credenciais. O usuário informa o e-mail, recebe um link de redefinição (por enquanto apenas registrado em log) e usa o link para definir uma nova senha.

### Onde fica
- Rota frontend: `/recuperar-senha` (solicitar link) e `/redefinir-senha?token=...` (definir nova senha)
- Componentes: `src/app/pages/recuperar-senha/` e `src/app/pages/redefinir-senha/`
- Controller/backend: `AuthController`
- Endpoints/API:
  - `POST /api/auth/recuperar-senha` — solicita e-mail para envio do link
  - `GET /api/auth/validar-token-recuperacao?token=` — verifica se o token é válido e não expirou
  - `POST /api/auth/redefinir-senha` — define a nova senha usando o token
- Tabelas relacionadas: `Usuarios`, `RecuperacoesSenha`

### Quem pode acessar
Público — não requer autenticação.

### Regras de negócio
- O endpoint `POST /api/auth/recuperar-senha` sempre responde com sucesso, mesmo que o e-mail não esteja cadastrado (evita enumeração de e-mails).
- Um token aleatório de 48 bytes é gerado e armazenado como hash SHA-256 na tabela `RecuperacoesSenha`.
- O token tem validade de **1 hora** a partir da criação (`DataExpiracao`).
- Ao solicitar novo link, todos os tokens anteriores do usuário são invalidados.
- O token pode ser usado apenas uma vez (`Utilizado = true` após uso).
- A nova senha deve ter pelo menos 6 caracteres.
- Confirmação de senha obrigatória na tela de redefinição.
- Após redefinição bem-sucedida, o frontend redireciona automaticamente para `/login` após 3 segundos.
- **Envio de e-mail não implementado**: o token é apenas registrado em log (`ILogger.LogInformation`).

### Fluxo principal
1. Usuário acessa `/login` e clica em "Esqueci minha senha".
2. Redireciona para `/recuperar-senha`.
3. Usuário informa seu e-mail e clica em "Enviar Instruções".
4. Frontend chama `POST /api/auth/recuperar-senha` com o e-mail.
5. Backend gera token, armazena hash e registra em log.
6. Frontend exibe mensagem de sucesso independente do resultado.
7. Usuário acessa o link com o token (ex.: `/redefinir-senha?token=...`).
8. Frontend chama `GET /api/auth/validar-token-recuperacao?token=` para verificar validade.
9. Se válido: exibe formulário de nova senha.
10. Usuário preenche e confirma nova senha e clica em "Redefinir Senha".
11. Frontend chama `POST /api/auth/redefinir-senha` com token e nova senha.
12. Backend valida token, atualiza senha como hash, marca token como utilizado.
13. Frontend exibe mensagem de sucesso e redireciona para `/login` em 3 segundos.

### Fluxos alternativos
- Token inválido ou expirado: tela exibe mensagem de erro com botão para solicitar novo link.
- Senhas não coincidem: validação no frontend impede envio.
- Token já utilizado: `GET /validar-token` retorna `{ valido: false }`, tela exibe erro.

### Integrações
- **E-mail**: Não integrado ainda. Token registrado em `ILogger.LogInformation` como placeholder.

### Dados utilizados
- `Email`, `Token` (raw — gerado no frontend via URL)
- `TokenHash` (SHA-256 — armazenado no banco)
- `DataExpiracao`, `Utilizado`, `UsuarioId`

### Observações técnicas
- `RecuperacaoSenha` é a entidade que armazena o histórico de tokens.
- Token bruto nunca é persistido — apenas o hash SHA-256.
- Migration `AddRecuperacaoSenha` cria a tabela `RecuperacoesSenha` com índice em `TokenHash`.

---

## Validação de Token (Auth)

### Resumo
Endpoint interno usado pelo frontend para validar se o token JWT ainda é válido ao recarregar a aplicação ou ao retornar após período de inatividade.

### Onde fica
- Rota frontend: Chamada internamente pelo `AuthService` na inicialização
- Controller/backend: `AuthController`
- Endpoints/API:
  - `POST /api/auth/validate` — valida token e retorna dados do usuário
  - `POST /api/auth/refresh` — renova token válido

### Quem pode acessar
Não exige autenticação JWT, mas exige que o token seja enviado no corpo da requisição.

### Regras de negócio
- `/validate` verifica se o token é válido, não expirado e pertence a um usuário ativo.
- `/refresh` gera um novo token a partir de um token válido (antes do vencimento).
- Se o token for inválido ou expirado, retorna erro e o frontend executa logout.

### Pontos para validação
- Confirmar se o frontend usa `/refresh` automaticamente ou apenas `/validate`.

---

---

## Política de Privacidade

### Resumo
Página pública com o texto completo da Política de Privacidade da empresa (versão 1.0), conforme exigências da LGPD (Lei nº 13.709/2018).

### Onde fica
- Rota frontend: `/politica-privacidade`
- Página/componente: `src/app/pages/politica-privacidade/`
- Sem backend (conteúdo estático)

### Quem pode acessar
Público — qualquer visitante sem autenticação.

### Conteúdo
- Responsável pelo tratamento, bases legais, dados coletados, finalidade, retenção, direitos do titular, segurança, cookies, alterações na política, contato e DPO.

---

## Termos de Uso

### Resumo
Página pública com o texto completo dos Termos de Uso do sistema (versão 1.0).

### Onde fica
- Rota frontend: `/termos-de-uso`
- Página/componente: `src/app/pages/termos-de-uso/`
- Sem backend (conteúdo estático)

### Quem pode acessar
Público — qualquer visitante sem autenticação.

---

## Preferências de Cookies

### Resumo
Página pública de gestão de preferências de cookies. O usuário pode aceitar todos os cookies, apenas os essenciais, ou personalizar cada categoria individualmente.

### Onde fica
- Rota frontend: `/preferencias-privacidade`
- Página/componente: `src/app/pages/preferencias-privacidade/`
- Sem backend (salvo em `localStorage` sob a chave `cookie_preferences`)

### Quem pode acessar
Público — qualquer visitante sem autenticação.

### Regras de negócio
- Cookies essenciais: sempre ativos, não podem ser desativados.
- Cookies analíticos: opcionais, desativados por padrão.
- Ao salvar, as preferências são persistidas em `localStorage`.
- O banner de cookies (`CookieBannerComponent`) é exibido automaticamente ao usuário que ainda não registrou suas preferências.

---

*Última atualização: 2026-05-15 (botão de ajuda adicionado no header da home; seção Central de Ajuda documentada)*
*Arquivos de referência: `FrontendPWA/src/app/app.routes.ts`, `FrontendPWA/src/app/core/guards/`, `BackendAPI/src/Apresentacao/Controllers/AuthController.cs`, `BackendAPI/src/Apresentacao/Controllers/ConsultaPublicaController.cs`, `BackendAPI/src/Apresentacao/Controllers/LgpdController.cs`*
