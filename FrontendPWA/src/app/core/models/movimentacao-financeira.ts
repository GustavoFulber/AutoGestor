export enum TipoMovimentacao {
  Entrada = 1,
  Saida = 2
}

export enum CategoriaMovimentacao {
  Servico = 1,
  Pecas = 2,
  Adiantamento = 3,
  OutrosRecebimentos = 4,
  CompraPecas = 5,
  Ferramentas = 6,
  Aluguel = 7,
  Energia = 8,
  Agua = 9,
  Salarios = 10,
  OutrasDespesas = 11
}

export interface MovimentacaoFinanceira {
  id: number;
  tipo: TipoMovimentacao;
  data: string;
  descricao: string;
  categoria: CategoriaMovimentacao;
  valor: number;
  observacoes: string;
  servicoId?: number;
  createdAt: string;
  updatedAt?: string;
  servico?: any;
}
