export enum TipoSolicitacaoLgpd {
  ConfirmacaoTratamento = 1,
  AcessoDados = 2,
  CorrecaoDados = 3,
  ExclusaoDados = 4,
  AnonimizacaoDados = 5,
  RevogacaoConsentimento = 6,
  InformacoesCompartilhamento = 7,
  Portabilidade = 8,
  Outro = 9
}

export enum StatusSolicitacaoLgpd {
  Aberta = 1,
  EmAnalise = 2,
  Concluida = 3,
  RecusadaJustificadamente = 4
}

export interface AceiteTermoStatus {
  aceitou: boolean;
  versaoPoliticaPrivacidadeAtual: string;
  versaoTermosUsoAtual: string;
  versaoPoliticaPrivacidadeAceita?: string;
  versaoTermosUsoAceita?: string;
  dataAceite?: string;
  precisaReaceitar: boolean;
}

export interface SolicitacaoLgpd {
  id: number;
  usuarioId: number;
  nomeUsuario?: string;
  tipoSolicitacao: string;
  tipoSolicitacaoValor: TipoSolicitacaoLgpd;
  descricao: string;
  status: string;
  statusValor: StatusSolicitacaoLgpd;
  resposta: string;
  criadoEm: string;
  atualizadoEm?: string;
  concluidoEm?: string;
}

export interface PreferenciasCookies {
  essenciais: boolean;
  analytics: boolean;
  marketing: boolean;
  dataAceite: string;
}

export const TIPOS_SOLICITACAO_LGPD = [
  { valor: TipoSolicitacaoLgpd.ConfirmacaoTratamento, label: 'Confirmação de tratamento dos meus dados' },
  { valor: TipoSolicitacaoLgpd.AcessoDados, label: 'Acesso aos meus dados' },
  { valor: TipoSolicitacaoLgpd.CorrecaoDados, label: 'Correção de dados incorretos' },
  { valor: TipoSolicitacaoLgpd.ExclusaoDados, label: 'Exclusão dos meus dados' },
  { valor: TipoSolicitacaoLgpd.AnonimizacaoDados, label: 'Anonimização dos meus dados' },
  { valor: TipoSolicitacaoLgpd.RevogacaoConsentimento, label: 'Revogação de consentimento' },
  { valor: TipoSolicitacaoLgpd.InformacoesCompartilhamento, label: 'Informações sobre compartilhamento' },
  { valor: TipoSolicitacaoLgpd.Portabilidade, label: 'Portabilidade dos meus dados' },
  { valor: TipoSolicitacaoLgpd.Outro, label: 'Outro' },
];
