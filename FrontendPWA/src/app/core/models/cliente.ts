export interface Cliente {
  id: number;
  nome: string;
  telefone: string;
  whatsapp: string;
  cpfCnpj: string;
  endereco: string;
  observacoes: string;
  ativo: boolean;
  createdAt: string;
  updatedAt?: string;
  veiculos?: any[];
  servicos?: any[];
}
