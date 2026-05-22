export enum StatusServico {
  Aberto = 1,
  EmAndamento = 2,
  AguardandoPeca = 3,
  Finalizado = 4,
  Cancelado = 5
}

export interface ItemServico {
  id: number;
  servicoId: number;
  descricao: string;
  quantidade: number;
  valorUnitario: number;
  valorTotal: number;
  observacao?: string;
  createdAt: string;
}

export interface ItemPeca {
  id: number;
  servicoId: number;
  descricao: string;
  referencia?: string;
  quantidade: number;
  valorUnitario: number;
  valorTotal: number;
  observacao?: string;
  createdAt: string;
}

export interface Servico {
  id: number;
  clienteId: number;
  veiculoId: number;
  dataEntrada: string;
  dataPrevista?: string;
  dataConclusao?: string;
  descricaoProblema: string;
  servicosRealizados: string;
  pecasUtilizadas: string;
  quilometragem?: number;
  observacoesCliente: string;
  valorMaoDeObra: number;
  valorPecas: number;
  valorTotal: number;
  status: StatusServico;
  observacoes: string;
  createdAt: string;
  updatedAt?: string;
  cliente?: any;
  veiculo?: any;
  itensServico?: ItemServico[];
  itensPeca?: ItemPeca[];
  movimentacoesFinanceiras?: any[];
}
