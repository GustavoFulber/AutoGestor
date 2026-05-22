export enum StatusOrcamento {
  Rascunho = 1,
  Enviado = 2,
  AguardandoAprovacao = 3,
  Aprovado = 4,
  Reprovado = 5,
  Vencido = 6,
  ConvertidoEmOS = 7,
  Cancelado = 8
}

export interface ItemServicoOrcamento {
  id: number;
  orcamentoId: number;
  descricao: string;
  quantidade: number;
  valorUnitario: number;
  valorTotal: number;
  observacao: string;
  createdAt: string;
}

export interface ItemPecaOrcamento {
  id: number;
  orcamentoId: number;
  descricao: string;
  referencia: string;
  quantidade: number;
  valorUnitario: number;
  valorTotal: number;
  observacao: string;
  createdAt: string;
}

export interface Orcamento {
  id: number;
  numero: string;
  dataCriacao: string;
  dataValidade: string;
  status: StatusOrcamento;

  clienteId?: number;
  nomeCliente: string;
  cpfCnpjCliente: string;
  telefoneCliente: string;

  veiculoId?: number;
  placa: string;
  marcaVeiculo: string;
  modeloVeiculo: string;
  anoVeiculo?: number;

  totalServicos: number;
  totalPecas: number;
  desconto: number;
  valorTotal: number;

  formasPagamento: string;
  observacaoCliente: string;
  observacaoInterna: string;

  ordemServicoId?: number;

  arquivado: boolean;

  createdAt: string;
  updatedAt?: string;

  cliente?: any;
  veiculo?: any;
  itensServico?: ItemServicoOrcamento[];
  itensPeca?: ItemPecaOrcamento[];
}

export const STATUS_ORCAMENTO_LABELS: Record<StatusOrcamento, string> = {
  [StatusOrcamento.Rascunho]: 'Rascunho',
  [StatusOrcamento.Enviado]: 'Enviado',
  [StatusOrcamento.AguardandoAprovacao]: 'Aguardando Aprovação',
  [StatusOrcamento.Aprovado]: 'Aprovado',
  [StatusOrcamento.Reprovado]: 'Reprovado',
  [StatusOrcamento.Vencido]: 'Vencido',
  [StatusOrcamento.ConvertidoEmOS]: 'Convertido em OS',
  [StatusOrcamento.Cancelado]: 'Cancelado',
};

export const STATUS_ORCAMENTO_CLASSES: Record<StatusOrcamento, string> = {
  [StatusOrcamento.Rascunho]: 'status-rascunho',
  [StatusOrcamento.Enviado]: 'status-enviado',
  [StatusOrcamento.AguardandoAprovacao]: 'status-aguardando',
  [StatusOrcamento.Aprovado]: 'status-aprovado',
  [StatusOrcamento.Reprovado]: 'status-reprovado',
  [StatusOrcamento.Vencido]: 'status-vencido',
  [StatusOrcamento.ConvertidoEmOS]: 'status-convertido',
  [StatusOrcamento.Cancelado]: 'status-cancelado',
};
