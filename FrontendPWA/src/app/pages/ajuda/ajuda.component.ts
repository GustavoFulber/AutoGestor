import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ItemAjuda } from '../../core/help/ajuda.models';
import { AREA_DESLOGADA_HELP } from '../../core/help/area-deslogada-help';
import { AREA_LOGADA_HELP } from '../../core/help/area-logada-help';
import { PublicHeaderComponent } from '../../shared/public-header/public-header.component';

@Component({
  selector: 'app-ajuda',
  templateUrl: './ajuda.component.html',
  styleUrls: ['./ajuda.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, PublicHeaderComponent]
})
export class AjudaComponent implements OnInit {
  area: 'deslogada' | 'logada' = 'deslogada';
  subtitulo = '';

  termoBusca = '';
  categoriaAtiva = 'Todos';
  itemAbertoId: string | null = null;

  todosItens: ItemAjuda[] = [];
  categorias: string[] = [];

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.area = this.route.snapshot.data['area'] ?? 'deslogada';

    if (this.area === 'deslogada') {
      this.subtitulo = 'Tire suas dúvidas sobre como usar o sistema da AutoGestor Oficinas.';
      this.todosItens = AREA_DESLOGADA_HELP;
    } else {
      this.subtitulo = 'Encontre respostas sobre as funcionalidades disponíveis no sistema.';
      this.todosItens = AREA_LOGADA_HELP;
    }

    const cats = this.todosItens.map(i => i.categoria);
    this.categorias = ['Todos', ...cats.filter((v, i, a) => a.indexOf(v) === i)];
  }

  get itensFiltrados(): ItemAjuda[] {
    const termo = this.termoBusca.toLowerCase().trim();
    return this.todosItens.filter(item => {
      const matchCategoria =
        this.categoriaAtiva === 'Todos' || item.categoria === this.categoriaAtiva;
      const matchBusca =
        !termo ||
        item.titulo.toLowerCase().includes(termo) ||
        item.categoria.toLowerCase().includes(termo) ||
        item.resumo.toLowerCase().includes(termo) ||
        item.ondeEncontrar.toLowerCase().includes(termo) ||
        item.regrasImportantes.some(r => r.toLowerCase().includes(termo)) ||
        item.comoUsar.some(u => u.toLowerCase().includes(termo)) ||
        (item.duvidasComuns?.some(
          d =>
            d.pergunta.toLowerCase().includes(termo) ||
            d.resposta.toLowerCase().includes(termo)
        ) ?? false) ||
        (item.observacoes?.some(o => o.toLowerCase().includes(termo)) ?? false);
      return matchCategoria && matchBusca;
    });
  }

  filtrarCategoria(cat: string): void {
    this.categoriaAtiva = cat;
    this.itemAbertoId = null;
  }

  toggleItem(id: string): void {
    this.itemAbertoId = this.itemAbertoId === id ? null : id;
  }

  limparBusca(): void {
    this.termoBusca = '';
    this.categoriaAtiva = 'Todos';
    this.itemAbertoId = null;
  }
}
