import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { TipoServico } from '../../core/models/catalogo';

@Component({
  selector: 'app-tipos-servico',
  templateUrl: './tipos-servico.component.html',
  styleUrls: ['./tipos-servico.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class TiposServicoComponent implements OnInit {
  private readonly API = `${environment.apiUrl}/tipos-servico`;

  tipos: TipoServico[] = [];
  tiposFiltrados: TipoServico[] = [];
  busca = '';
  loading = false;
  error = '';
  success = '';

  modalAberto = false;
  tipoEditando: Partial<TipoServico> = {};
  isEditing = false;
  salvando = false;
  modalError = '';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.http.get<TipoServico[]>(this.API).subscribe({
      next: (data) => {
        this.tipos = data;
        this.aplicarFiltro();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.error = 'Não foi possível carregar os tipos de serviço.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.aplicarFiltro();
  }

  private aplicarFiltro(): void {
    const t = this.busca.toLowerCase();
    this.tiposFiltrados = t
      ? this.tipos.filter(ts =>
          ts.nome.toLowerCase().includes(t) ||
          (ts.categoria ?? '').toLowerCase().includes(t))
      : [...this.tipos];
  }

  abrirNovo(): void {
    this.tipoEditando = { nome: '', descricao: '', categoria: '', tempoEstimado: '', valorPadrao: 0, observacaoPadrao: '' };
    this.isEditing = false;
    this.modalError = '';
    this.modalAberto = true;
  }

  abrirEditar(tipo: TipoServico): void {
    this.tipoEditando = { ...tipo };
    this.isEditing = true;
    this.modalError = '';
    this.modalAberto = true;
  }

  fecharModal(): void {
    this.modalAberto = false;
  }

  salvar(): void {
    if (!this.tipoEditando.nome?.trim()) {
      this.modalError = 'Nome é obrigatório.';
      return;
    }
    this.salvando = true;
    this.modalError = '';

    const req$ = this.isEditing
      ? this.http.put<TipoServico>(`${this.API}/${this.tipoEditando.id}`, this.tipoEditando)
      : this.http.post<TipoServico>(this.API, this.tipoEditando);

    req$.subscribe({
      next: () => {
        this.success = this.isEditing ? 'Tipo atualizado com sucesso!' : 'Tipo criado com sucesso!';
        this.salvando = false;
        this.modalAberto = false;
        this.load();
        setTimeout(() => { this.success = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: (err: any) => {
        this.modalError = err?.error?.message ?? 'Erro ao salvar. Tente novamente.';
        this.salvando = false;
        this.cdr.detectChanges();
      }
    });
  }

  excluir(tipo: TipoServico): void {
    if (!confirm(`Excluir o tipo "${tipo.nome}"? Esta ação não pode ser desfeita.`)) return;
    this.http.delete(`${this.API}/${tipo.id}`).subscribe({
      next: () => {
        this.success = 'Tipo excluído com sucesso!';
        this.load();
        setTimeout(() => { this.success = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Erro ao excluir tipo.';
        this.cdr.detectChanges();
      }
    });
  }

  trackById(_i: number, t: TipoServico): number { return t.id; }
}
