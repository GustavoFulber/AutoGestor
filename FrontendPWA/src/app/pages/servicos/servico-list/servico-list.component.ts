import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { environment } from '../../../../environments/environment';
import { PixService, PixResponse } from '../../../core/services/pix.service';
import { PixModalComponent } from '../../../components/pix-modal/pix-modal.component';

interface Servico {
  id: number;
  clienteId: number;
  veiculoId: number;
  dataEntrada: string;
  dataConclusao?: string;
  descricaoProblema: string;
  valorMaoDeObra: number;
  valorPecas: number;
  valorTotal: number;
  status: number;
  cliente?: { nome: string };
  veiculo?: { placa: string; modelo: string };
}

@Component({
  selector: 'app-servico-list',
  templateUrl: './servico-list.component.html',
  styleUrls: ['./servico-list.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, PixModalComponent]
})
export class ServicoListComponent implements OnInit {
  private readonly API = environment.apiUrl;

  servicos: Servico[] = [];
  isLoading = false;
  filtroStatus = '';
  termoBusca = '';

  readonly statusLabels: Record<number, string> = {
    1: 'Aberto', 2: 'Em Andamento', 3: 'Aguardando Peça', 4: 'Finalizado', 5: 'Cancelado'
  };

  pixModalVisivel = false;
  pixData: PixResponse | null = null;
  gerandoPix: number | null = null;

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef, private pixService: PixService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.isLoading = true;
    const params: Record<string, string> = {};
    if (this.filtroStatus) params['status'] = this.filtroStatus;

    this.http.get<Servico[]>(`${this.API}/servicos`, { params }).subscribe({
      next: (data) => { this.servicos = data; this.isLoading = false; this.cdr.detectChanges(); },
      error: () => { this.isLoading = false; this.cdr.detectChanges(); }
    });
  }

  get filtrados(): Servico[] {
    if (!this.termoBusca) return this.servicos;
    const t = this.termoBusca.toLowerCase();
    return this.servicos.filter(s =>
      s.cliente?.nome.toLowerCase().includes(t) ||
      s.veiculo?.placa.toLowerCase().includes(t) ||
      s.descricaoProblema.toLowerCase().includes(t)
    );
  }

  atualizarStatus(id: number, novoStatus: number): void {
    this.http.put(`${this.API}/servicos/${id}/status`, { status: +novoStatus }).subscribe({
      next: () => this.load(),
      error: (err) => {
        const msg = err?.error?.message || 'Erro ao atualizar status. Tente novamente.';
        alert(msg);
        this.load();
      }
    });
  }

  excluir(id: number): void {
    if (!confirm('Confirma a exclusão desta Ordem de Serviço?\n\nEsta ação não pode ser desfeita.')) return;
    this.http.delete(`${this.API}/servicos/${id}`).subscribe({
      next: () => this.load(),
      error: (err) => {
        const msg = err?.error?.message || 'Não foi possível excluir esta Ordem de Serviço. Verifique se ela não possui movimentações financeiras vinculadas.';
        alert(msg);
      }
    });
  }

  gerarPix(s: Servico): void {
    if (s.valorTotal <= 0) {
      alert('Não é possível gerar Pix para valor zerado ou inválido.');
      return;
    }
    this.gerandoPix = s.id;
    const descricao = `Servico ${s.id} - ${s.cliente?.nome ?? 'Cliente'}`;
    this.pixService.gerar({ origem: 'SERVICO', origemId: s.id, valor: s.valorTotal, descricao }).subscribe({
      next: (data) => {
        this.pixData = data;
        this.pixModalVisivel = true;
        this.gerandoPix = null;
        this.cdr.detectChanges();
      },
      error: (err) => {
        const msg = err?.error?.message ?? 'Não foi possível gerar o Pix. Tente novamente.';
        alert(msg);
        this.gerandoPix = null;
        this.cdr.detectChanges();
      }
    });
  }

  fecharPixModal(): void {
    this.pixModalVisivel = false;
    this.pixData = null;
  }

  statusLabel(status: number): string { return this.statusLabels[status] ?? 'Desconhecido'; }

  statusClass(status: number): string {
    switch (status) {
      case 1: return 'status-aberto';
      case 2: return 'status-andamento';
      case 3: return 'status-peca';
      case 4: return 'status-finalizado';
      default: return 'status-cancelado';
    }
  }
}
