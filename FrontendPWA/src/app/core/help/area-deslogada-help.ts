import { ItemAjuda } from './ajuda.models';

export const AREA_DESLOGADA_HELP: ItemAjuda[] = [
  {
    id: 'pagina-inicial',
    categoria: 'Navegação',
    titulo: 'Página inicial',
    resumo: 'A página inicial apresenta informações da oficina, como nome, contato, horário de funcionamento e serviços oferecidos. Por aqui você também pode consultar o histórico do seu veículo e solicitar um agendamento.',
    ondeEncontrar: 'Ao acessar o endereço principal do sistema no navegador.',
    comoUsar: [
      'Acesse o endereço do sistema no navegador.',
      'Confira os dados de contato e horário de funcionamento da oficina.',
      'Use o botão "Agendar" para solicitar um atendimento.',
      'Use os campos de consulta para verificar o histórico do seu veículo.'
    ],
    regrasImportantes: [
      'Não é necessário ter cadastro ou fazer login para acessar a página inicial.',
      'Se você já estiver conectado ao sistema, será redirecionado automaticamente para o painel principal.'
    ],
    observacoes: [
      'As informações exibidas (nome, telefone, horário) são configuradas pela própria oficina e podem ser atualizadas a qualquer momento.'
    ]
  },

  {
    id: 'login',
    categoria: 'Acesso',
    titulo: 'Entrar no sistema',
    resumo: 'A tela de login permite que os colaboradores da oficina acessem o sistema com e-mail e senha cadastrados.',
    ondeEncontrar: 'Clique em "Entrar" na página inicial ou acesse diretamente o endereço /login.',
    comoUsar: [
      'Informe seu e-mail cadastrado.',
      'Informe sua senha.',
      'Clique em "Entrar".',
      'Ao acessar com sucesso, você será redirecionado para o painel principal.'
    ],
    regrasImportantes: [
      'Somente usuários cadastrados pela oficina podem acessar o sistema.',
      'E-mail e senha são obrigatórios.',
      'Se os dados estiverem incorretos, o sistema exibe uma mensagem de erro.',
      'Usuários desativados não conseguem acessar o sistema.',
      'O acesso permanece ativo por 5 dias. Após esse período, é necessário fazer login novamente.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Esqueci minha senha. O que faço?',
        resposta: 'Entre em contato com o responsável pelo sistema na oficina para redefinir sua senha. Não há recuperação automática de senha no momento.'
      },
      {
        pergunta: 'Por que o sistema me desconectou automaticamente?',
        resposta: 'Por segurança, o sistema desconecta automaticamente quando detecta que o acesso não está mais autorizado, por exemplo, quando o token de acesso vence ou quando outro dispositivo encerrou a sessão.'
      },
      {
        pergunta: 'Posso acessar o sistema pelo celular?',
        resposta: 'Sim. O sistema funciona no navegador do celular normalmente.'
      }
    ],
    observacoes: [
      'Nunca compartilhe sua senha com outras pessoas.',
      'Ao terminar de usar o sistema, clique em "Sair" para encerrar sua sessão.'
    ]
  },

  {
    id: 'consulta-historico',
    categoria: 'Consultas',
    titulo: 'Consultar histórico do veículo',
    resumo: 'Na página inicial, qualquer cliente pode consultar o histórico de serviços do seu veículo informando o CPF ou a placa. Não é necessário cadastro ou login.',
    ondeEncontrar: 'Na página inicial do sistema, na seção de consulta logo abaixo do cabeçalho.',
    comoUsar: [
      'Acesse a página inicial do sistema.',
      'Escolha se deseja buscar por CPF ou por placa do veículo.',
      'Informe o CPF (somente números) ou a placa.',
      'O sistema exibirá os serviços, ordens de serviço e manutenções registradas.',
      'Clique em cada item para ver mais detalhes.'
    ],
    regrasImportantes: [
      'A consulta é pública — qualquer pessoa com o CPF ou a placa pode ver o histórico.',
      'Somente dados de veículos e clientes já cadastrados na oficina aparecem na consulta.',
      'Se não houver registros, o sistema informa que nenhum dado foi encontrado.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Busquei pela placa mas não apareceu nada. Por quê?',
        resposta: 'O veículo precisa estar cadastrado na oficina. Se for a primeira visita, os dados ainda não estão no sistema.'
      },
      {
        pergunta: 'Posso ver os valores dos serviços realizados?',
        resposta: 'Sim, desde que as informações tenham sido registradas pela equipe da oficina na ordem de serviço correspondente.'
      }
    ],
    observacoes: [
      'A consulta mostra apenas dados registrados pela equipe da oficina. Informações não cadastradas não aparecem.'
    ]
  },

  {
    id: 'pagamento-pix',
    categoria: 'Pagamento',
    titulo: 'Pagar com Pix',
    resumo: 'Na consulta de serviços da página inicial, é possível gerar um QR code Pix para pagar um serviço diretamente pelo celular ou aplicativo de banco.',
    ondeEncontrar: 'Na página inicial, dentro dos detalhes de uma ordem de serviço, no botão "Pagar com Pix".',
    comoUsar: [
      'Consulte seus serviços na página inicial usando CPF ou placa.',
      'Localize a ordem de serviço que deseja pagar.',
      'Clique no botão "Pagar com Pix".',
      'O sistema exibe o QR code e o código Pix Copia e Cola.',
      'Abra o aplicativo do seu banco, escaneie o QR code ou cole o código.',
      'Confirme o pagamento no aplicativo.'
    ],
    regrasImportantes: [
      'O Pix só está disponível para serviços que a oficina disponibilizou esta opção de pagamento.',
      'O valor exibido corresponde ao total da ordem de serviço.'
    ],
    duvidasComuns: [
      {
        pergunta: 'O botão "Pagar com Pix" não aparece. Por quê?',
        resposta: 'A opção Pix precisa estar habilitada pela oficina para aquele serviço específico.'
      },
      {
        pergunta: 'O QR code expirou. O que faço?',
        resposta: 'Feche o modal e clique novamente em "Pagar com Pix" para gerar um novo QR code.'
      }
    ],
    observacoes: [
      'Guarde o comprovante de pagamento do seu banco para confirmar a transação com a oficina.'
    ]
  },

  {
    id: 'agendamento-publico',
    categoria: 'Agendamento',
    titulo: 'Solicitar agendamento',
    resumo: 'Qualquer pessoa pode solicitar um agendamento de serviço diretamente pela página inicial, sem precisar de login. Basta preencher seus dados e os dados do veículo.',
    ondeEncontrar: 'Na página inicial, clique no botão "Agendar". Um formulário será aberto para você preencher.',
    comoUsar: [
      'Clique em "Agendar" na página inicial.',
      'Informe seu CPF — o sistema tentará encontrar seu cadastro automaticamente.',
      'Informe a placa do veículo — o sistema tentará identificar o veículo automaticamente.',
      'Preencha os dados que ainda estiverem em branco (nome, telefone, marca, modelo).',
      'Selecione o tipo de serviço desejado.',
      'Descreva o problema ou o que precisa ser feito.',
      'Escolha a data e o horário de preferência.',
      'Clique em "Enviar solicitação".'
    ],
    regrasImportantes: [
      'Todos os campos marcados como obrigatórios precisam ser preenchidos.',
      'Não é possível solicitar agendamento para datas passadas.',
      'Após o envio, a solicitação fica com status "Solicitado" até ser avaliada pela oficina.',
      'A confirmação final do agendamento depende da aprovação da equipe da oficina.',
      'Se o CPF não for encontrado no sistema, preencha os dados manualmente — o cadastro será criado pela equipe ao confirmar o agendamento.'
    ],
    duvidasComuns: [
      {
        pergunta: 'Enviei a solicitação. O que acontece agora?',
        resposta: 'A equipe da oficina vai analisar sua solicitação e entrar em contato para confirmar ou ajustar a data e o horário.'
      },
      {
        pergunta: 'Posso cancelar ou alterar meu agendamento?',
        resposta: 'Entre em contato diretamente com a oficina pelo telefone ou WhatsApp para solicitar a alteração ou cancelamento.'
      },
      {
        pergunta: 'O sistema encontrou meu CPF mas os dados estão desatualizados. O que faço?',
        resposta: 'Corrija os dados no formulário antes de enviar. A equipe da oficina pode atualizar seu cadastro ao confirmar o agendamento.'
      }
    ],
    observacoes: [
      'Informe um telefone ou WhatsApp para que a oficina possa confirmar seu agendamento.',
      'A solicitação não garante o horário — é necessário aguardar a confirmação da oficina.'
    ]
  }
];
