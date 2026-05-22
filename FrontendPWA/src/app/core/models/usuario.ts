export enum PerfilUsuario {
  Administrador = 1,
  Atendente = 2,
  Mecanico = 3,
  Financeiro = 4
}

export interface Usuario {
  id: number;
  nome: string;
  email: string;
  perfil: PerfilUsuario;
  ativo: boolean;
  createdAt: string;
  updatedAt?: string;
  ultimoLogin?: string;
}
