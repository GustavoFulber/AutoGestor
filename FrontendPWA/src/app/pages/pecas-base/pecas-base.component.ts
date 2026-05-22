import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { PecaBase } from '../../core/models/catalogo';

@Component({
  selector: 'app-pecas-base',
  templateUrl: './pecas-base.component.html',
  styleUrls: ['./pecas-base.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class PecasBaseComponent implements OnInit {
  private readonly API = `${environment.apiUrl}/pecas-base`;

  pecas: PecaBase[] = [];
  pecasFiltradas: PecaBase[] = [];
  busca = '';
  loading = false;
  error = '';
  success = '';

  modalAberto = false;
  pecaEditando: Partial<PecaBase> = {};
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
    this.http.get<PecaBase[]>(this.API).subscribe({
      next: (data) => {
        this.pecas = data;
        this.aplicarFiltro();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.error = 'Não foi possível carregar as peças.';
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
    this.pecasFiltradas = t
      ? this.pecas.filter(p =>
          p.nome.toLowerCase().includes(t) ||
          (p.referencia ?? '').toLowerCase().includes(t) ||
          (p.categoria ?? '').toLowerCase().includes(t))
      : [...this.pecas];
  }

  abrirNova(): void {
    this.pecaEditando = { nome: '', descricao: '', referencia: '', unidade: '', categoria: '', valorPadrao: 0, observacaoPadrao: '' };
    this.isEditing = false;
    this.modalError = '';
    this.modalAberto = true;
  }

  abrirEditar(peca: PecaBase): void {
    this.pecaEditando = { ...peca };
    this.isEditing = true;
    this.modalError = '';
    this.modalAberto = true;
  }

  fecharModal(): void {
    this.modalAberto = false;
  }

  salvar(): void {
    if (!this.pecaEditando.nome?.trim()) {
      this.modalError = 'Nome é obrigatório.';
      return;
    }
    this.salvando = true;
    this.modalError = '';

    const req$ = this.isEditing
      ? this.http.put<PecaBase>(`${this.API}/${this.pecaEditando.id}`, this.pecaEditando)
      : this.http.post<PecaBase>(this.API, this.pecaEditando);

    req$.subscribe({
      next: () => {
        this.success = this.isEditing ? 'Peça atualizada com sucesso!' : 'Peça criada com sucesso!';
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

  excluir(peca: PecaBase): void {
    if (!confirm(`Excluir a peça "${peca.nome}"? Esta ação não pode ser desfeita.`)) return;
    this.http.delete(`${this.API}/${peca.id}`).subscribe({
      next: () => {
        this.success = 'Peça excluída com sucesso!';
        this.load();
        setTimeout(() => { this.success = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Erro ao excluir peça.';
        this.cdr.detectChanges();
      }
    });
  }

  trackById(_i: number, p: PecaBase): number { return p.id; }
}
