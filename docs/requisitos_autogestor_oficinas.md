Requisitos e Prompt de Implementação — Sistema AutoGestor Oficinas LTDA
1. Contexto do projeto
Desenvolver um sistema web para uma oficina mecânica chamada AutoGestor Oficinas LTDA.
O sistema deve ser simples, bonito, funcional e pensado para uso real no dia a dia da oficina. A aplicação precisa funcionar perfeitamente em smartphones, pois o uso principal poderá acontecer pelo celular.
A primeira versão deve focar em:
Login e controle de acesso;
Gestão de clientes;
Gestão de veículos;
Gestão de serviços / ordens de serviço;
Histórico de serviços;
Controle financeiro básico;
Dashboard mensal;
Controle de manutenções periódicas;
Alertas internos de manutenção;
Design mobile-first com identidade visual da oficina.
> Importante: **emissão de nota fiscal não faz parte do escopo inicial**.
---
2. Diretriz principal de produto
O sistema deve ser:
100% responsivo;
Mobile-first, ou seja, pensado primeiro para smartphone;
Simples de usar;
Visualmente bonito;
Rápido;
Organizado;
Fácil para pessoas não técnicas utilizarem;
Adequado à rotina de uma oficina mecânica.
A experiência no smartphone não pode ser apenas uma adaptação ruim da versão desktop. As telas devem ser desenhadas considerando o uso pelo celular desde o início.
---
3. Identidade visual
Requisitos
O sistema deve usar a identidade da oficina:
Nome: AutoGestor Oficinas LTDA
Cores principais:
Preto;
Verde petróleo;
Branco.
Regras de negócio e design
O nome da oficina deve aparecer na tela de login e no layout principal.
O visual deve transmitir ideia de oficina, manutenção automotiva, confiança e organização.
A interface deve ser moderna, limpa e objetiva.
Evitar telas poluídas.
Usar hierarquia visual clara: títulos, cards, botões, indicadores e alertas.
Botões principais devem usar destaque em verde petróleo.
Fundos escuros podem ser usados com contraste adequado.
Textos devem ser legíveis em telas pequenas.
A navegação mobile deve ser fácil, preferencialmente com menu inferior, drawer ou navegação simples.
---
4. Requisito obrigatório: compatibilidade com smartphone
Requisitos
O sistema deve ser totalmente compatível com smartphone.
A aplicação deve funcionar bem em:
Celulares pequenos;
Celulares médios;
Celulares grandes;
Tablets;
Desktop.
Regras de responsividade
O layout deve ser mobile-first.
Nenhuma tela pode quebrar em resoluções pequenas.
Tabelas grandes devem ser adaptadas para cards no mobile.
Botões devem ter tamanho adequado para toque.
Inputs devem ser fáceis de preencher pelo celular.
Modais devem ser evitados ou adaptados corretamente para telas pequenas.
Menus devem ser acessíveis no smartphone.
Cards e listas devem ser priorizados no mobile.
Telas de cadastro devem ter campos bem espaçados.
Dashboard deve exibir cards empilhados no mobile.
A aplicação não deve exigir zoom manual do usuário.
O usuário deve conseguir realizar todas as ações principais pelo celular.
Critérios de aceite
O sistema deve funcionar corretamente em largura de 360px.
O sistema deve funcionar corretamente em largura de 390px.
O sistema deve funcionar corretamente em largura de 430px.
O sistema deve funcionar corretamente em tablet.
O sistema deve funcionar corretamente em desktop.
Não deve existir rolagem horizontal indevida.
Todos os botões devem ser clicáveis facilmente pelo toque.
Todos os formulários devem ser utilizáveis no celular.
Listagens devem ser legíveis e fáceis de navegar no smartphone.
---
5. Login e autenticação
Requisitos
O sistema deve possuir:
Tela de login;
Autenticação de usuário;
Controle de sessão;
Logout;
Proteção de rotas/telas privadas.
Regras de negócio
Apenas usuários autenticados podem acessar o sistema.
Usuários não autenticados devem ser redirecionados para a tela de login.
O sistema deve armazenar a sessão de forma segura.
O usuário deve conseguir sair do sistema.
A tela de login deve conter o nome AutoGestor Oficinas LTDA.
A tela de login deve seguir o padrão visual preto, verde petróleo e branco.
Critérios de aceite
Ao acessar o sistema sem login, o usuário deve cair na tela de login.
Ao realizar login válido, o usuário deve ir para o dashboard.
Ao clicar em sair, a sessão deve ser encerrada.
Após logout, o usuário não pode acessar telas internas sem autenticar novamente.
---
6. Controle de usuários e permissões
Requisitos
O sistema deve possuir controle básico de usuários e permissões.
Perfis sugeridos:
Administrador;
Atendente;
Mecânico;
Financeiro.
Regras de negócio
O administrador pode acessar todas as funcionalidades.
O administrador pode cadastrar, editar e desativar usuários.
Usuários comuns devem acessar apenas funcionalidades permitidas ao seu perfil.
O controle de acesso deve ser aplicado nas telas e nas ações sensíveis.
Usuários desativados não podem acessar o sistema.
Permissões sugeridas
Administrador
Acessa tudo;
Gerencia usuários;
Visualiza dashboard;
Gerencia clientes;
Gerencia veículos;
Gerencia serviços;
Gerencia financeiro;
Gerencia manutenções.
Atendente
Gerencia clientes;
Gerencia veículos;
Cria e consulta serviços;
Consulta manutenções.
Mecânico
Consulta serviços;
Atualiza status de serviços;
Registra informações técnicas do serviço;
Consulta histórico do veículo.
Financeiro
Consulta dashboard financeiro;
Gerencia entradas;
Gerencia saídas;
Consulta relatórios financeiros.
Critérios de aceite
Usuário sem permissão não deve visualizar ações restritas.
Usuário sem permissão não deve conseguir acessar rota restrita diretamente pela URL.
Administrador deve conseguir gerenciar usuários.
Usuário desativado não deve conseguir logar.
---
7. Dashboard principal
Requisitos
O sistema deve possuir uma tela inicial com resumo da oficina.
O dashboard deve exibir:
Entradas do mês;
Saídas do mês;
Saldo do mês;
Quantidade de serviços em aberto;
Quantidade de serviços em andamento;
Quantidade de serviços finalizados no mês;
Próximas manutenções;
Manutenções vencidas;
Atalhos rápidos para ações principais.
Regras de negócio
O dashboard deve considerar o mês atual como padrão.
Entrada representa valor recebido ou previsto de serviços.
Saída representa despesa cadastrada.
Saldo = entradas - saídas.
Manutenções vencidas devem ter destaque visual.
Manutenções próximas do vencimento devem aparecer como alerta.
O dashboard deve ser a principal tela de acompanhamento da oficina.
Critérios de aceite
Ao entrar no sistema, o usuário deve visualizar o dashboard.
O dashboard deve funcionar bem no smartphone.
Os cards devem se adaptar à largura da tela.
Indicadores financeiros devem apresentar valores em reais.
Alertas de manutenção devem ser fáceis de visualizar.
---
8. Cadastro de clientes
Requisitos
O sistema deve permitir cadastrar, editar, listar, buscar e desativar clientes.
Campos sugeridos:
Nome;
Telefone;
WhatsApp;
CPF/CNPJ;
Endereço;
Observações;
Status ativo/inativo.
Regras de negócio
Um cliente pode ter um ou mais veículos.
O cliente deve poder ser localizado por nome, telefone, WhatsApp ou CPF/CNPJ.
Clientes inativos não devem aparecer como opção principal em novos serviços, mas o histórico deve permanecer.
O WhatsApp será usado futuramente para contato automático.
Critérios de aceite
Deve ser possível cadastrar cliente pelo celular.
Deve ser possível buscar cliente rapidamente.
Deve ser possível editar dados do cliente.
Deve ser possível desativar cliente sem apagar seu histórico.
A tela deve ser responsiva e amigável no mobile.
---
9. Cadastro de veículos
Requisitos
O sistema deve permitir cadastrar, editar, listar, buscar e desativar veículos.
Campos sugeridos:
Cliente vinculado;
Placa;
Marca;
Modelo;
Ano;
Cor;
Quilometragem atual;
Observações;
Status ativo/inativo.
Regras de negócio
Um veículo deve pertencer a um cliente.
Um cliente pode possuir vários veículos.
A placa deve ser usada como identificação principal do veículo.
O histórico de serviços deve ficar vinculado ao veículo.
Veículos inativos não devem aparecer como opção principal em novos serviços, mas o histórico deve permanecer.
Critérios de aceite
Deve ser possível localizar veículo pela placa.
Deve ser possível visualizar o cliente dono do veículo.
Deve ser possível consultar o histórico do veículo.
A tela deve funcionar bem no celular.
No mobile, a listagem deve ser apresentada preferencialmente em cards.
---
10. Serviços / ordens de serviço
Requisitos
O sistema deve permitir criar, editar, listar, buscar e finalizar serviços.
Cada serviço deve estar vinculado a:
Cliente;
Veículo.
Campos sugeridos:
Cliente;
Veículo;
Data de entrada;
Data de conclusão;
Descrição do problema;
Serviços realizados;
Peças utilizadas;
Valor da mão de obra;
Valor das peças;
Valor total;
Status;
Observações.
Status sugeridos:
Aberto;
Em andamento;
Aguardando peça;
Finalizado;
Cancelado.
Regras de negócio
Não deve ser possível criar serviço sem cliente e veículo.
O valor total pode ser calculado por:
Valor da mão de obra + valor das peças.
Serviço finalizado deve entrar no histórico do veículo.
Serviço cancelado não deve ser considerado como entrada financeira realizada.
Serviço finalizado e pago pode gerar entrada financeira.
O sistema deve permitir acompanhar os serviços em aberto e em andamento.
O usuário deve conseguir atualizar o status do serviço.
Critérios de aceite
Deve ser possível abrir uma ordem de serviço pelo celular.
Deve ser possível alterar o status do serviço.
Deve ser possível finalizar o serviço.
Deve ser possível consultar serviços por cliente, veículo, placa, status e período.
A tela mobile deve evitar tabelas complexas e priorizar cards/listas.
---
11. Histórico do cliente e do veículo
Requisitos
O sistema deve manter histórico de serviços por cliente e por veículo.
Regras de negócio
Todo serviço finalizado deve aparecer no histórico.
O histórico deve mostrar:
Data;
Serviço realizado;
Valor;
Observações;
Quilometragem, se informada.
O histórico não deve ser apagado quando cliente ou veículo for desativado.
O histórico deve ajudar a oficina a entender o que já foi feito no veículo.
Critérios de aceite
Deve ser possível acessar o histórico a partir do cliente.
Deve ser possível acessar o histórico a partir do veículo.
O histórico deve ser legível no smartphone.
O histórico deve facilitar a tomada de decisão em novos atendimentos.
---
12. Controle financeiro básico
Requisitos
O sistema deve permitir controle simples de entradas e saídas.
Entradas sugeridas:
Pagamento de serviço;
Pagamento de peças;
Adiantamento;
Outros recebimentos.
Saídas sugeridas:
Compra de peças;
Ferramentas;
Aluguel;
Energia;
Água;
Salários;
Outras despesas.
Campos sugeridos:
Tipo: entrada ou saída;
Data;
Descrição;
Categoria;
Valor;
Observações;
Serviço vinculado, quando aplicável.
Regras de negócio
Toda movimentação deve ter data, descrição, tipo e valor.
Entradas aumentam o saldo.
Saídas reduzem o saldo.
Serviços pagos podem gerar entrada financeira.
O dashboard deve consolidar entradas e saídas do mês.
O sistema deve permitir consultar movimentações por período.
Critérios de aceite
Deve ser possível cadastrar entrada manual.
Deve ser possível cadastrar saída manual.
Deve ser possível consultar financeiro por mês.
O dashboard deve refletir os lançamentos financeiros.
Os valores devem ser apresentados em formato brasileiro de moeda.
---
13. Controle de manutenções periódicas
Requisitos
O sistema deve permitir controlar manutenções que precisam ser refeitas após um período ou quilometragem.
Exemplo:
A oficina realizou uma troca de óleo.
O usuário informa que a próxima troca deve acontecer em 6 meses.
O sistema calcula a próxima data.
Quando estiver próximo da data, o sistema avisa internamente.
Campos sugeridos:
Cliente;
Veículo;
Serviço relacionado;
Tipo de manutenção;
Data da última manutenção;
Quilometragem da última manutenção;
Periodicidade em dias/meses;
Quilometragem para próxima manutenção;
Data prevista da próxima manutenção;
Status;
Observações.
Status sugeridos:
Em dia;
Próxima do vencimento;
Vencida;
Realizada;
Cancelada.
Regras de negócio
A manutenção pode ser controlada por data.
A manutenção pode ser controlada por quilometragem.
A manutenção pode ser controlada por data e quilometragem ao mesmo tempo.
Ao registrar uma manutenção periódica, o sistema deve calcular a próxima previsão.
Quando a data prevista se aproximar, o sistema deve gerar alerta.
Quando a data prevista passar sem realização, o sistema deve marcar como vencida.
Quando uma manutenção for realizada novamente, o sistema pode gerar um novo ciclo.
O alerta inicial deve ser interno no sistema.
Envio automático por WhatsApp fica para versão futura.
Critérios de aceite
Deve ser possível criar manutenção periódica vinculada ao veículo.
Deve ser possível informar periodicidade, como 6 meses.
O sistema deve calcular a próxima data automaticamente.
O dashboard deve exibir manutenções próximas e vencidas.
Deve ser possível marcar manutenção como realizada.
A tela deve ser simples de usar no smartphone.
---
14. Alertas internos de manutenção
Requisitos
O sistema deve exibir alertas de:
Manutenções próximas do vencimento;
Manutenções vencidas.
Regras de negócio
O sistema deve considerar uma manutenção como próxima do vencimento quando faltar um prazo configurável.
Prazo sugerido: 7, 15 ou 30 dias antes da data prevista.
O sistema deve considerar uma manutenção vencida quando a data prevista passar e ela não estiver marcada como realizada.
O usuário deve conseguir visualizar o cliente, veículo e tipo de manutenção do alerta.
O sistema deve facilitar o contato manual com o cliente via WhatsApp.
Critérios de aceite
Alertas devem aparecer no dashboard.
Alertas devem ter destaque visual.
Alertas vencidos devem ser mais destacados que alertas próximos.
Deve existir uma tela ou seção para consultar todas as manutenções pendentes.
No mobile, os alertas devem aparecer em cards objetivos.
---
15. WhatsApp — melhoria futura
Requisitos futuros
Em uma versão futura, o sistema poderá enviar mensagens automáticas por WhatsApp.
Possíveis usos:
Lembrete de troca de óleo;
Lembrete de revisão;
Aviso de serviço pronto;
Confirmação de orçamento;
Mensagens de relacionamento com o cliente.
Regras de negócio futuras
Envio automático só deve ocorrer se o cliente tiver WhatsApp cadastrado.
O sistema deve permitir configurar envio manual ou automático.
O sistema deve registrar data e hora do envio.
O sistema deve registrar histórico das mensagens.
O envio automático não faz parte da primeira versão.
Orientação técnica
A estrutura do sistema deve ser feita de forma que permita adicionar integração com WhatsApp futuramente sem grande retrabalho.
---
16. Relatórios e consultas
Requisitos
O sistema deve permitir consultar dados principais com filtros.
Filtros sugeridos:
Cliente;
Veículo;
Placa;
Período;
Status do serviço;
Status da manutenção;
Tipo de movimentação financeira.
Regras de negócio
O usuário deve conseguir localizar rapidamente informações importantes.
A busca por placa deve ser simples e rápida.
Consultas devem funcionar bem no celular.
Filtros não podem ocupar espaço excessivo no mobile.
Critérios de aceite
Deve ser possível consultar serviços por período.
Deve ser possível consultar financeiro por período.
Deve ser possível consultar manutenções vencidas.
Deve ser possível buscar cliente por nome.
Deve ser possível buscar veículo por placa.
---
17. Requisitos não funcionais
Usabilidade
O sistema deve ser simples.
As mensagens de erro devem ser claras.
As ações principais devem estar visíveis.
O usuário não deve precisar de treinamento complexo para operar o sistema.
Performance
As telas devem carregar rapidamente.
As listagens devem ser otimizadas.
Evitar carregamento desnecessário de dados.
Segurança
Rotas privadas devem exigir autenticação.
Senhas devem ser armazenadas de forma segura.
Usuários sem permissão não podem executar ações restritas.
Sessões devem ser controladas corretamente.
Design
Layout consistente.
Componentes reutilizáveis.
Padrão visual bonito.
Cores preto, verde petróleo e branco.
Mobile-first obrigatório.
Manutenibilidade
Código organizado.
Separação clara de responsabilidades.
Evitar duplicação.
Seguir padrões já existentes no projeto.
Não adicionar bibliotecas desnecessárias.
---
18. Fora do escopo inicial
Não implementar na primeira versão:
Emissão de nota fiscal;
Integração fiscal;
Envio automático de WhatsApp;
Aplicativo mobile nativo;
Integrações externas complexas;
Controle contábil avançado;
Controle de estoque avançado;
Agendamento avançado;
Relatórios complexos em PDF.
---
19. Módulos da primeira versão
A primeira versão deve conter:
Login;
Controle de usuários;
Controle de permissões;
Dashboard;
Clientes;
Veículos;
Serviços / ordens de serviço;
Histórico de serviços;
Financeiro básico;
Manutenções periódicas;
Alertas internos;
Layout mobile-first com identidade AutoGestor Oficinas LTDA.
---
20. Checklist geral de aceite
A implementação só deve ser considerada concluída quando:
O sistema tiver tela de login funcional;
Existir controle de sessão;
Existir controle de acesso por perfil;
O dashboard estiver funcional;
Clientes puderem ser cadastrados, editados, listados e desativados;
Veículos puderem ser cadastrados, editados, listados e desativados;
Serviços puderem ser criados, editados, acompanhados e finalizados;
Histórico do veículo estiver funcionando;
Financeiro básico estiver funcionando;
Manutenções periódicas puderem ser cadastradas;
Alertas de manutenção próxima e vencida estiverem funcionando;
O sistema estiver 100% responsivo;
O sistema estiver utilizável em smartphone;
Não houver rolagem horizontal indevida;
O design seguir preto, verde petróleo e branco;
O nome AutoGestor Oficinas LTDA aparecer corretamente;
Nota fiscal não tiver sido implementada;
WhatsApp automático não tiver sido implementado, apenas preparado como melhoria futura;
O projeto compilar sem erros;
O fluxo principal puder ser testado de ponta a ponta.
