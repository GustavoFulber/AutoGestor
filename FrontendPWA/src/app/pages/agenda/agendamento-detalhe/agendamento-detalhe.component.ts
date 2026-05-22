import { Component, Input, Output, EventEmitter, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ApiService } from '../../../core/api';
import { Agendamento, StatusAgendamento, STATUS_AGENDAMENTO_LABELS, STATUS_AGENDAMENTO_CLASS } from '../../../core/models/agendamento';
import { Servico } from '../../../core/models/servico';

@Component({
  selector: 'app-agendamento-detalhe',
  templateUrl: './agendamento-detalhe.component.html',
  styleUrls: ['./agendamento-detalhe.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule]
})
export class AgendamentoDetalheComponent {
  @Input() agendamento!: Agendamento;
  @Output() fechado = new EventEmitter<void>();
  @Output() atualizado = new EventEmitter<Agendamento>();
  @Output() editarSolicitado = new EventEmitter<Agendamento>();
  @Output() osCriada = new EventEmitter<Servico>();

  readonly statusLabels = STATUS_AGENDAMENTO_LABELS;
  readonly statusClass = STATUS_AGENDAMENTO_CLASS;
  readonly StatusAgendamento = StatusAgendamento;

  processando = false;
  erro = '';

  modalCancelamento = false;
  motivoCancelamento = '';

  modalReagendamento = false;
  novaData = '';
  novoHorario = '';

  get podeEditar(): boolean {
    return this.agendamento.status !== StatusAgendamento.Cancelado &&
      this.agendamento.status !== StatusAgendamento.Concluido;
  }

  get podeCancelar(): boolean {
    return this.agendamento.status !== StatusAgendamento.Cancelado &&
      this.agendamento.status !== StatusAgendamento.Concluido;
  }

  get podeConfirmar(): boolean {
    return this.agendamento.status === StatusAgendamento.Solicitado ||
      this.agendamento.status === StatusAgendamento.Agendado ||
      this.agendamento.status === StatusAgendamento.Reagendado;
  }

  get podeCriarOS(): boolean {
    return !this.agendamento.servicoId &&
      this.agendamento.status !== StatusAgendamento.Cancelado;
  }

  get whatsAppUrl(): string {
    const tel = (this.agendamento.whatsApp || this.agendamento.telefone || '').replace(/\D/g, '');
    if (!tel) return '';
    const data = this.formatarData(this.agendamento.dataDesejada);
    const hora = this.agendamento.horarioDesejado || '';
    const veiculo = `${this.agendamento.marca || ''} ${this.agendamento.modelo || ''}`.trim() || this.agendamento.placa;
    const msg = encodeURIComponent(
      `Olá, ${this.agendamento.nome}! Tudo bem?\n\n` +
      `Seu agendamento foi confirmado para o dia ${data} às ${hora}.\n\n` +
      `Veículo: ${veiculo}\nPlaca: ${this.agendamento.placa}\nServiço: ${this.agendamento.tipoServico}\n\n` +
      `Qualquer dúvida, estamos à disposição.`
    );
    return `https://wa.me/55${tel}?text=${msg}`;
  }

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  fechar(): void { this.fechado.emit(); }

  editar(): void { this.editarSolicitado.emit(this.agendamento); }

  confirmar(): void {
    if (!confirm(`Confirmar o agendamento de ${this.agendamento.nome}?`)) return;
    this.processando = true;
    this.api.aprovarAgendamento(this.agendamento.id).subscribe({
      next: (a) => { this.processando = false; this.agendamento = a; this.atualizado.emit(a); this.cdr.detectChanges(); },
      error: (err) => { this.processando = false; this.erro = err?.error?.message ?? 'Erro ao confirmar.'; this.cdr.detectChanges(); }
    });
  }

  abrirCancelamento(): void {
    this.modalCancelamento = true;
    this.motivoCancelamento = '';
  }

  confirmarCancelamento(): void {
    this.processando = true;
    this.api.cancelarAgendamento(this.agendamento.id, this.motivoCancelamento).subscribe({
      next: (a) => { this.processando = false; this.modalCancelamento = false; this.agendamento = a; this.atualizado.emit(a); this.cdr.detectChanges(); },
      error: (err) => { this.processando = false; this.erro = err?.error?.message ?? 'Erro ao cancelar.'; this.cdr.detectChanges(); }
    });
  }

  abrirReagendamento(): void {
    this.modalReagendamento = true;
    this.novaData = this.agendamento.dataDesejada?.substring(0, 10) ?? '';
    this.novoHorario = this.agendamento.horarioDesejado ?? '';
  }

  confirmarReagendamento(): void {
    if (!this.novaData) { this.erro = 'Informe a nova data.'; return; }
    this.processando = true;
    this.api.reagendarAgendamento(this.agendamento.id, this.novaData, this.novoHorario).subscribe({
      next: (a) => { this.processando = false; this.modalReagendamento = false; this.agendamento = a; this.atualizado.emit(a); this.cdr.detectChanges(); },
      error: (err) => { this.processando = false; this.erro = err?.error?.message ?? 'Erro ao reagendar.'; this.cdr.detectChanges(); }
    });
  }

  criarOS(): void {
    if (this.agendamento.servicoId) return;
    if (!confirm(`Criar Ordem de Serviço para ${this.agendamento.nome}?`)) return;
    this.processando = true;
    this.api.criarOSDeAgendamento(this.agendamento.id).subscribe({
      next: (s) => { this.processando = false; this.osCriada.emit(s); this.cdr.detectChanges(); },
      error: (err) => { this.processando = false; this.erro = err?.error?.message ?? 'Erro ao criar OS.'; this.cdr.detectChanges(); }
    });
  }

  abrirWhatsApp(): void {
    const url = this.whatsAppUrl;
    if (!url) { alert('Nenhum número de WhatsApp/telefone cadastrado.'); return; }
    window.open(url, '_blank');
  }

  formatarData(iso: string): string {
    if (!iso) return '—';
    const d = new Date(iso);
    return d.toLocaleDateString('pt-BR');
  }
}
