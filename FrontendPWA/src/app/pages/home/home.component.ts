import { Component, AfterViewInit, ElementRef, Inject, NgZone, ChangeDetectorRef, PLATFORM_ID } from '@angular/core';
import { CommonModule, CurrencyPipe, isPlatformBrowser } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService, ServicoPublico, ManutencaoPublica, SolicitacaoAgendamento, PixPublicoResponse } from '../../core/api';
import { PixModalComponent } from '../../components/pix-modal/pix-modal.component';
import { PublicHeaderComponent } from '../../shared/public-header/public-header.component';

type AbaConsulta = 'servicos' | 'ordens' | 'manutencoes' | 'historico';
type TipoInput = 'cpf' | 'placa';

interface EstadoConsulta {
  input: string;
  tipoInput: TipoInput;
  carregando: boolean;
  erro: string;
  consultou: boolean;
}

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: [
    './home.component.scss',
    './home-agendamento.component.scss',
    './home-consulta.component.scss',
    './home-brand-responsive.component.scss'
  ],
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, CurrencyPipe, PixModalComponent, PublicHeaderComponent]
})
export class HomeComponent implements AfterViewInit {

  statClientes = 0;
  statAnos = 0;
  statGarantia = 0;

  abaSelecionada: AbaConsulta = 'servicos';

  estados: Record<AbaConsulta, EstadoConsulta> = {
    servicos:   { input: '', tipoInput: 'cpf',   carregando: false, erro: '', consultou: false },
    ordens:     { input: '', tipoInput: 'cpf',   carregando: false, erro: '', consultou: false },
    manutencoes:{ input: '', tipoInput: 'cpf',   carregando: false, erro: '', consultou: false },
    historico:  { input: '', tipoInput: 'placa', carregando: false, erro: '', consultou: false },
  };

  resultadosServicos: ServicoPublico[] = [];
  resultadosOrdens: ServicoPublico[] = [];
  resultadosManutencoes: ManutencaoPublica[] = [];
  resultadosHistorico: ManutencaoPublica[] = [];

