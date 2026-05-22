import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { AdminGuard } from './core/guards/admin.guard';
import { PublicGuard } from './core/guards/public.guard';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./pages/home/home.component').then(m => m.HomeComponent), canActivate: [PublicGuard] },
  { path: 'login', loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent), canActivate: [PublicGuard] },
  { path: 'recuperar-senha', loadComponent: () => import('./pages/recuperar-senha/recuperar-senha.component').then(m => m.RecuperarSenhaComponent) },
  { path: 'redefinir-senha', loadComponent: () => import('./pages/redefinir-senha/redefinir-senha.component').then(m => m.RedefinirSenhaComponent) },

  { path: 'cadastro', loadComponent: () => import('./pages/cadastro/cadastro.component').then(m => m.CadastroComponent), canActivate: [AdminGuard] },

  { path: 'dashboard', loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent), canActivate: [AuthGuard] },
  { path: 'clientes', loadComponent: () => import('./pages/clientes/clientes.component').then(m => m.ClientesComponent), canActivate: [AuthGuard] },
  { path: 'clientes/novo', loadComponent: () => import('./pages/clientes/cliente-form/cliente-form.component').then(m => m.ClienteFormComponent), canActivate: [AuthGuard] },
  { path: 'clientes/:id', loadComponent: () => import('./pages/clientes/cliente-form/cliente-form.component').then(m => m.ClienteFormComponent), canActivate: [AuthGuard] },
  { path: 'clientes/:id/editar', loadComponent: () => import('./pages/clientes/cliente-form/cliente-form.component').then(m => m.ClienteFormComponent), canActivate: [AuthGuard] },
  { path: 'veiculos', loadComponent: () => import('./pages/veiculos/veiculo-list/veiculo-list.component').then(m => m.VeiculoListComponent), canActivate: [AuthGuard] },
  { path: 'veiculos/novo', loadComponent: () => import('./pages/veiculos/veiculo-form/veiculo-form.component').then(m => m.VeiculoFormComponent), canActivate: [AuthGuard] },
  { path: 'veiculos/:id', loadComponent: () => import('./pages/veiculos/veiculo-form/veiculo-form.component').then(m => m.VeiculoFormComponent), canActivate: [AuthGuard] },
  { path: 'servicos', loadComponent: () => import('./pages/servicos/servico-list/servico-list.component').then(m => m.ServicoListComponent), canActivate: [AuthGuard] },
  { path: 'servicos/novo', loadComponent: () => import('./pages/servicos/servico-form/servico-form.component').then(m => m.ServicoFormComponent), canActivate: [AuthGuard] },
  { path: 'servicos/:id', loadComponent: () => import('./pages/servicos/servico-detail/servico-detail.component').then(m => m.ServicoDetailComponent), canActivate: [AuthGuard] },
  { path: 'orcamentos', loadComponent: () => import('./pages/orcamentos/orcamentos.component').then(m => m.OrcamentosComponent), canActivate: [AuthGuard] },
  { path: 'orcamentos/novo', loadComponent: () => import('./pages/orcamentos/orcamento-detalhe/orcamento-detalhe.component').then(m => m.OrcamentoDetalheComponent), canActivate: [AuthGuard] },
  { path: 'orcamentos/:id', loadComponent: () => import('./pages/orcamentos/orcamento-detalhe/orcamento-detalhe.component').then(m => m.OrcamentoDetalheComponent), canActivate: [AuthGuard] },
  { path: 'agenda', loadComponent: () => import('./pages/agenda/agenda.component').then(m => m.AgendaComponent), canActivate: [AuthGuard] },
  { path: 'financeiro', loadComponent: () => import('./pages/financeiro/financeiro.component').then(m => m.FinanceiroComponent), canActivate: [AuthGuard] },
  { path: 'manutencoes', loadComponent: () => import('./pages/manutencoes/manutencoes.component').then(m => m.ManutencoesComponent), canActivate: [AuthGuard] },
  { path: 'configuracoes/empresa', loadComponent: () => import('./pages/configuracoes/empresa/empresa-config.component').then(m => m.EmpresaConfigComponent), canActivate: [AuthGuard] },
  { path: 'pecas-base', loadComponent: () => import('./pages/pecas-base/pecas-base.component').then(m => m.PecasBaseComponent), canActivate: [AdminGuard] },
  { path: 'tipos-servico', loadComponent: () => import('./pages/tipos-servico/tipos-servico.component').then(m => m.TiposServicoComponent), canActivate: [AdminGuard] },
  { path: 'usuarios', loadComponent: () => import('./pages/usuarios/usuarios.component').then(m => m.UsuariosComponent), canActivate: [AdminGuard] },

  { path: 'ajuda', loadComponent: () => import('./pages/ajuda/ajuda.component').then(m => m.AjudaComponent), data: { area: 'deslogada' } },
  { path: 'ajuda-interna', loadComponent: () => import('./pages/ajuda/ajuda.component').then(m => m.AjudaComponent), canActivate: [AuthGuard], data: { area: 'logada' } },

  { path: 'politica-privacidade', loadComponent: () => import('./pages/politica-privacidade/politica-privacidade.component').then(m => m.PoliticaPrivacidadeComponent) },
  { path: 'termos-de-uso', loadComponent: () => import('./pages/termos-de-uso/termos-de-uso.component').then(m => m.TermosDeUsoComponent) },
  { path: 'preferencias-privacidade', loadComponent: () => import('./pages/preferencias-privacidade/preferencias-privacidade.component').then(m => m.PreferenciasPrivacidadeComponent) },
  { path: 'lgpd/solicitacao', loadComponent: () => import('./pages/lgpd/solicitacao-lgpd/solicitacao-lgpd.component').then(m => m.SolicitacaoLgpdComponent) },
  { path: 'lgpd/admin', loadComponent: () => import('./pages/lgpd/admin-lgpd/admin-lgpd.component').then(m => m.AdminLgpdComponent), canActivate: [AdminGuard] },

  { path: '**', redirectTo: '/' }
];
