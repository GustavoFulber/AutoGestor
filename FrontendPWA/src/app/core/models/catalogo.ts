export interface PecaBase {
  id: number;
  nome: string;
  descricao: string;
  observacaoPadrao: string;
  valorPadrao: number;
  referencia: string;
  unidade: string;
  categoria: string;
  createdAt: string;
  updatedAt: string;
}

export interface TipoServico {
  id: number;
  nome: string;
  descricao: string;
  observacaoPadrao: string;
  valorPadrao: number;
  tempoEstimado: string;
  categoria: string;
  createdAt: string;
  updatedAt: string;
}
