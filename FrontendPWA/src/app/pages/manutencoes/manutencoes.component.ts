import { Component, OnInit, PLATFORM_ID, Inject, ChangeDetectorRef, DestroyRef, inject } from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ApiService } from '../../core/api';
import { ManutencaoPeriodica, StatusManutencao, STATUS_MANUTENCAO_LABELS } from '../../core/models/manutencao-periodica';
import { Cliente } from '../../core/models/cliente';
import { Veiculo } from '../../core/models/veiculo';
import { finalize } from 'rxjs';

interface FormManutencao {
  id?: number;
  clienteId: number | undefined;
  veiculoId: number | undefined;
  tipoManutencao: string;
  descricao: string;
  dataUltimaManutencao: string;
  quilometragemUltimaManutencao: number | undefined;
  periodicidadeDias: number;
  intervaloKm: number | undefined;
  kmAvisoAntecipado: number | undefined;
  quilometragemProximaManutencao: number | undefined;
  observacoes: string;
}

@Component({
  selector: 'app-manutencoes',
  templateUrl: './manutencoes.component.html',
  styleUrls: ['./manutencoes.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class ManutencoesComponent implements OnInit {
  manutencoes: ManutencaoPeriodica[] = [];
  clientes: Cliente[] = [];
  veiculosDoCliente: Veiculo[] = [];

  isLoading = false;
  carregandoVeiculos = false;
  salvando = false;
  erro = '';
  mensagemSucesso = '';

  showForm = false;
  editando: ManutencaoPeriodica | null = null;
  filtroStatus = '';

  form: FormManutencao = this.formVazio();

  readonly StatusManutencao = StatusManutencao;
  readonly statusLabels = STATUS_MANUTENCAO_LABELS;

  private destroyRef = inject(DestroyRef);

  constructor(
    private api: ApiService,
    private cdr: ChangeDetectorRef,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  ngOnInit(): void {
    this.carregar();
    this.api.getClientes(true)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({ next: lista => this.clientes = lista, error: () => {} });
  }

  carregar(): void {
    this.isLoading = true;
    this.api.getManutencoesPeriodicas().pipe(
      finalize(() => {
        this.isLoading = false;
        this.cdr.detectChanges();
      })
    ).subscribe({
      next: (lista) => this.manutencoes = lista,
      error: () => this.erro = 'Não foi possível carregar as manutenções.'
    });
  }

  get filtradas(): ManutencaoPeriodica[] {
    if (!this.filtroStatus) return this.manutencoes;
    return this.manutencoes.filter(m => m.status === +this.filtroStatus);
  }

  formVazio(): FormManutencao {
    const hoje = new Date().toISOString().substring(0, 10);
    return {
      clienteId: undefined,
      veiculoId: undefined,
      tipoManutencao: '',
      descricao: '',
      dataUltimaManutencao: hoje,
      quilometragemUltimaManutencao: undefined,
      periodicidadeDias: 180,
      intervaloKm: undefined,
      kmAvisoAntecipado: 1000,
      quilometragemProximaManutencao: undefined,
      observacoes: ''
    };
  }

  abrirFormNovo(): void {
    this.editando = null;
    this.form = this.formVazio();
    this.veiculosDoCliente = [];
    this.showForm = true;
  }

  abrirFormEditar(m: ManutencaoPeriodica): void {
    this.editando = m;
    this.form = {
      id: m.id,
      clienteId: m.clienteId,
      veiculoId: m.veiculoId,
      tipoManutencao: m.tipoManutencao,
      descricao: m.descricao ?? '',
      dataUltimaManutencao: m.dataUltimaManutencao.substring(0, 10),
      quilometragemUltimaManutencao: m.quilometragemUltimaManutencao,
      periodicidadeDias: m.periodicidadeDias,
      intervaloKm: m.intervaloKm,
      kmAvisoAntecipado: m.kmAvisoAntecipado ?? 1000,
      quilometragemProximaManutencao: m.quilometragemProximaManutencao,
      observacoes: m.observacoes
    };
    if (m.clienteId) this.carregarVeiculos(m.clienteId);
    this.showForm = true;
  }

  fecharForm(): void {
    this.showForm = false;
    this.editando = null;
    this.form = this.formVazio();
    this.veiculosDoCliente = [];
    this.erro = '';
  }

  onClienteIdChange(id: number | undefined): void {
    this.form.clienteId = id;
    this.form.veiculoId = undefined;
    this.veiculosDoCliente = [];
    if (id) this.carregarVeiculos(id);
  }

  onClienteSelecionado(clienteIdStr: string): void {
    this.onClienteIdChange(clienteIdStr ? +clienteIdStr : undefined);
  }

  carregarVeiculos(clienteId: number): void {
    this.carregandoVeiculos = true;
    this.api.getVeiculosByCliente(clienteId).subscribe({
      next: lista => { this.veiculosDoCliente = lista; this.carregandoVeiculos = false; this.cdr.detectChanges(); },
      error: () => { this.carregandoVeiculos = false; this.cdr.detectChanges(); }
    });
  }

  onVeiculoIdChange(id: number | undefined): void {
    this.form.veiculoId = id;
    if (id) {
      const v = this.veiculosDoCliente.find(v => v.id === id);
      if (v?.quilometragemAtual && !this.form.quilometragemUltimaManutencao) {
        this.form.quilometragemUltimaManutencao = v.quilometragemAtual;
      }
    }
  }

  onVeiculoSelecionado(veiculoIdStr: string): void {
    this.onVeiculoIdChange(veiculoIdStr ? +veiculoIdStr : undefined);
  }

  calcularProximoKm(): void {
    if (this.form.quilometragemUltimaManutencao && this.form.intervaloKm) {
      this.form.quilometragemProximaManutencao =
        this.form.quilometragemUltimaManutencao + this.form.intervaloKm;
    }
  }

  salvar(): void {
    if (this.salvando) return;
    if (!this.form.tipoManutencao.trim()) { this.erro = 'Informe o tipo de manutenção.'; return; }
    if (!this.form.clienteId) { this.erro = 'Selecione o cliente.'; return; }
    if (!this.form.veiculoId) { this.erro = 'Selecione o veículo.'; return; }

    this.salvando = true;
    this.erro = '';

    const payload: Partial<ManutencaoPeriodica> = {
      ...this.form,
      clienteId: this.form.clienteId!,
      veiculoId: this.form.veiculoId!
    };

    const req = this.editando
      ? this.api.updateManutencaoPeriodica(this.editando.id, payload)
      : this.api.createManutencaoPeriodica(payload);

    req.pipe(finalize(() => this.salvando = false)).subscribe({
      next: () => {
        this.fecharForm();
        this.carregar();
        this.exibirSucesso(this.editando ? 'Manutenção atualizada!' : 'Manutenção cadastrada!');
      },
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao salvar manutenção.';
      }
    });
  }

  realizar(m: ManutencaoPeriodica): void {
    const kmVeiculo = m.veiculo?.quilometragemAtual;
    const kmStr = window.prompt(
      `Registrar realização da manutenção "${m.tipoManutencao}".\nKM atual do veículo (deixe vazio para não informar):`,
      kmVeiculo ? String(kmVeiculo) : ''
    );
    if (kmStr === null) return;

    const dados = {
      dataRealizacao: new Date().toISOString(),
      quilometragemAtual: kmStr ? +kmStr : undefined
    };

    this.api.realizarManutencao(m.id, dados).subscribe({
      next: () => { this.carregar(); this.exibirSucesso('Manutenção registrada como realizada!'); },
      error: () => alert('Erro ao registrar realização.')
    });
  }

  excluir(m: ManutencaoPeriodica): void {
    if (!confirm(`Excluir a manutenção "${m.tipoManutencao}"?`)) return;
    this.api.deleteManutencaoPeriodica(m.id).subscribe({
      next: () => { this.carregar(); this.exibirSucesso('Manutenção excluída.'); },
      error: () => alert('Erro ao excluir manutenção.')
    });
  }

  enviarWhatsApp(m: ManutencaoPeriodica): void {
    if (!isPlatformBrowser(this.platformId)) return;
    const telefone = m.cliente?.whatsApp || m.cliente?.telefone || '';
    if (!telefone) {
      alert('Este cliente não possui WhatsApp ou telefone cadastrado.');
      return;
    }
    const mensagem = this.gerarMensagemWhatsApp(m);
    const numero = telefone.replace(/\D/g, '');
    window.open(`https://wa.me/55${numero}?text=${encodeURIComponent(mensagem)}`, '_blank');
  }

  gerarMensagemWhatsApp(m: ManutencaoPeriodica): string {
    const nomeCliente = m.cliente?.nome ?? 'cliente';
    const veiculo = m.veiculo ? `${m.veiculo.marca} ${m.veiculo.modelo}` : 'veículo';
    const placa = m.veiculo?.placa ?? '';
    const km = m.veiculo?.quilometragemAtual;
    const kmPrevisto = m.quilometragemProximaManutencao;
    const isVencida = m.status === StatusManutencao.Vencida;

    if (isVencida) {
      let msg = `Olá, ${nomeCliente.split(' ')[0]}! Tudo bem?\n\n`;
      msg += `Identificamos que a manutenção periódica do veículo *${veiculo}*`;
      if (placa) msg += ` - placa *${placa}*`;
      msg += ` está vencida.\n\n`;
      msg += `*Manutenção:* ${m.tipoManutencao}\n`;
      if (m.motivoStatus) msg += `*Motivo:* ${m.motivoStatus}\n`;
      if (kmPrevisto) msg += `*KM previsto:* ${kmPrevisto.toLocaleString('pt-BR')} km\n`;
      if (km) msg += `*KM atual:* ${km.toLocaleString('pt-BR')} km\n`;
      msg += `\nRecomendamos agendar a manutenção para evitar problemas futuros.\n\nPodemos verificar um horário para você?`;
      return msg;
    } else {
      const kmRestante = kmPrevisto && km ? kmPrevisto - km : null;
      let msg = `Olá, ${nomeCliente.split(' ')[0]}! Tudo bem?\n\n`;
      msg += `A manutenção periódica do veículo *${veiculo}*`;
      if (placa) msg += ` - placa *${placa}*`;
      msg += ` está próxima.\n\n`;
      msg += `*Manutenção:* ${m.tipoManutencao}\n`;
      if (kmPrevisto) msg += `*KM previsto:* ${kmPrevisto.toLocaleString('pt-BR')} km\n`;
      if (km) msg += `*KM atual:* ${km.toLocaleString('pt-BR')} km\n`;
      if (kmRestante && kmRestante > 0) msg += `*Faltam aproximadamente:* ${kmRestante.toLocaleString('pt-BR')} km\n`;
      msg += `\nPodemos deixar um agendamento preparado?`;
      return msg;
    }
  }

  // ── Helpers ────────────────────────────────────────────────────────────────

  exibirSucesso(msg: string): void {
    this.mensagemSucesso = msg;
    setTimeout(() => this.mensagemSucesso = '', 3500);
  }

  statusLabel(status: number): string {
    return STATUS_MANUTENCAO_LABELS[status] ?? 'Desconhecido';
  }

  statusClass(status: number): string {
    switch (status) {
      case 1: return 'status-em-dia';
      case 2: return 'status-proximo';
      case 3: return 'status-vencida';
      case 4: return 'status-realizada';
      default: return 'status-cancelada';
    }
  }

  diasRestantes(dataPrevista: string): number {
    const hoje = new Date();
    const prevista = new Date(dataPrevista);
    return Math.ceil((prevista.getTime() - hoje.getTime()) / (1000 * 60 * 60 * 24));
  }

  kmRestante(m: ManutencaoPeriodica): number | null {
    if (!m.quilometragemProximaManutencao || !m.veiculo?.quilometragemAtual) return null;
    return m.quilometragemProximaManutencao - m.veiculo.quilometragemAtual;
  }

  formatarKm(km: number | undefined): string {
    if (!km && km !== 0) return '—';
    return km.toLocaleString('pt-BR') + ' km';
  }

  formatarData(d: string): string {
    if (!d) return '—';
    return new Date(d).toLocaleDateString('pt-BR');
  }

  podeMostrarWhatsApp(m: ManutencaoPeriodica): boolean {
    return m.status === StatusManutencao.Vencida || m.status === StatusManutencao.ProximaVencimento;
  }

  alertasVencidas(): ManutencaoPeriodica[] {
    return this.manutencoes.filter(m => m.status === StatusManutencao.Vencida);
  }

  alertasVencendo(): ManutencaoPeriodica[] {
    return this.manutencoes.filter(m => m.status === StatusManutencao.ProximaVencimento);
  }
}
