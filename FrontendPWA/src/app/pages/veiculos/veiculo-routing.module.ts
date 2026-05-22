import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./veiculo-list/veiculo-list.component').then(m => m.VeiculoListComponent),
    title: 'Veículos - AutoGestor Oficinas'
  },
  {
    path: 'novo',
    loadComponent: () => import('./veiculo-form/veiculo-form.component').then(m => m.VeiculoFormComponent),
    title: 'Novo Veículo - AutoGestor Oficinas'
  },
  {
    path: ':id',
    loadComponent: () => import('./veiculo-form/veiculo-form.component').then(m => m.VeiculoFormComponent),
    title: 'Editar Veículo - AutoGestor Oficinas'
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class VeiculoRoutingModule { }
