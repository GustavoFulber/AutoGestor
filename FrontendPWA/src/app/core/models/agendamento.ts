export enum StatusAgendamento {
  Solicitado = 1,
  Aprovado = 2,
  Reagendado = 3,
  Cancelado = 4,
  Concluido = 5,
  Agendado = 6
}

export const STATUS_AGENDAMENTO_LABELS: Record<number, string> = {
  1: 'Solicitado',
  2: 'Confirmado',
  3: 'Reagendado',
  4: 'Cancelado',
  5: 'Concluído',
  6: 'Agendado'
};

export const STATUS_AGENDAMENTO_CLASS: Record<number, string> = {
  1: 'status-solicitado',
  2: 'status-confirmado',
  3: 'status-reagendado',
  4: 'status-cancelado',
  5: 'status-concluido',
  6: 'status-agendado'
};

export interface Agendamento {
  id: number;
  clienteId?: number;
  veiculoId?: number;
  servicoId?: number;
  nome: string;
  cpf: string;
  telefone: string;
  whatsApp: string;
  placa: string;
  marca: string;
  modelo: string;
  tipoServico: string;
  descricaoProblema: string;
  dataDesejada: string;
  horarioDesejado: string;
  horarioFim: string;
  status: StatusAgendamento;
  observacoes: string;
  createdAt: string;
  updatedAt?: string;
  cliente?: any;
  veiculo?: any;
  servico?: any;
}

export interface CreateAgendamentoPayload {
  nome: string;
  cpf: string;
  telefone: string;
  whatsApp: string;
  placa: string;
  marca: string;
  modelo: string;
  tipoServico: string;
  descricaoProblema: string;
  dataDesejada: string;
  horarioDesejado: string;
  horarioFim: string;
  observacoes: string;
  criadoInternamente: boolean;
}

export interface EditarAgendamentoPayload {
  nome: string;
  cpf: string;
  telefone: string;
  whatsApp: string;
  placa: string;
  marca: string;
  modelo: string;
  tipoServico: string;
  descricaoProblema: string;
  dataDesejada: string;
  horarioDesejado: string;
  horarioFim: string;
  observacoes: string;
  status?: StatusAgendamento;
}

export interface FiltrosAgendamento {
  status?: StatusAgendamento;
  data?: string;
  dataInicio?: string;
  dataFim?: string;
  clienteNome?: string;
  placa?: string;
  tipoServico?: string;
}
