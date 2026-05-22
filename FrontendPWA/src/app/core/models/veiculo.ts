export interface Veiculo {
  id: number;
  clienteId: number;
  placa: string;
  marca: string;
  modelo: string;
  ano: number;
  cor: string;
  quilometragemAtual: number;
  observacoes: string;
  ativo: boolean;
  createdAt: string;
  updatedAt?: string;
  cliente?: any;
  servicos?: any[];
  manutencoes?: any[];
}
