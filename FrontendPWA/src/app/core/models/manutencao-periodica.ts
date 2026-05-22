export enum StatusManutencao {
  EmDia = 1,
  ProximaVencimento = 2,
  Vencida = 3,
  Realizada = 4,
  Cancelada = 5
}

export const STATUS_MANUTENCAO_LABELS: Record<number, string> = {
  1: 'Em Dia',
  2: 'A Vencer',
  3: 'Vencida',
  4: 'Realizada',
  5: 'Cancelada'
};

export interface ManutencaoPeriodica {
  id: number;
  clienteId: number;
  veiculoId: number;
  servicoId?: number;
  tipoManutencao: string;
  descricao?: string;
  dataUltimaManutencao: string;
  quilometragemUltimaManutencao?: number;
  periodicidadeDias: number;
  intervaloKm?: number;
  kmAvisoAntecipado?: number;
  quilometragemProximaManutencao?: number;
  dataPrevistaProximaManutencao: string;
  status: StatusManutencao;
  motivoStatus?: string;
  observacoes: string;
  createdAt: string;
  updatedAt?: string;
  cliente?: { id: number; nome: string; whatsApp?: string; telefone?: string };
  veiculo?: { id: number; placa: string; modelo: string; marca: string; quilometragemAtual?: number };
  servico?: any;
}
