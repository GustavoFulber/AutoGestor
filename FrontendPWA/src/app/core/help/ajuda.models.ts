export interface DuvidaComum {
  pergunta: string;
  resposta: string;
}

export interface ItemAjuda {
  id: string;
  categoria: string;
  titulo: string;
  resumo: string;
  ondeEncontrar: string;
  comoUsar: string[];
  regrasImportantes: string[];
  duvidasComuns?: DuvidaComum[];
  observacoes?: string[];
}
