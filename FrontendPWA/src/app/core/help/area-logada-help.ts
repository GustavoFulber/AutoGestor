import { ItemAjuda } from './ajuda.models';

export const AREA_LOGADA_HELP: ItemAjuda[] = [
  {
    id: 'dashboard',
    categoria: 'Início',
    titulo: 'Painel principal (Dashboard)',
    resumo: 'O painel principal é a primeira tela após o login. Exibe um resumo geral da oficina: quantidade de clientes, veículos, ordens de serviço por status, saldo financeiro do mês e alertas de manutenção.',
    ondeEncontrar: 'Automaticamente após o login, ou clicando em "Dashboard" no menu.',
    comoUsar: [
      'Acesse o sistema com seu e-mail e senha.',
      'O painel carrega automaticamente com os dados atualizados.',
      'Confira os cards de resumo: clientes, veículos, OS abertas, em andamento e finalizadas.',
      'Veja o resumo financeiro do mês: entradas, saídas e saldo.',
      'Acompanhe os alertas de manutenção vencida ou próxima do vencimento.',
      'Clique em um serviço recente para ver seus detalhes.',
      'Clique no ícone do WhatsApp nos alertas para notificar o cliente.'
    ],
    regrasImportantes: [
      'Os dados do painel são carregados automaticamente ao acessar a tela.',
      'O saldo exibido é do mês corrente.',
      'Os alertas de manutenção mostram apenas veículos com revisão vencida ou próxima do vencimento.',
      'Os serviços recentes mostram os últimos registros em aberto ou em andamento.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Os números do painel estão desatualizados. O que fazer?',
        resposta: 'Recarregue a página para buscar os dados mais recentes.'
      },
      {
        pergunta: 'O que significa o alerta de manutenção no painel?',
        resposta: 'São veículos cujo prazo de revisão preventiva já passou (vencida) ou está chegando (próxima). Você pode avisar o cliente clicando no ícone do WhatsApp.'
      }
    ],
    observacoes: [
      'O painel é um resumo — use os menus laterais para acessar os detalhes de cada módulo.'
    ]
  },

  {
    id: 'clientes',
    categoria: 'Cadastros',
    titulo: 'Clientes',
    resumo: 'Cadastro completo de clientes da oficina. Permite registrar, editar, consultar e desativar clientes. Cada cliente pode ter vários veículos e ordens de serviço vinculados.',
    ondeEncontrar: 'Menu "Clientes" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Clientes".',
      'A lista exibe todos os clientes cadastrados.',
      'Use o campo de busca para encontrar um cliente por nome, telefone, CPF ou WhatsApp.',
      'Clique em "Novo cliente" para cadastrar.',
      'Preencha os dados e clique em "Salvar".',
      'Para editar, clique no cliente desejado e depois em "Editar".',
      'Para desativar, use o botão de status na listagem.'
    ],
    regrasImportantes: [
      'CPF ou CNPJ deve ser único — não é possível cadastrar dois clientes com o mesmo documento.',
      'Clientes inativos não podem ter novas ordens de serviço abertas.',
      'Antes de excluir um cliente, verifique se há veículos ou serviços vinculados a ele.',
      'O campo "Nome" é obrigatório.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Não consigo salvar o cliente. O que pode estar errado?',
        resposta: 'Verifique se o CPF ou CNPJ já está cadastrado para outro cliente, ou se algum campo obrigatório está vazio.'
      },
      {
        pergunta: 'Posso reativar um cliente desativado?',
        resposta: 'Sim. Acesse o cliente e altere o status para "Ativo" novamente.'
      }
    ],
    observacoes: [
      'O campo de busca filtra em tempo real na lista exibida.',
      'Use o WhatsApp cadastrado para se comunicar diretamente com o cliente.'
    ]
  },

  {
    id: 'veiculos',
    categoria: 'Cadastros',
    titulo: 'Veículos',
    resumo: 'Cadastro dos veículos dos clientes. Cada veículo é vinculado a um cliente e pode ter ordens de serviço e revisões preventivas associadas.',
    ondeEncontrar: 'Menu "Veículos" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Veículos".',
      'Clique em "Novo veículo" para cadastrar.',
      'Selecione o cliente ao qual o veículo pertence.',
      'Informe a placa, marca, modelo, ano e cor.',
      'Informe a quilometragem atual.',
      'Clique em "Salvar".',
      'Para atualizar a quilometragem, acesse o veículo e edite o campo correspondente.'
    ],
    regrasImportantes: [
      'A placa deve ser única — não é possível cadastrar dois veículos com a mesma placa.',
      'O veículo precisa estar vinculado a um cliente ativo.',
      'Veículos inativos não podem ter novas ordens de serviço abertas.',
      'O veículo precisa pertencer ao mesmo cliente da ordem de serviço.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Não encontro o veículo pelo menu. Como busco?',
        resposta: 'Use o campo de busca na listagem de veículos. Você pode buscar pela placa, marca ou modelo.'
      },
      {
        pergunta: 'Posso transferir um veículo de um cliente para outro?',
        resposta: 'Edite o veículo e selecione o novo cliente. Atenção: ordens de serviço antigas permanecem vinculadas ao cliente original.'
      }
    ],
    observacoes: [
      'Mantenha a quilometragem atualizada para que os alertas de revisão sejam precisos.'
    ]
  },

  {
    id: 'servicos',
    categoria: 'Serviços',
    titulo: 'Ordens de Serviço',
    resumo: 'As Ordens de Serviço (OS) registram todo o trabalho realizado pela oficina em um veículo: diagnóstico, peças utilizadas, mão de obra, valores e histórico completo.',
    ondeEncontrar: 'Menu "Serviços" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Serviços".',
      'Clique em "Nova OS" para abrir uma ordem de serviço.',
      'Selecione o cliente e o veículo.',
      'Descreva o problema relatado pelo cliente.',
      'Informe a quilometragem de entrada.',
      'Adicione os itens de mão de obra e as peças utilizadas.',
      'Atualize o status conforme o andamento (Aberta → Em Andamento → Aguardando Peça → Finalizada).',
      'Ao concluir, clique em "Finalizar OS".',
      'O sistema registra automaticamente a movimentação financeira ao finalizar.'
    ],
    regrasImportantes: [
      'O cliente e o veículo precisam estar ativos para abrir uma OS.',
      'O veículo precisa pertencer ao cliente selecionado.',
      'Não é possível finalizar uma OS sem nenhum item registrado.',
      'Uma OS finalizada ou cancelada não pode ser alterada.',
      'O valor total é calculado automaticamente com base nos itens de mão de obra e peças.',
      'Ao finalizar, o sistema cria automaticamente uma entrada no controle financeiro.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Como altero o status de uma OS?',
        resposta: 'Acesse a OS e use os botões de status disponíveis conforme o andamento do serviço.'
      },
      {
        pergunta: 'Posso adicionar mais itens depois de criar a OS?',
        resposta: 'Sim, enquanto a OS não estiver finalizada ou cancelada, você pode adicionar, editar ou remover itens de mão de obra e peças.'
      },
      {
        pergunta: 'Como gero um Pix para o cliente pagar?',
        resposta: 'Dentro da OS, use o botão de pagamento Pix para gerar o QR code com o valor da OS.'
      },
      {
        pergunta: 'O que acontece ao finalizar a OS?',
        resposta: 'O sistema registra a data de conclusão e cria automaticamente uma entrada no módulo financeiro com o valor total da OS.'
      }
    ],
    observacoes: [
      'Use o campo "Observações do cliente" para registrar informações que o cliente deve ver.',
      'O campo "Data prevista" ajuda a organizar o prazo de entrega para o cliente.'
    ]
  },

  {
    id: 'orcamentos',
    categoria: 'Serviços',
    titulo: 'Orçamentos',
    resumo: 'O módulo de orçamentos permite criar uma proposta detalhada de serviços e peças para o cliente antes de abrir uma ordem de serviço. O orçamento aprovado pode ser convertido em OS com um clique.',
    ondeEncontrar: 'Menu "Orçamentos" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Orçamentos".',
      'Clique em "Novo orçamento".',
      'Informe os dados do cliente e do veículo.',
      'Defina a data de validade do orçamento.',
      'Adicione os serviços e peças com valores.',
      'Aplique desconto se necessário.',
      'Salve como "Rascunho" para ajustes posteriores.',
      'Quando pronto, envie ao cliente.',
      'Após aprovação do cliente, clique em "Converter em OS" para transformar em ordem de serviço.'
    ],
    regrasImportantes: [
      'O orçamento começa como "Rascunho" e precisa ser enviado para avaliação.',
      'Somente orçamentos com status "Aprovado" podem ser convertidos em OS.',
      'O valor total é calculado automaticamente: serviços + peças − desconto.',
      'Orçamentos vencem automaticamente após a data de validade informada.',
      'Um orçamento convertido em OS recebe o status "Convertido" e não pode ser alterado.'
    ],
    duvidasComuns: [
      {
        pergunta: 'O cliente aprovou o orçamento. O que faço?',
        resposta: 'Altere o status para "Aprovado" e clique em "Converter em OS". Uma ordem de serviço será criada automaticamente com os dados do orçamento.'
      },
      {
        pergunta: 'O cliente rejeitou o orçamento. Posso criar um novo?',
        resposta: 'Sim. Crie um novo orçamento com os ajustes necessários. O orçamento rejeitado fica arquivado no histórico.'
      },
      {
        pergunta: 'Posso alterar um orçamento após enviá-lo?',
        resposta: 'Sim, enquanto o status não for "Aprovado", "Convertido" ou "Cancelado", o orçamento pode ser editado.'
      }
    ],
    observacoes: [
      'Use o campo "Observação para o cliente" para informações visíveis no orçamento.',
      'Use "Observação interna" para anotações que somente a equipe verá.'
    ]
  },

  {
    id: 'agenda',
    categoria: 'Agenda',
    titulo: 'Agenda',
    resumo: 'A agenda exibe todos os agendamentos em um calendário. Permite visualizar por mês, semana ou dia, criar agendamentos internos, aprovar solicitações de clientes e converter agendamentos em ordens de serviço.',
    ondeEncontrar: 'Menu "Agenda" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Agenda".',
      'Navegue entre mês, semana e dia usando os botões de visualização.',
      'Clique em um agendamento no calendário para ver os detalhes.',
      'Para criar um agendamento interno, use o botão "Novo agendamento".',
      'Para aprovar uma solicitação de cliente, abra o agendamento e clique em "Aprovar".',
      'Quando o serviço for executado, clique em "Criar OS" para abrir uma ordem de serviço.'
    ],
    regrasImportantes: [
      'Agendamentos feitos por clientes chegam com status "Solicitado" e precisam ser aprovados pela equipe.',
      'Agendamentos criados internamente já entram com status "Agendado".',
      'Após aprovação, o status muda para "Aprovado".',
      'Ao criar a OS, o agendamento é marcado como "Concluído".',
      'Agendamentos cancelados ou concluídos não podem ser aprovados novamente.',
      'É possível reagendar um agendamento alterando a data e o horário.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Chegou uma solicitação de agendamento. Como aprovo?',
        resposta: 'Acesse a agenda, localize o agendamento com status "Solicitado", abra os detalhes e clique em "Aprovar".'
      },
      {
        pergunta: 'Como crio uma OS a partir de um agendamento?',
        resposta: 'Abra o agendamento aprovado e clique em "Criar OS". A ordem de serviço será criada com os dados do agendamento.'
      },
      {
        pergunta: 'Como reagendo um cliente?',
        resposta: 'Abra o agendamento, clique em "Reagendar" e informe a nova data e horário.'
      }
    ],
    observacoes: [
      'Os filtros de data, cliente, placa e tipo de serviço ajudam a localizar agendamentos específicos.',
      'O horário de início e fim do agendamento define o bloco no calendário.'
    ]
  },

  {
    id: 'financeiro',
    categoria: 'Financeiro',
    titulo: 'Financeiro',
    resumo: 'Registra todas as entradas e saídas financeiras da oficina. Permite visualizar o saldo do mês, lançar movimentações manuais e gerar cobranças via Pix.',
    ondeEncontrar: 'Menu "Financeiro" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Financeiro".',
      'Confira o resumo do mês: total de entradas, total de saídas e saldo.',
      'Para registrar uma movimentação manual, clique em "Nova movimentação".',
      'Selecione o tipo (Entrada ou Saída), informe a categoria, o valor, a data e a descrição.',
      'Clique em "Salvar".',
      'Para gerar um Pix de cobrança, clique em "Gerar Pix", informe o valor e a descrição.',
      'Compartilhe o QR code com o cliente para receber o pagamento.'
    ],
    regrasImportantes: [
      'O saldo exibido é sempre do mês corrente.',
      'Ao finalizar uma OS, o sistema registra automaticamente uma entrada no financeiro.',
      'Movimentações criadas manualmente precisam de data, valor, categoria e descrição.',
      'Entradas: serviço, peças, adiantamento, outros recebimentos.',
      'Saídas: compra de peças, ferramentas, aluguel, energia, água, salários, outras despesas.',
      'Não há filtros por período ou categoria — todas as movimentações são listadas.'
    ],
    duvidasComuns: [
      {
        pergunta: 'A OS foi finalizada mas não apareceu no financeiro. O que fazer?',
        resposta: 'Verifique se a opção de gerar movimentação financeira estava marcada ao finalizar a OS. Caso contrário, registre manualmente a entrada.'
      },
      {
        pergunta: 'Posso excluir uma movimentação lançada errada?',
        resposta: 'Sim. Localize a movimentação na lista e clique no botão de excluir. Confirme a ação.'
      },
      {
        pergunta: 'O saldo está negativo. O que significa?',
        resposta: 'As saídas do mês superaram as entradas. Verifique os lançamentos para identificar discrepâncias.'
      }
    ],
    observacoes: [
      'O resumo financeiro no painel principal também exibe o saldo do mês.',
      'O Pix gerado pelo sistema é para cobrança — o recebimento precisa ser confirmado no extrato bancário.'
    ]
  },

  {
    id: 'manutencoes',
    categoria: 'Revisões',
    titulo: 'Manutenções periódicas',
    resumo: 'Controla as revisões preventivas dos veículos. O sistema calcula automaticamente quando a próxima manutenção deve ser feita e emite alertas quando está próxima do vencimento ou já vencida.',
    ondeEncontrar: 'Menu "Manutenções" na barra de navegação.',
    comoUsar: [
      'Acesse o menu "Manutenções".',
      'Clique em "Nova manutenção" para registrar uma revisão de um veículo.',
      'Selecione o cliente e o veículo.',
      'Informe o tipo de manutenção (ex.: troca de óleo, filtro de ar).',
      'Informe a data da última manutenção realizada.',
      'Informe a periodicidade em dias (ex.: 180 para semestral).',
      'Se usar controle por quilometragem, informe o intervalo em km.',
      'O sistema calcula automaticamente a data prevista da próxima manutenção.',
      'Clique em "Salvar".'
    ],
    regrasImportantes: [
      'Cada manutenção é vinculada a um veículo específico.',
      'A data da próxima manutenção é calculada automaticamente com base na periodicidade.',
      'O status muda automaticamente para "Próxima do vencimento" quando a data se aproxima.',
      'O status muda para "Vencida" quando a data prevista passa sem registro de nova manutenção.',
      'Os alertas de manutenção aparecem no painel principal (Dashboard).',
      'Para registrar que a manutenção foi realizada, atualize o status para "Realizada" e crie um novo registro para o próximo ciclo.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Como notifico o cliente sobre uma revisão vencida?',
        resposta: 'No painel principal, localize o alerta do veículo e clique no ícone do WhatsApp. O sistema abrirá uma mensagem pré-formatada para o cliente.'
      },
      {
        pergunta: 'Posso controlar a revisão por quilometragem?',
        resposta: 'Sim. Ao criar ou editar uma manutenção, informe o intervalo em km. O sistema usará tanto a data quanto a quilometragem para calcular o vencimento.'
      },
      {
        pergunta: 'A manutenção foi realizada. O que devo fazer no sistema?',
        resposta: 'Atualize o status para "Realizada" e crie um novo registro de manutenção com a data atual como data da última manutenção realizada.'
      }
    ],
    observacoes: [
      'Mantenha a quilometragem dos veículos atualizada para que os alertas por km sejam precisos.',
      'O campo "Aviso antecipado em km" permite alertar antes de atingir o limite de quilometragem.'
    ]
  },

  {
    id: 'configuracoes-empresa',
    categoria: 'Configurações',
    titulo: 'Configurações da empresa',
    resumo: 'Permite personalizar as informações da oficina exibidas no sistema: nome, logo, cores, telefone, e-mail, endereço e horário de funcionamento. As alterações refletem imediatamente em todo o sistema.',
    ondeEncontrar: 'Menu de configurações, opção "Empresa". Ou acesse diretamente pelo caminho /configuracoes/empresa.',
    comoUsar: [
      'Acesse as configurações da empresa.',
      'Atualize os campos desejados: nome, slogan, contato, endereço, horário.',
      'Para alterar as cores do sistema, informe os códigos de cor nos campos correspondentes.',
      'Para alterar o logo, informe o endereço da imagem.',
      'Clique em "Salvar".',
      'As alterações são aplicadas imediatamente em todo o sistema.'
    ],
    regrasImportantes: [
      'Somente administradores devem alterar as configurações da empresa.',
      'As cores configuradas aqui afetam a aparência de todo o sistema.',
      'As informações de contato (telefone, WhatsApp, e-mail) aparecem na página inicial pública.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Alterei as cores e o sistema ficou difícil de ler. Como reverter?',
        resposta: 'Acesse as configurações novamente e restaure as cores padrão: verde petróleo (#0f766e), preto (#000000) e branco (#ffffff).'
      },
      {
        pergunta: 'As informações de contato que alterei já aparecem para os clientes?',
        resposta: 'Sim. As configurações são aplicadas imediatamente na página inicial pública.'
      }
    ],
    observacoes: [
      'Anote as configurações anteriores antes de fazer alterações visuais.'
    ]
  },

  {
    id: 'cadastro-usuario',
    categoria: 'Configurações',
    titulo: 'Cadastro de usuário',
    resumo: 'Permite criar novos acessos ao sistema para os colaboradores da oficina. Cada usuário recebe um perfil que define as funcionalidades que pode utilizar.',
    ondeEncontrar: 'Acesse o endereço /cadastro no sistema (uso exclusivo de administradores).',
    comoUsar: [
      'Acesse a tela de cadastro de usuário.',
      'Informe o nome completo do colaborador.',
      'Informe um e-mail válido — será o login de acesso.',
      'Defina uma senha inicial.',
      'Selecione o perfil do usuário.',
      'Clique em "Cadastrar".'
    ],
    regrasImportantes: [
      'Somente administradores devem criar novos usuários.',
      'O e-mail precisa ser único — não é possível cadastrar dois usuários com o mesmo e-mail.',
      'Perfis disponíveis: Administrador, Atendente, Mecânico, Financeiro.',
      'Não há recuperação automática de senha — o administrador deve redefinir manualmente em caso de esquecimento.',
      'Não há tela de listagem de usuários no sistema — gerencie com cuidado.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Qual perfil devo usar para cada colaborador?',
        resposta: 'Administrador: acesso total. Atendente: recepção e agendamentos. Mecânico: ordens de serviço. Financeiro: módulo financeiro.'
      },
      {
        pergunta: 'Um colaborador saiu da empresa. Como bloquear o acesso?',
        resposta: 'Entre em contato com o administrador do sistema para desativar o usuário diretamente no banco de dados, pois não há tela de gerenciamento de usuários no sistema.'
      }
    ],
    observacoes: [
      'Oriente os colaboradores a trocarem a senha inicial no primeiro acesso.',
      'Nunca compartilhe credenciais de acesso entre colaboradores.'
    ]
  }
];
