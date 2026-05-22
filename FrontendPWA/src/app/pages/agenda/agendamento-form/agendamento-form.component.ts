import { Component, Input, Output, EventEmitter, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api';
import {
  Agendamento,
  StatusAgendamento,
  CreateAgendamentoPayload,
  EditarAgendamentoPayload
} from '../../../core/models/agendamento';
import { Cliente } from '../../../core/models/cliente';
import { Veiculo } from '../../../core/models/veiculo';

@Component({
  selector: 'app-agendamento-form',
  templateUrl: './agendamento-form.component.html',
  styleUrls: ['./agendamento-form.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class AgendamentoFormComponent implements OnInit {
  @Input() agendamento: Agendamento | null = null;
  @Input() dataSelecionada: string | null = null;
  @Output() salvo = new EventEmitter<Agendamento>();
  @Output() fechado = new EventEmitter<void>();

  // ─── Controle de steps ──────────────────────────────────────────────────────
  step: 1 | 2 | 3 = 1;
  get modoEdicao(): boolean { return !!this.agendamento; }

  // ─── Step 1: Cliente ────────────────────────────────────────────────────────
  termoBusca = '';
  todosClientes: Cliente[] = [];
  clientesFiltrados: Cliente[] = [];
  dropdownAberto = false;
  carregandoClientes = false;

  clienteSelecionado: Cliente | null = null;
  modoNovoCliente = false;
  novoCliente = { nome: '', cpf: '', telefone: '', whatsApp: '' };
  cpfParaInformar = '';
  criandoCliente = false;
  erroCliente = '';

  // ─── Step 2: Veículo ────────────────────────────────────────────────────────
  veiculosCliente: Veiculo[] = [];
  veiculoSelecionado: Veiculo | null = null;
  carregandoVeiculos = false;
  modoNovoVeiculo = false;
  novoVeiculo = { placa: '', marca: '', modelo: '', ano: new Date().getFullYear(), cor: '' };
  criandoVeiculo = false;
  erroVeiculo = '';

  // ─── Step 3: Agendamento ────────────────────────────────────────────────────
  tipoServico = '';
  descricaoProblema = '';
  dataDesejada = '';
  horarioDesejado = '';
  horarioFim = '';
  observacoes = '';
  status: StatusAgendamento = StatusAgendamento.Agendado;
  salvando = false;
  erroAgendamento = '';

  readonly tiposServico = [
    'Troca de óleo', 'Alinhamento e balanceamento', 'Revisão geral',
    'Freios', 'Suspensão', 'Motor', 'Transmissão', 'Elétrica',
    'Ar condicionado', 'Diagnóstico', 'Funilaria e pintura', 'Pneus', 'Outro'
  ];

  readonly statusDisponiveis = [
    { value: StatusAgendamento.Agendado, label: 'Agendado' },
    { value: StatusAgendamento.Aprovado, label: 'Confirmado' },
    { value: StatusAgendamento.Solicitado, label: 'Solicitado' },
    { value: StatusAgendamento.Reagendado, label: 'Reagendado' }
  ];

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (this.modoEdicao) {
      this.preencherEdicao(this.agendamento!);
      this.step = 3;
    } else {
      if (this.dataSelecionada) this.dataDesejada = this.dataSelecionada;
      this.carregarClientes();
    }
  }

  // ─── Carregamento de clientes ────────────────────────────────────────────────

  private carregarClientes(): void {
    this.carregandoClientes = true;
    this.api.getClientes(true).subscribe({
      next: (lista) => {
        this.todosClientes = lista;
        this.carregandoClientes = false;
        this.cdr.detectChanges();
      },
      error: () => { this.carregandoClientes = false; this.cdr.detectChanges(); }
    });
  }

  onBuscaInput(): void {
    const termo = this.termoBusca.trim().toLowerCase();
    if (termo.length < 2) {
      this.clientesFiltrados = [];
      this.dropdownAberto = false;
      return;
    }
    this.clientesFiltrados = this.todosClientes.filter(c =>
      c.nome.toLowerCase().includes(termo) ||
      (c.cpfCnpj ?? '').replace(/\D/g, '').includes(termo.replace(/\D/g, ''))
    ).slice(0, 8);
    this.dropdownAberto = true;
  }

  onBuscaFocus(): void {
    if (this.termoBusca.trim().length >= 2) this.dropdownAberto = true;
  }

  onBuscaBlur(): void {
    setTimeout(() => { this.dropdownAberto = false; this.cdr.detectChanges(); }, 180);
  }

  selecionarCliente(c: Cliente): void {
    this.clienteSelecionado = c;
    this.termoBusca = c.nome;
    this.dropdownAberto = false;
    this.modoNovoCliente = false;
    this.cpfParaInformar = '';
    this.erroCliente = '';
    this.cdr.detectChanges();
  }

  limparCliente(): void {
    this.clienteSelecionado = null;
    this.termoBusca = '';
    this.modoNovoCliente = false;
    this.cpfParaInformar = '';
    this.erroCliente = '';
  }

  get clienteSemCpf(): boolean {
    return !!this.clienteSelecionado && !this.clienteSelecionado.cpfCnpj?.replace(/\D/g, '');
  }

  aplicarMascaraCpf(valor: string): string {
    const d = valor.replace(/\D/g, '').slice(0, 11);
    if (d.length <= 3) return d;
    if (d.length <= 6) return `${d.slice(0, 3)}.${d.slice(3)}`;
    if (d.length <= 9) return `${d.slice(0, 3)}.${d.slice(3, 6)}.${d.slice(6)}`;
    return `${d.slice(0, 3)}.${d.slice(3, 6)}.${d.slice(6, 9)}-${d.slice(9, 11)}`;
  }

  onCpfParaInformarInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.cpfParaInformar = this.aplicarMascaraCpf(input.value);
    input.value = this.cpfParaInformar;
  }

  ativarNovoCliente(): void {
    this.clienteSelecionado = null;
    this.modoNovoCliente = true;
    this.dropdownAberto = false;
    this.novoCliente = { nome: this.termoBusca, cpf: '', telefone: '', whatsApp: '' };
  }

  get step1Valido(): boolean {
    if (this.clienteSelecionado) {
      if (this.clienteSemCpf) return this.cpfParaInformar.replace(/\D/g, '').length === 11;
      return true;
    }
    if (this.modoNovoCliente) return !!this.novoCliente.nome.trim() && !!this.novoCliente.cpf.replace(/\D/g, '');
    return false;
  }

  // ─── Step 1 → 2 ─────────────────────────────────────────────────────────────

  avancarStep1(): void {
    this.erroCliente = '';
    if (!this.step1Valido) {
      if (this.clienteSelecionado && this.clienteSemCpf) {
        this.erroCliente = 'Informe o CPF do cliente para continuar.';
      } else if (this.modoNovoCliente) {
        this.erroCliente = 'Preencha o nome e o CPF do cliente.';
      } else {
        this.erroCliente = 'Selecione um cliente ou cadastre um novo.';
      }
      return;
    }

    if (this.modoNovoCliente) {
      const cpf = this.novoCliente.cpf.replace(/\D/g, '');
      if (cpf.length !== 11) { this.erroCliente = 'CPF inválido — informe 11 dígitos.'; return; }
      this.criandoCliente = true;
      this.api.createCliente({
        nome: this.novoCliente.nome.trim(),
        cpfCnpj: cpf,
        telefone: this.novoCliente.telefone,
        whatsapp: this.novoCliente.whatsApp || this.novoCliente.telefone
      }).subscribe({
        next: (c) => {
          this.clienteSelecionado = c;
          this.todosClientes = [c, ...this.todosClientes];
          this.modoNovoCliente = false;
          this.criandoCliente = false;
          this.irParaStep2();
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.criandoCliente = false;
          this.erroCliente = err?.error?.message ?? 'Erro ao cadastrar cliente.';
          this.cdr.detectChanges();
        }
      });
    } else if (this.clienteSemCpf && this.cpfParaInformar) {
      const cpf = this.cpfParaInformar.replace(/\D/g, '');
      if (cpf.length !== 11) { this.erroCliente = 'CPF inválido — informe 11 dígitos.'; return; }
      this.criandoCliente = true;
      this.api.updateCliente(this.clienteSelecionado!.id, {
        id: this.clienteSelecionado!.id,
        nome: this.clienteSelecionado!.nome,
        telefone: this.clienteSelecionado!.telefone || '',
        whatsapp: this.clienteSelecionado!.whatsapp || '',
        cpfCnpj: cpf,
        endereco: this.clienteSelecionado!.endereco || '',
        observacoes: this.clienteSelecionado!.observacoes || '',
        ativo: this.clienteSelecionado!.ativo
      }).subscribe({
        next: () => {
          this.clienteSelecionado = { ...this.clienteSelecionado!, cpfCnpj: cpf };
          this.criandoCliente = false;
          this.irParaStep2();
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.criandoCliente = false;
          this.erroCliente = err?.error?.message ?? 'Erro ao salvar CPF do cliente.';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.irParaStep2();
    }
  }

  private irParaStep2(): void {
    this.step = 2;
    this.veiculoSelecionado = null;
    this.modoNovoVeiculo = false;
    this.erroVeiculo = '';
    if (this.clienteSelecionado?.id) {
      this.carregandoVeiculos = true;
      this.api.getVeiculosByCliente(this.clienteSelecionado.id).subscribe({
        next: (vs) => {
          this.veiculosCliente = vs.filter(v => v.ativo);
          this.carregandoVeiculos = false;
          if (this.veiculosCliente.length === 0) this.modoNovoVeiculo = true;
          this.cdr.detectChanges();
        },
        error: () => { this.carregandoVeiculos = false; this.cdr.detectChanges(); }
      });
    } else {
      this.veiculosCliente = [];
      this.modoNovoVeiculo = true;
    }
  }

  // ─── Step 2 ──────────────────────────────────────────────────────────────────

  selecionarVeiculo(v: Veiculo): void {
    this.veiculoSelecionado = this.veiculoSelecionado?.id === v.id ? null : v;
    this.modoNovoVeiculo = false;
    this.erroVeiculo = '';
    this.cdr.detectChanges();
  }

  ativarNovoVeiculo(): void {
    this.veiculoSelecionado = null;
    this.modoNovoVeiculo = true;
    this.novoVeiculo = { placa: '', marca: '', modelo: '', ano: new Date().getFullYear(), cor: '' };
    this.erroVeiculo = '';
  }

  get step2Valido(): boolean {
    if (this.veiculoSelecionado) return true;
    if (this.modoNovoVeiculo)
      return !!this.novoVeiculo.placa.trim() && !!this.novoVeiculo.marca.trim() && !!this.novoVeiculo.modelo.trim();
    return false;
  }

  // ─── Step 2 → 3 ─────────────────────────────────────────────────────────────

  avancarStep2(): void {
    this.erroVeiculo = '';
    if (!this.step2Valido) {
      this.erroVeiculo = this.modoNovoVeiculo
        ? 'Preencha placa, marca e modelo.'
        : 'Selecione um veículo ou adicione um novo.';
      return;
    }

    if (this.modoNovoVeiculo) {
      const clienteId = this.clienteSelecionado!.id;
      this.criandoVeiculo = true;
      this.api.createVeiculo({
        clienteId,
        placa: this.novoVeiculo.placa.replace(/[-\s]/g, '').toUpperCase(),
        marca: this.novoVeiculo.marca.trim(),
        modelo: this.novoVeiculo.modelo.trim(),
        ano: this.novoVeiculo.ano,
        cor: this.novoVeiculo.cor
      }).subscribe({
        next: (v) => {
          this.veiculoSelecionado = v;
          this.veiculosCliente = [...this.veiculosCliente, v];
          this.modoNovoVeiculo = false;
          this.criandoVeiculo = false;
          this.step = 3;
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.criandoVeiculo = false;
          this.erroVeiculo = err?.error?.message ?? 'Erro ao cadastrar veículo.';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.step = 3;
    }
  }

  // ─── Step 3 ──────────────────────────────────────────────────────────────────

  salvar(): void {
    if (this.salvando) return;
    this.erroAgendamento = '';
    if (!this.tipoServico.trim()) { this.erroAgendamento = 'Tipo de serviço é obrigatório.'; return; }
    if (!this.dataDesejada) { this.erroAgendamento = 'Data é obrigatória.'; return; }
    if (!this.horarioDesejado) { this.erroAgendamento = 'Horário é obrigatório.'; return; }

    const cliente = this.clienteSelecionado;
    const veiculo = this.veiculoSelecionado;

    if (!this.modoEdicao && (!cliente || !veiculo)) {
      this.erroAgendamento = 'Cliente e veículo são obrigatórios.';
      return;
    }

    this.salvando = true;

    if (this.modoEdicao && this.agendamento) {
      const a = this.agendamento;
      const payload: EditarAgendamentoPayload = {
        nome: cliente?.nome ?? a.nome,
        cpf: (cliente?.cpfCnpj ?? a.cpf).replace(/\D/g, ''),
        telefone: cliente?.telefone ?? a.telefone,
        whatsApp: (cliente?.whatsapp ?? a.whatsApp) || (cliente?.telefone ?? a.telefone),
        placa: veiculo?.placa ?? a.placa,
        marca: veiculo?.marca ?? a.marca,
        modelo: veiculo?.modelo ?? a.modelo,
        tipoServico: this.tipoServico,
        descricaoProblema: this.descricaoProblema,
        dataDesejada: this.dataDesejada,
        horarioDesejado: this.horarioDesejado,
        horarioFim: this.horarioFim,
        observacoes: this.observacoes,
        status: this.status
      };
      this.api.editarAgendamento(a.id, payload).subscribe({
        next: (ag) => { this.salvando = false; this.salvo.emit(ag); },
        error: (err) => { this.salvando = false; this.erroAgendamento = err?.error?.message ?? 'Erro ao salvar.'; this.cdr.detectChanges(); }
      });
    } else {
      const payload: CreateAgendamentoPayload = {
        nome: cliente!.nome,
        cpf: cliente!.cpfCnpj.replace(/\D/g, ''),
        telefone: cliente!.telefone,
        whatsApp: cliente!.whatsapp || cliente!.telefone,
        placa: veiculo!.placa,
        marca: veiculo!.marca,
        modelo: veiculo!.modelo,
        tipoServico: this.tipoServico,
        descricaoProblema: this.descricaoProblema,
        dataDesejada: this.dataDesejada,
        horarioDesejado: this.horarioDesejado,
        horarioFim: this.horarioFim,
        observacoes: this.observacoes,
        criadoInternamente: true
      };
      this.api.criarAgendamento(payload).subscribe({
        next: (ag) => { this.salvando = false; this.salvo.emit(ag); },
        error: (err) => { this.salvando = false; this.erroAgendamento = err?.error?.message ?? 'Erro ao criar agendamento.'; this.cdr.detectChanges(); }
      });
    }
  }

  // ─── Navegação livre ─────────────────────────────────────────────────────────

  irParaStep(s: 1 | 2 | 3): void {
    if (s === 1) { this.step = 1; return; }
    if (s === 2 && this.clienteSelecionado) { this.irParaStep2(); return; }
    if (s === 3 && this.clienteSelecionado && this.veiculoSelecionado) { this.step = 3; return; }
  }

  get stepPassado(): { step1: boolean; step2: boolean } {
    return {
      step1: !!this.clienteSelecionado,
      step2: !!this.veiculoSelecionado
    };
  }

  // ─── Edição flat ─────────────────────────────────────────────────────────────

  private preencherEdicao(a: Agendamento): void {
    this.tipoServico = a.tipoServico;
    this.descricaoProblema = a.descricaoProblema;
    this.dataDesejada = a.dataDesejada?.substring(0, 10) ?? '';
    this.horarioDesejado = a.horarioDesejado;
    this.horarioFim = a.horarioFim ?? '';
    this.observacoes = a.observacoes;
    this.status = a.status;

    if (a.clienteId) {
      this.clienteSelecionado = {
        id: a.clienteId, nome: a.nome, telefone: a.telefone,
        whatsapp: a.whatsApp, cpfCnpj: a.cpf, endereco: '', observacoes: '',
        ativo: true, createdAt: ''
      } as Cliente;
    }
    if (a.veiculoId) {
      this.veiculoSelecionado = {
        id: a.veiculoId, placa: a.placa, marca: a.marca, modelo: a.modelo,
        clienteId: a.clienteId ?? 0, ano: 0, cor: '', quilometragemAtual: 0,
        observacoes: '', ativo: true, createdAt: ''
      } as Veiculo;
    }
  }

  // ─── Utils ───────────────────────────────────────────────────────────────────

  fechar(): void { this.fechado.emit(); }

  formatarCpf(cpf: string): string {
    const d = cpf.replace(/\D/g, '');
    if (d.length !== 11) return cpf;
    return `${d.slice(0,3)}.${d.slice(3,6)}.${d.slice(6,9)}-${d.slice(9)}`;
  }
}
