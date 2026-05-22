import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./servico-form/servico-form.component').then(m => m.ServicoFormComponent),
    title: 'Serviços - AutoGestor Oficinas'
  },
  {
    path: 'novo',
    loadComponent: () => import('./servico-form/servico-form.component').then(m => m.ServicoFormComponent),
    title: 'Novo Serviço - AutoGestor Oficinas'
  },
  {
    path: ':id',
    loadComponent: () => import('./servico-form/servico-form.component').then(m => m.ServicoFormComponent),
    title: 'Editar Serviço - AutoGestor Oficinas'
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ServicoRoutingModule { }