  constructor(
    private api: ApiService,
    private ngZone: NgZone,
    private cdr: ChangeDetectorRef,
    private el: ElementRef,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  ngAfterViewInit(): void {
    if (!isPlatformBrowser(this.platformId)) return;
    this.iniciarContadorStats();
    this.revelarElementos('.differential-card', { stagger: true, threshold: 0.15 });
    this.revelarElementos('.info-item', { stagger: true });
    this.revelarElementos('.contact-map');
    this.revelarElementos('.consulta-header');
    this.revelarElementos('.contact-hours');
  }

  private iniciarContadorStats(): void {
    const statsEl = this.el.nativeElement.querySelector('.hero-stats');
    if (!statsEl) return;

    let iniciou = false;
    const executar = () => {
      if (iniciou) return;
      iniciou = true;
      this.animarContador(0, 500, 1800, v => { this.statClientes = v; this.cdr.detectChanges(); });
      this.animarContador(0, 10,  1200, v => { this.statAnos = v;      this.cdr.detectChanges(); });
      this.animarContador(0, 100, 1500, v => { this.statGarantia = v;  this.cdr.detectChanges(); });
    };

    const observer = new IntersectionObserver(entries => {
      if (entries[0].isIntersecting) {
        observer.disconnect();
        executar();
      }
    }, { threshold: 0 });
    observer.observe(statsEl);

    setTimeout(executar, 1000);
  }

  private revelarElementos(seletor: string, opcoes: { stagger?: boolean; threshold?: number } = {}): void {
    const elementos = this.el.nativeElement.querySelectorAll(seletor);
    const observer = new IntersectionObserver(entries => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          const el = entry.target as HTMLElement;
          el.style.opacity = '1';
          el.style.transform = 'translateY(0)';
          observer.unobserve(el);
        }
      });
    }, { threshold: opcoes.threshold ?? 0.1 });
    elementos.forEach((elem: Element, i: number) => {
      const el = elem as HTMLElement;
      const delay = opcoes.stagger ? `${i * 0.1}s` : '0s';
      el.style.opacity = '0';
      el.style.transform = 'translateY(24px)';
      el.style.transition = `opacity 0.55s ease ${delay}, transform 0.55s ease ${delay}`;
      observer.observe(el);
    });
  }

  private animarContador(inicio: number, fim: number, duracao: number, setter: (v: number) => void): void {
    const startTime = performance.now();
    const step = (now: number) => {
      const progress = Math.min((now - startTime) / duracao, 1);
      const eased = 1 - Math.pow(1 - progress, 3);
      setter(Math.round(inicio + (fim - inicio) * eased));
      if (progress < 1) requestAnimationFrame(step);
    };
    requestAnimationFrame(step);
  }

  selecionarAba(aba: AbaConsulta): void {
    this.abaSelecionada = aba;
  }

  // ─── Máscara CPF ────────────────────────────────────────────────────────────

  aplicarMascaraCpf(evento: Event, aba: AbaConsulta): void {
    const input = evento.target as HTMLInputElement;
    let v = input.value.replace(/\D/g, '').slice(0, 11);
    if (v.length > 9) v = v.slice(0,3) + '.' + v.slice(3,6) + '.' + v.slice(6,9) + '-' + v.slice(9);
    else if (v.length > 6) v = v.slice(0,3) + '.' + v.slice(3,6) + '.' + v.slice(6);
    else if (v.length > 3) v = v.slice(0,3) + '.' + v.slice(3);
    input.value = v;
    this.estados[aba].input = v;
  }

  aplicarMascaraPlaca(evento: Event, aba: AbaConsulta): void {
    const input = evento.target as HTMLInputElement;
    let v = input.value.replace(/[^A-Za-z0-9]/g, '').toUpperCase().slice(0, 7);
    if (v.length > 3) v = v.slice(0,3) + '-' + v.slice(3);
    input.value = v;
    this.estados[aba].input = v;
  }

  // ─── Validações ─────────────────────────────────────────────────────────────

  private cpfLimpo(cpf: string): string {
    return cpf.replace(/\D/g, '');
  }

  private placaLimpa(placa: string): string {
    return placa.replace(/[^A-Za-z0-9]/g, '').toUpperCase();
  }

  private validarCpf(cpf: string): boolean {
    const n = this.cpfLimpo(cpf);
    if (n.length !== 11 || /^(\d)\1+$/.test(n)) return false;
    let soma = 0;
    for (let i = 0; i < 9; i++) soma += +n[i] * (10 - i);
    let r = (soma * 10) % 11;
    if (r === 10 || r === 11) r = 0;
    if (r !== +n[9]) return false;
    soma = 0;
    for (let i = 0; i < 10; i++) soma += +n[i] * (11 - i);
    r = (soma * 10) % 11;
    if (r === 10 || r === 11) r = 0;
    return r === +n[10];
  }

  private validarPlaca(placa: string): boolean {
    const p = this.placaLimpa(placa);
    return /^[A-Z]{3}[0-9]{4}$/.test(p) || /^[A-Z]{3}[0-9][A-Z][0-9]{2}$/.test(p);
  }

  // ─── Consultas ──────────────────────────────────────────────────────────────

  consultar(): void {
    const estado = this.estados[this.abaSelecionada];
    estado.erro = '';

    if (this.abaSelecionada === 'servicos') this.consultarServicos();
    else if (this.abaSelecionada === 'ordens') this.consultarOrdens();
    else if (this.abaSelecionada === 'manutencoes') this.consultarManutencoes();
    else if (this.abaSelecionada === 'historico') this.consultarHistorico();
  }

  private consultarServicos(): void {
    const estado = this.estados.servicos;
    if (!this.validarCpf(estado.input)) {
      estado.erro = 'CPF inválido. Verifique e tente novamente.';
      return;
    }
    estado.carregando = true;
    this.api.consultarServicosPorCpf(this.cpfLimpo(estado.input)).subscribe({
      next: (dados) => {
        this.resultadosServicos = dados;
        estado.consultou = true;
        estado.carregando = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        estado.erro = err?.error?.message ?? 'Erro ao consultar. Tente novamente.';
        estado.carregando = false;
        this.cdr.detectChanges();
      }
    });
  }

  private consultarOrdens(): void {
    const estado = this.estados.ordens;
    if (estado.tipoInput === 'cpf') {
      if (!this.validarCpf(estado.input)) {
        estado.erro = 'CPF inválido. Verifique e tente novamente.';
        return;
      }
      estado.carregando = true;
      this.api.consultarOrdensPorCpf(this.cpfLimpo(estado.input)).subscribe({
        next: (dados) => {
          this.resultadosOrdens = dados;
          estado.consultou = true;
          estado.carregando = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          estado.erro = err?.error?.message ?? 'Erro ao consultar. Tente novamente.';
          estado.carregando = false;
          this.cdr.detectChanges();
        }
      });
    } else {
      if (!this.validarPlaca(estado.input)) {
        estado.erro = 'Placa inválida. Formatos aceitos: ABC-1234 ou ABC1D23.';
        return;
      }
      estado.carregando = true;
      this.api.consultarOrdensPorPlaca(this.placaLimpa(estado.input)).subscribe({
        next: (dados) => {
          this.resultadosOrdens = dados;
          estado.consultou = true;
          estado.carregando = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          estado.erro = err?.error?.message ?? 'Erro ao consultar. Tente novamente.';
          estado.carregando = false;
          this.cdr.detectChanges();
        }
      });
    }
  }

  private consultarManutencoes(): void {
    const estado = this.estados.manutencoes;
    if (estado.tipoInput === 'cpf') {
      if (!this.validarCpf(estado.input)) {
        estado.erro = 'CPF inválido. Verifique e tente novamente.';
        return;
      }
      estado.carregando = true;
      this.api.consultarManutencoesPorCpf(this.cpfLimpo(estado.input)).subscribe({
        next: (dados) => {
          this.resultadosManutencoes = dados;
          estado.consultou = true;
          estado.carregando = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          estado.erro = err?.error?.message ?? 'Erro ao consultar. Tente novamente.';
          estado.carregando = false;
          this.cdr.detectChanges();
        }
      });
    } else {
      if (!this.validarPlaca(estado.input)) {
        estado.erro = 'Placa inválida. Formatos aceitos: ABC-1234 ou ABC1D23.';
        return;
      }
      estado.carregando = true;
      this.api.consultarManutencoesPorPlaca(this.placaLimpa(estado.input)).subscribe({
        next: (dados) => {
          this.resultadosManutencoes = dados;
          estado.consultou = true;
          estado.carregando = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          estado.erro = err?.error?.message ?? 'Erro ao consultar. Tente novamente.';
          estado.carregando = false;
          this.cdr.detectChanges();
        }
      });
    }
  }

  private consultarHistorico(): void {
    const estado = this.estados.historico;
    if (!this.validarPlaca(estado.input)) {
      estado.erro = 'Placa inválida. Formatos aceitos: ABC-1234 ou ABC1D23.';
      return;
    }
    estado.carregando = true;
    this.api.consultarHistoricoPorPlaca(this.placaLimpa(estado.input)).subscribe({
      next: (dados) => {
        this.resultadosHistorico = dados;
        estado.consultou = true;
        estado.carregando = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        estado.erro = err?.error?.message ?? 'Erro ao consultar. Tente novamente.';
        estado.carregando = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ─── CSS helpers ────────────────────────────────────────────────────────────

  badgeServico(statusId: number): string {
    const map: Record<number, string> = {
      1: 'badge-aberto', 2: 'badge-andamento', 3: 'badge-peca',
      4: 'badge-finalizado', 5: 'badge-cancelado'
    };
    return map[statusId] ?? '';
  }

  badgeManutencao(statusId: number): string {
    const map: Record<number, string> = {
      1: 'badge-emdia', 2: 'badge-proxima', 3: 'badge-vencida',
      4: 'badge-realizada', 5: 'badge-cancelado'
    };
    return map[statusId] ?? '';
  }

  get estadoAtual(): EstadoConsulta {
    return this.estados[this.abaSelecionada];
  }

  trocarTipoInput(tipo: TipoInput): void {
    const estado = this.estados[this.abaSelecionada];
    estado.tipoInput = tipo;
    estado.input = '';
    estado.erro = '';
    estado.consultou = false;
  }

  // ─── PIX Público ────────────────────────────────────────────────────────────

  pixModalVisivel = false;
  pixDados: PixPublicoResponse | null = null;
  pixCarregandoId: number | null = null;
  pixErro = '';

  abrirPixServico(s: ServicoPublico): void {
    this.pixCarregandoId = s.id;
    this.pixErro = '';
    this.api.gerarPixServico(s.id).subscribe({
      next: (dados) => {
        this.pixDados = dados;
        this.pixModalVisivel = true;
        this.pixCarregandoId = null;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.pixErro = err?.error?.message ?? 'Erro ao gerar PIX. Tente novamente.';
        this.pixCarregandoId = null;
        this.cdr.detectChanges();
      }
    });
  }

  fecharPixModal(): void {
    this.pixModalVisivel = false;
    this.pixDados = null;
  }

  // ─── Agendamento Público ─────────────────────────────────────────────────────

  // ─── Modal de Agendamento ───────────────────────────────────────────────────
  modalAgendamentoAberto = false;

  abrirModalAgendamento(): void {
    this.agStep = 1;
    this.resetarAgendamento();
    this.modalAgendamentoAberto = true;
  }

  fecharModalAgendamento(): void {
    this.modalAgendamentoAberto = false;
    if (this.agStep === 'sucesso') this.agStep = 1;
  }

  // ─── Etapa 1: dados mínimos ─────────────────────────────────────────────────
  agStep: 1 | 2 | 'sucesso' = 1;
  agEnviando = false;
  agErro = '';
  agIdCriado: number | null = null;

  ag1 = { nome: '', cpf: '', tipoServico: '', dataDesejada: '', horarioDesejado: '' };

  // ─── Etapa 2: dados complementares (opcionais) ───────────────────────────────
  ag2 = { nome: '', telefone: '', whatsApp: '', placa: '', marca: '', modelo: '', descricaoProblema: '', observacoes: '' };
  ag2Enviando = false;
  ag2Sucesso = false;
  ag2Erro = '';
  clienteEncontrado = false;

  aplicarMascaraTelefoneForm(evento: Event): void {
    const input = evento.target as HTMLInputElement;
    let v = input.value.replace(/\D/g, '').slice(0, 11);
    if (v.length > 10) v = `(${v.slice(0,2)}) ${v.slice(2,7)}-${v.slice(7)}`;
    else if (v.length > 6) v = `(${v.slice(0,2)}) ${v.slice(2,6)}-${v.slice(6)}`;
    else if (v.length > 2) v = `(${v.slice(0,2)}) ${v.slice(2)}`;
    else if (v.length > 0) v = `(${v}`;
    input.value = v;
    this.ag2.telefone = v;
  }

  private formatarTelefone(tel: string): string {
    if (!tel) return '';
    const v = tel.replace(/\D/g, '').slice(0, 11);
    if (v.length > 10) return `(${v.slice(0,2)}) ${v.slice(2,7)}-${v.slice(7)}`;
    if (v.length > 6) return `(${v.slice(0,2)}) ${v.slice(2,6)}-${v.slice(6)}`;
    if (v.length > 2) return `(${v.slice(0,2)}) ${v.slice(2)}`;
    return v;
  }

  aplicarMascaraCpfForm(evento: Event): void {
    const input = evento.target as HTMLInputElement;
    let v = input.value.replace(/\D/g, '').slice(0, 11);
    if (v.length > 9) v = v.slice(0,3)+'.'+v.slice(3,6)+'.'+v.slice(6,9)+'-'+v.slice(9);
    else if (v.length > 6) v = v.slice(0,3)+'.'+v.slice(3,6)+'.'+v.slice(6);
    else if (v.length > 3) v = v.slice(0,3)+'.'+v.slice(3);
    input.value = v;
    this.ag1.cpf = v;
  }

  aplicarMascaraPlacaForm(evento: Event): void {
    const input = evento.target as HTMLInputElement;
    let v = input.value.replace(/[^A-Za-z0-9]/g,'').toUpperCase().slice(0,7);
    if (v.length > 3) v = v.slice(0,3)+'-'+v.slice(3);
    input.value = v;
    this.ag2.placa = v;
  }

  get horariosDisponiveis(): string[] {
    if (!this.ag1.dataDesejada) return [];
    const dia = new Date(this.ag1.dataDesejada + 'T00:00:00').getDay();
    if (dia === 0) return [];
    const manha = ['08:00', '09:00', '10:00', '11:00'];
    if (dia === 6) return manha;
    return [...manha, '13:30', '14:00', '15:00', '16:00', '17:00'];
  }

  get domingoSelecionado(): boolean {
    if (!this.ag1.dataDesejada) return false;
    return new Date(this.ag1.dataDesejada + 'T00:00:00').getDay() === 0;
  }

  onDataAgendamentoChange(): void {
    if (this.ag1.horarioDesejado && !this.horariosDisponiveis.includes(this.ag1.horarioDesejado)) {
      this.ag1.horarioDesejado = '';
    }
  }

  async buscarClientePorCpf(): Promise<void> {
    const cpf = this.ag1.cpf.replace(/\D/g,'');
    if (cpf.length !== 11) return;
    try {
      const r = await firstValueFrom(this.api.verificarCpf(cpf));
      if (r.encontrado) {
        if (!this.ag1.nome) this.ag1.nome = r.nome;
        this.ag2.telefone = this.formatarTelefone(r.telefone);
        this.ag2.whatsApp = this.formatarTelefone(r.whatsApp);
        this.clienteEncontrado = true;
        this.cdr.detectChanges();
      }
    } catch { /* silencioso */ }
  }

  async enviarEtapa1(): Promise<void> {
    if (this.agEnviando) return;
    const cpfLimpo = this.ag1.cpf.replace(/\D/g,'');
    if (!this.ag1.nome.trim()) {
      this.agErro = 'Informe seu nome.';
      return;
    }
    if (cpfLimpo.length !== 11 || !this.validarCpf(this.ag1.cpf)) {
      this.agErro = 'Informe um CPF válido.';
      return;
    }
    if (!this.ag1.tipoServico || !this.ag1.dataDesejada) {
      this.agErro = 'Selecione o tipo de serviço e a data desejada.';
      return;
    }
    this.agEnviando = true;
    this.agErro = '';
    const payload: SolicitacaoAgendamento = {
      cpf: cpfLimpo,
      tipoServico: this.ag1.tipoServico,
      dataDesejada: this.ag1.dataDesejada,
      horarioDesejado: this.ag1.horarioDesejado,
      nome: this.ag1.nome,
      telefone: this.ag2.telefone,
      whatsApp: this.ag2.whatsApp,
      placa: '', marca: '', modelo: '', descricaoProblema: '', observacoes: ''
    };
    try {
      const res = await firstValueFrom(this.api.solicitarAgendamento(payload));
      this.agIdCriado = res.id;
      this.agStep = 2;
    } catch (err: any) {
      this.agErro = err?.error?.message ?? 'Erro ao enviar. Tente novamente.';
    } finally {
      this.agEnviando = false;
      this.cdr.detectChanges();
    }
  }

  pularEtapa2(): void {
    this.agStep = 'sucesso';
    this.resetarAgendamento();
  }

  async enviarEtapa2(): Promise<void> {
    if (!this.agIdCriado) { this.agStep = 'sucesso'; return; }
    if (this.ag2Enviando) return;
    this.ag2Enviando = true;
    this.ag2Erro = '';
    const payload: SolicitacaoAgendamento = {
      cpf: this.ag1.cpf.replace(/\D/g,''),
      tipoServico: this.ag1.tipoServico,
      dataDesejada: this.ag1.dataDesejada,
      horarioDesejado: this.ag1.horarioDesejado,
      nome: this.ag1.nome,
      telefone: this.ag2.telefone,
      whatsApp: this.ag2.whatsApp,
      placa: this.ag2.placa.replace(/[^A-Za-z0-9]/g,'').toUpperCase(),
      marca: this.ag2.marca,
      modelo: this.ag2.modelo,
      descricaoProblema: this.ag2.descricaoProblema,
      observacoes: this.ag2.observacoes
    };
    try {
      await firstValueFrom(this.api.complementarAgendamento(this.agIdCriado, payload));
      this.agStep = 'sucesso';
      this.resetarAgendamento();
    } catch (err: any) {
      this.ag2Erro = err?.error?.message ?? 'Erro ao enviar. Tente novamente.';
    } finally {
      this.ag2Enviando = false;
      this.cdr.detectChanges();
    }
  }

  novoAgendamento(): void {
    this.agStep = 1;
    this.resetarAgendamento();
  }

  private resetarAgendamento(): void {
    this.ag1 = { nome: '', cpf: '', tipoServico: '', dataDesejada: '', horarioDesejado: '' };
    this.ag2 = { nome: '', telefone: '', whatsApp: '', placa: '', marca: '', modelo: '', descricaoProblema: '', observacoes: '' };
    this.agIdCriado = null;
    this.clienteEncontrado = false;
    this.ag2Sucesso = false;
  }

}
