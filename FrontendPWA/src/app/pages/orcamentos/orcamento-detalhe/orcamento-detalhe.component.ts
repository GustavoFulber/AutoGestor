import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, Inject, DestroyRef, inject } from '@angular/core';
import { CommonModule, isPlatformBrowser, Location } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ApiService } from '../../../core/api';
import { Orcamento, ItemServicoOrcamento, ItemPecaOrcamento, StatusOrcamento, STATUS_ORCAMENTO_LABELS, STATUS_ORCAMENTO_CLASSES } from '../../../core/models/orcamento';
import { Cliente } from '../../../core/models/cliente';
import { Veiculo } from '../../../core/models/veiculo';
import { EmpresaConfiguracao } from '../../../core/models/empresa-configuracao';
import { PecaBase, TipoServico } from '../../../core/models/catalogo';

interface ItemForm {
  id?: number;
  descricao: string;
  referencia?: string;
  quantidade: number;
  valorUnitario: number;
  observacao: string;
}

interface ConversaoForm {
  clienteId?: number;
  veiculoId?: number;
  nomeCliente: string;
  cpfCnpjCliente: string;
  telefoneCliente: string;
  placa: string;
  marcaVeiculo: string;
  modeloVeiculo: string;
  anoVeiculo?: number;
}

@Component({
  selector: 'app-orcamento-detalhe',
  templateUrl: './orcamento-detalhe.component.html',
  styleUrls: [
    './orcamento-detalhe-print.component.scss',
    './orcamento-detalhe.component.scss',
    './orcamento-detalhe-itens.component.scss',
    './orcamento-detalhe-acoes.component.scss',
    './orcamento-detalhe-modais.component.scss'
  ],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule]
})
export class OrcamentoDetalheComponent implements OnInit {
  orcamento: Orcamento | null = null;
  carregando = true;
  salvando = false;
  erro = '';
  mensagemSucesso = '';
  isNovo = false;

  StatusOrcamento = StatusOrcamento;
  statusLabels = STATUS_ORCAMENTO_LABELS;
  statusClasses = STATUS_ORCAMENTO_CLASSES;

  // Form principal
  form = {
    clienteId: undefined as number | undefined,
    nomeCliente: '',
    cpfCnpjCliente: '',
    telefoneCliente: '',
    veiculoId: undefined as number | undefined,
    placa: '',
    marcaVeiculo: '',
    modeloVeiculo: '',
    anoVeiculo: undefined as number | undefined,
    dataValidade: '',
    formasPagamento: [] as string[],
    observacaoCliente: '',
    observacaoInterna: '',
    desconto: 0
  };

  formasPagamentoOpcoes = [
    'Pix', 'Cartão de crédito', 'Cartão de débito', 'Dinheiro', 'Transferência', 'A combinar'
  ];

  // Listas de clientes e veículos para seleção
  clientes: Cliente[] = [];
  veiculos: Veiculo[] = [];
  veiculosDoCliente: Veiculo[] = [];
  carregandoClientes = false;
  carregandoVeiculos = false;

  // Modais de item
  modalServicoAberto = false;
  modalPecaAberto = false;
  itemServicoForm: ItemForm = this.itemVazio();
  itemPecaForm: ItemForm = this.itemVazioComRef();
  editandoItemServico: ItemServicoOrcamento | null = null;
  editandoItemPeca: ItemPecaOrcamento | null = null;
  salvandoItem = false;

  // Modal de aprovação
  modalAprovacaoAberto = false;

  // Modal de conversão em OS
  modalConversaoAberto = false;
  conversaoForm: ConversaoForm = this.conversaoVazia();
  convertendo = false;

  // Modal de PDF
  modalPdfAberto = false;

  // Empresa
  empresa: EmpresaConfiguracao | null = null;

  // Autocomplete peça
  sugestoesPeca: PecaBase[] = [];
  buscandoPeca = false;
  private _debounceTimerPeca: any;

  // Autocomplete serviço
  sugestoesServico: TipoServico[] = [];
  buscandoServico = false;
  private _debounceTimerServico: any;

  gerandoPDF = false;
  gerandoPNG = false;

  modalManutencaoAberto = false;
  formManutencao = { tipoManutencao: '', periodicidadeDias: 180, intervaloKm: 5000, kmAvisoAntecipado: 1000, dataUltimaManutencao: '' };
  salvandoManutencao = false;

  private destroyRef = inject(DestroyRef);

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private location: Location,
    private api: ApiService,
    private cdr: ChangeDetectorRef,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    this.isNovo = !id;

    this.api.getEmpresaConfiguracao()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (e) => this.empresa = e,
        error: () => {}
      });

    if (this.isNovo) {
      this.iniciarNovo();
    } else {
      this.carregarOrcamento(Number(id));
    }

    this.carregarClientes();
  }

  iniciarNovo(): void {
    const hoje = new Date();
    const validade = new Date(hoje);
    validade.setDate(validade.getDate() + 30);
    this.form.dataValidade = this.formatarDateInput(validade);
    this.orcamento = null;
    this.carregando = false;
    this.cdr.detectChanges();
  }

  carregarOrcamento(id: number): void {
    this.carregando = true;
    this.api.getOrcamento(id).subscribe({
      next: (o) => {
        this.orcamento = o;
        this.preencherFormulario(o);
        if (o.clienteId) this.carregarVeiculosDoCliente(o.clienteId);
        this.carregando = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.erro = 'Não foi possível carregar o orçamento.';
        this.carregando = false;
        this.cdr.detectChanges();
      }
    });
  }

  preencherFormulario(o: Orcamento): void {
    this.form.clienteId = o.clienteId;
    this.form.nomeCliente = o.nomeCliente;
    this.form.cpfCnpjCliente = this.formatarCpfCnpj(o.cpfCnpjCliente);
    this.form.telefoneCliente = this.formatarTelefone(o.telefoneCliente);
    this.form.veiculoId = o.veiculoId;
    this.form.placa = o.placa;
    this.form.marcaVeiculo = o.marcaVeiculo;
    this.form.modeloVeiculo = o.modeloVeiculo;
    this.form.anoVeiculo = o.anoVeiculo;
    this.form.dataValidade = o.dataValidade ? o.dataValidade.substring(0, 10) : '';
    this.form.formasPagamento = o.formasPagamento ? o.formasPagamento.split(',').map(f => f.trim()) : [];
    this.form.observacaoCliente = o.observacaoCliente;
    this.form.observacaoInterna = o.observacaoInterna;
    this.form.desconto = o.desconto;
  }

  carregarClientes(): void {
    this.carregandoClientes = true;
    this.api.getClientes(true)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (lista) => {
          this.clientes = lista;
          this.carregandoClientes = false;
          this.cdr.detectChanges();
        },
        error: () => {
          this.carregandoClientes = false;
          this.cdr.detectChanges();
        }
      });
  }

  onClienteSelecionado(clienteIdStr: string): void {
    const clienteId = clienteIdStr ? +clienteIdStr : undefined;
    this.form.clienteId = clienteId;

    if (clienteId) {
      const cliente = this.clientes.find(c => c.id === clienteId);
      if (cliente) {
        this.form.nomeCliente = cliente.nome;
        this.form.cpfCnpjCliente = this.formatarCpfCnpj(cliente.cpfCnpj);
        this.form.telefoneCliente = this.formatarTelefone(cliente.whatsapp || cliente.telefone);
      }
      this.carregarVeiculosDoCliente(clienteId);
    } else {
      this.veiculosDoCliente = [];
    }
  }

  carregarVeiculosDoCliente(clienteId: number): void {
    this.carregandoVeiculos = true;
    this.api.getVeiculosByCliente(clienteId).subscribe({
      next: (lista) => {
        this.veiculosDoCliente = lista;
        this.carregandoVeiculos = false;
        this.cdr.detectChanges();
      },
      error: () => { this.carregandoVeiculos = false; this.cdr.detectChanges(); }
    });
  }

  onVeiculoSelecionado(veiculoIdStr: string): void {
    const veiculoId = veiculoIdStr ? +veiculoIdStr : undefined;
    this.form.veiculoId = veiculoId;

    if (veiculoId) {
      const veiculo = this.veiculosDoCliente.find(v => v.id === veiculoId);
      if (veiculo) {
        this.form.placa = veiculo.placa;
        this.form.marcaVeiculo = veiculo.marca;
        this.form.modeloVeiculo = veiculo.modelo;
        this.form.anoVeiculo = veiculo.ano;
      }
    }
  }

  toggleFormaPagamento(forma: string): void {
    const idx = this.form.formasPagamento.indexOf(forma);
    if (idx >= 0) {
      this.form.formasPagamento.splice(idx, 1);
    } else {
      this.form.formasPagamento.push(forma);
    }
  }

  isFormaSelected(forma: string): boolean {
    return this.form.formasPagamento.includes(forma);
  }

  private buildPayload() {
    return {
      clienteId: this.form.clienteId,
      nomeCliente: this.form.nomeCliente,
      cpfCnpjCliente: this.form.cpfCnpjCliente,
      telefoneCliente: this.form.telefoneCliente,
      veiculoId: this.form.veiculoId,
      placa: this.form.placa,
      marcaVeiculo: this.form.marcaVeiculo,
      modeloVeiculo: this.form.modeloVeiculo,
      anoVeiculo: this.form.anoVeiculo,
      dataValidade: this.form.dataValidade,
      formasPagamento: this.form.formasPagamento.join(', '),
      observacaoCliente: this.form.observacaoCliente,
      observacaoInterna: this.form.observacaoInterna,
      desconto: this.form.desconto
    };
  }

  private autoSalvarEAbrir(callback: () => void): void {
    if (this.salvando) return;
    this.salvando = true;
    this.api.createOrcamento(this.buildPayload()).subscribe({
      next: (salvo) => {
        this.orcamento = salvo;
        this.preencherFormulario(salvo);
        this.isNovo = false;
        this.salvando = false;
        this.location.replaceState(`/orcamentos/${salvo.id}`);
        this.cdr.detectChanges();
        callback();
      },
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao salvar orçamento.';
        this.salvando = false;
        this.cdr.detectChanges();
      }
    });
  }

  salvar(): void {
    if (this.salvando) return;
    this.salvando = true;
    this.erro = '';

    const req = this.isNovo
      ? this.api.createOrcamento(this.buildPayload())
      : this.api.updateOrcamento(this.orcamento!.id, this.buildPayload());

    req.subscribe({
      next: (salvo) => {
        if (this.isNovo) {
          this.router.navigate(['/orcamentos', salvo.id], { replaceUrl: true });
        } else {
          this.orcamento = salvo;
          this.preencherFormulario(salvo);
          this.exibirSucesso('Orçamento salvo com sucesso.');
        }
        this.salvando = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao salvar orçamento.';
        this.salvando = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── Itens de Serviço ───────────────────────────────────────────────────────

  itemVazio(): ItemForm {
    return { descricao: '', quantidade: 1, valorUnitario: 0, observacao: '' };
  }

  itemVazioComRef(): ItemForm {
    return { descricao: '', referencia: '', quantidade: 1, valorUnitario: 0, observacao: '' };
  }

  abrirModalServico(item?: ItemServicoOrcamento): void {
    if (this.isNovo && !this.orcamento) {
      this.autoSalvarEAbrir(() => this.abrirModalServico(item));
      return;
    }
    this.editandoItemServico = item ?? null;
    this.itemServicoForm = item
      ? { id: item.id, descricao: item.descricao, quantidade: item.quantidade, valorUnitario: item.valorUnitario, observacao: item.observacao }
      : this.itemVazio();
    this.modalServicoAberto = true;
  }

  fecharModalServico(): void {
    this.modalServicoAberto = false;
    this.editandoItemServico = null;
    this.itemServicoForm = this.itemVazio();
    this.sugestoesServico = [];
  }

  onDescricaoServicoChange(valor: string): void {
    this.itemServicoForm.descricao = valor;
    if (this._debounceTimerServico) clearTimeout(this._debounceTimerServico);
    if (!valor || valor.length < 2) { this.sugestoesServico = []; return; }
    this._debounceTimerServico = setTimeout(() => {
      this.buscandoServico = true;
      this.api.searchTiposServico(valor).subscribe({
        next: (lista) => { this.sugestoesServico = lista; this.buscandoServico = false; this.cdr.detectChanges(); },
        error: () => { this.buscandoServico = false; this.cdr.detectChanges(); }
      });
    }, 300);
  }

  selecionarSugestaoServico(tipo: TipoServico): void {
    this.itemServicoForm.descricao = tipo.nome;
    this.itemServicoForm.valorUnitario = tipo.valorPadrao || 0;
    this.itemServicoForm.observacao = tipo.observacaoPadrao || '';
    this.sugestoesServico = [];
  }

  salvarItemServico(): void {
    if (!this.orcamento) return;
    if (!this.itemServicoForm.descricao.trim()) { alert('Informe a descrição do serviço.'); return; }
    if (this.itemServicoForm.quantidade <= 0) { alert('A quantidade deve ser maior que zero.'); return; }

    this.salvandoItem = true;

    if (!this.editandoItemServico) {
      this.api.createTipoServico({
        nome: this.itemServicoForm.descricao.trim(),
        valorPadrao: this.itemServicoForm.valorUnitario,
        observacaoPadrao: this.itemServicoForm.observacao
      }).subscribe({ next: () => {}, error: () => {} });
    }

    const req = this.editandoItemServico
      ? this.api.updateItemServicoOrcamento(this.orcamento!.id, this.editandoItemServico.id, this.itemServicoForm)
      : this.api.addItemServicoOrcamento(this.orcamento!.id, this.itemServicoForm);

    req.subscribe({
      next: () => { this.fecharModalServico(); this.recarregar(); this.salvandoItem = false; this.cdr.detectChanges(); },
      error: (err) => { alert(err.error?.message || 'Erro ao salvar item.'); this.salvandoItem = false; this.cdr.detectChanges(); }
    });
  }

  removerItemServico(item: ItemServicoOrcamento): void {
    if (!this.orcamento || !confirm('Remover este serviço do orçamento?')) return;
    this.api.deleteItemServicoOrcamento(this.orcamento.id, item.id).subscribe({
      next: () => this.recarregar(),
      error: (err) => alert(err.error?.message || 'Erro ao remover item.')
    });
  }

  // ── Itens de Peça ─────────────────────────────────────────────────────────

  abrirModalPeca(item?: ItemPecaOrcamento): void {
    if (this.isNovo && !this.orcamento) {
      this.autoSalvarEAbrir(() => this.abrirModalPeca(item));
      return;
    }
    this.editandoItemPeca = item ?? null;
    this.itemPecaForm = item
      ? { id: item.id, descricao: item.descricao, referencia: item.referencia, quantidade: item.quantidade, valorUnitario: item.valorUnitario, observacao: item.observacao }
      : this.itemVazioComRef();
    this.modalPecaAberto = true;
  }

  fecharModalPeca(): void {
    this.modalPecaAberto = false;
    this.editandoItemPeca = null;
    this.itemPecaForm = this.itemVazioComRef();
    this.sugestoesPeca = [];
  }

  onDescricaoPecaChange(valor: string): void {
    this.itemPecaForm.descricao = valor;
    if (this._debounceTimerPeca) clearTimeout(this._debounceTimerPeca);
    if (!valor || valor.length < 2) { this.sugestoesPeca = []; return; }
    this._debounceTimerPeca = setTimeout(() => {
      this.buscandoPeca = true;
      this.api.searchPecasBase(valor).subscribe({
        next: (lista) => { this.sugestoesPeca = lista; this.buscandoPeca = false; this.cdr.detectChanges(); },
        error: () => { this.buscandoPeca = false; this.cdr.detectChanges(); }
      });
    }, 300);
  }

  selecionarSugestaoPeca(peca: PecaBase): void {
    this.itemPecaForm.descricao = peca.nome;
    this.itemPecaForm.referencia = peca.referencia || '';
    this.itemPecaForm.valorUnitario = peca.valorPadrao || 0;
    this.itemPecaForm.observacao = peca.observacaoPadrao || '';
    this.sugestoesPeca = [];
  }

  salvarItemPeca(): void {
    if (!this.orcamento) return;
    if (!this.itemPecaForm.descricao.trim()) { alert('Informe a descrição da peça.'); return; }
    if (this.itemPecaForm.quantidade <= 0) { alert('A quantidade deve ser maior que zero.'); return; }

    this.salvandoItem = true;

    if (!this.editandoItemPeca) {
      this.api.createPecaBase({
        nome: this.itemPecaForm.descricao.trim(),
        referencia: this.itemPecaForm.referencia || '',
        valorPadrao: this.itemPecaForm.valorUnitario,
        observacaoPadrao: this.itemPecaForm.observacao
      }).subscribe({ next: () => {}, error: () => {} });
    }

    const req = this.editandoItemPeca
      ? this.api.updateItemPecaOrcamento(this.orcamento!.id, this.editandoItemPeca.id, this.itemPecaForm)
      : this.api.addItemPecaOrcamento(this.orcamento!.id, this.itemPecaForm);

    req.subscribe({
      next: () => { this.fecharModalPeca(); this.recarregar(); this.salvandoItem = false; this.cdr.detectChanges(); },
      error: (err) => { alert(err.error?.message || 'Erro ao salvar item.'); this.salvandoItem = false; this.cdr.detectChanges(); }
    });
  }

  removerItemPeca(item: ItemPecaOrcamento): void {
    if (!this.orcamento || !confirm('Remover esta peça do orçamento?')) return;
    this.api.deleteItemPecaOrcamento(this.orcamento.id, item.id).subscribe({
      next: () => this.recarregar(),
      error: (err) => alert(err.error?.message || 'Erro ao remover item.')
    });
  }

  // ── Aprovar ───────────────────────────────────────────────────────────────

  abrirModalAprovacao(): void {
    this.modalAprovacaoAberto = true;
  }

  confirmarAprovacao(): void {
    if (!this.orcamento) return;
    this.api.aprovarOrcamento(this.orcamento.id).subscribe({
      next: (o) => {
        this.orcamento = o;
        this.modalAprovacaoAberto = false;
        this.exibirSucesso('Orçamento aprovado com sucesso!');
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.modalAprovacaoAberto = false;
        alert(err.error?.message || 'Erro ao aprovar orçamento.');
        this.cdr.detectChanges();
      }
    });
  }

  // ── Cancelar ──────────────────────────────────────────────────────────────

  cancelarOrcamento(): void {
    if (!this.orcamento || !confirm('Deseja cancelar este orçamento? Esta ação não pode ser desfeita.')) return;
    this.api.cancelarOrcamento(this.orcamento.id).subscribe({
      next: (o) => {
        this.orcamento = o;
        this.exibirSucesso('Orçamento cancelado.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao cancelar.');
        this.cdr.detectChanges();
      }
    });
  }

  // ── Converter em OS ───────────────────────────────────────────────────────

  abrirModalConversao(): void {
    if (!this.orcamento) return;

    if (this.orcamento.status === StatusOrcamento.ConvertidoEmOS && this.orcamento.ordemServicoId) {
      this.router.navigate(['/servicos', this.orcamento.ordemServicoId]);
      return;
    }

    this.conversaoForm = {
      clienteId: this.orcamento.clienteId,
      veiculoId: this.orcamento.veiculoId,
      nomeCliente: this.orcamento.nomeCliente,
      cpfCnpjCliente: this.orcamento.cpfCnpjCliente,
      telefoneCliente: this.orcamento.telefoneCliente,
      placa: this.orcamento.placa,
      marcaVeiculo: this.orcamento.marcaVeiculo,
      modeloVeiculo: this.orcamento.modeloVeiculo,
      anoVeiculo: this.orcamento.anoVeiculo
    };
    this.modalConversaoAberto = true;
  }

  conversaoVazia(): ConversaoForm {
    return { nomeCliente: '', cpfCnpjCliente: '', telefoneCliente: '', placa: '', marcaVeiculo: '', modeloVeiculo: '' };
  }

  confirmarConversao(): void {
    if (!this.orcamento) return;

    if (!this.conversaoForm.clienteId && !this.conversaoForm.nomeCliente.trim()) {
      alert('Para gerar a Ordem de Serviço, informe o cliente deste orçamento.');
      return;
    }

    if (!this.conversaoForm.veiculoId && !this.conversaoForm.placa.trim()) {
      alert('Para gerar a Ordem de Serviço, informe o veículo ou a placa.');
      return;
    }

    this.convertendo = true;
    this.api.converterOrcamentoEmOS(this.orcamento.id, this.conversaoForm).subscribe({
      next: (os) => {
        this.modalConversaoAberto = false;
        this.convertendo = false;
        this.cdr.detectChanges();
        alert('Ordem de Serviço criada com sucesso!');
        this.router.navigate(['/servicos', os.id]);
      },
      error: (err) => {
        this.convertendo = false;
        if (err.error?.jaConvertido && err.error?.ordemServicoId) {
          this.modalConversaoAberto = false;
          this.cdr.detectChanges();
          this.router.navigate(['/servicos', err.error.ordemServicoId]);
          return;
        }
        alert(err.error?.message || 'Erro ao converter em OS.');
        this.cdr.detectChanges();
      }
    });
  }

  onConversaoClienteSelecionado(idStr: string): void {
    const id = idStr ? +idStr : undefined;
    this.conversaoForm.clienteId = id;
    if (id) {
      const c = this.clientes.find(c => c.id === id);
      if (c) {
        this.conversaoForm.nomeCliente = c.nome;
        this.conversaoForm.cpfCnpjCliente = c.cpfCnpj;
        this.conversaoForm.telefoneCliente = this.formatarTelefone(c.whatsapp || c.telefone);
      }
      this.carregarVeiculosConversao(id);
    }
  }

  veiculosConversao: Veiculo[] = [];
  carregarVeiculosConversao(clienteId: number): void {
    this.api.getVeiculosByCliente(clienteId).subscribe({
      next: (lista) => { this.veiculosConversao = lista; this.cdr.detectChanges(); },
      error: () => {}
    });
  }

  onConversaoVeiculoSelecionado(idStr: string): void {
    const id = idStr ? +idStr : undefined;
    this.conversaoForm.veiculoId = id;
    if (id) {
      const v = [...this.veiculosConversao, ...this.veiculosDoCliente].find(v => v.id === id);
      if (v) {
        this.conversaoForm.placa = v.placa;
        this.conversaoForm.marcaVeiculo = v.marca;
        this.conversaoForm.modeloVeiculo = v.modelo;
        this.conversaoForm.anoVeiculo = v.ano;
      }
    }
  }

  // ── WhatsApp ──────────────────────────────────────────────────────────────

  gerarMensagemWhatsApp(): string {
    const o = this.orcamento;
    if (!o) return '';
    const fmt = (v: number) => v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    const fmtData = (d: string) => new Date(d).toLocaleDateString('pt-BR');
    let msg = '';
    if (o.nomeCliente) msg += `Olá, ${o.nomeCliente.split(' ')[0]}! Tudo bem?\n\n`;
    msg += `Seu orçamento ficou pronto.\n\n`;
    msg += `📋 *Orçamento ${o.numero}*\n`;
    msg += `📅 Data: ${fmtData(o.dataCriacao)}\n`;
    msg += `⏳ Válido até: ${fmtData(o.dataValidade)}\n`;
    if (o.placa || o.modeloVeiculo) {
      msg += `\n🚗 *Veículo*\n`;
      if (o.marcaVeiculo || o.modeloVeiculo) msg += `${o.marcaVeiculo} ${o.modeloVeiculo}`.trim();
      if (o.anoVeiculo) msg += ` (${o.anoVeiculo})`;
      if (o.placa) msg += `\nPlaca: ${o.placa}`;
      msg += '\n';
    }
    if (o.itensServico?.length) {
      msg += `\n🔧 *Serviços*\n`;
      o.itensServico.forEach(i => msg += `• ${i.descricao} — ${fmt(i.valorTotal)}\n`);
    }
    if (o.itensPeca?.length) {
      msg += `\n🔩 *Peças/Produtos*\n`;
      o.itensPeca.forEach(i => msg += `• ${i.descricao} — ${fmt(i.valorTotal)}\n`);
    }
    msg += `\n💰 *Valor total: ${fmt(o.valorTotal)}*\n`;
    if (o.formasPagamento) msg += `\n💳 *Formas de pagamento:*\n${o.formasPagamento}\n`;
    if (o.observacaoCliente) msg += `\n📝 *Observações:*\n${o.observacaoCliente}\n`;
    msg += `\nPodemos seguir com a aprovação?`;
    return msg;
  }

  enviarWhatsApp(): void {
    if (!this.orcamento) return;
    const mensagem = this.gerarMensagemWhatsApp();
    if (this.orcamento.telefoneCliente) {
      const numero = this.orcamento.telefoneCliente.replace(/\D/g, '');
      window.open(`https://wa.me/55${numero}?text=${encodeURIComponent(mensagem)}`, '_blank');
    } else {
      this.copiarMensagem();
    }
  }

  copiarMensagem(): void {
    const mensagem = this.gerarMensagemWhatsApp();
    navigator.clipboard.writeText(mensagem).then(() => {
      this.exibirSucesso('Mensagem copiada! Cole no WhatsApp manualmente.');
    });
  }

  // ── PDF / PNG ──────────────────────────────────────────────────────────────

  async exportarPDF(): Promise<void> {
    if (!isPlatformBrowser(this.platformId) || !this.orcamento) return;
    if (!this.orcamento.itensServico?.length && !this.orcamento.itensPeca?.length) {
      alert('Adicione pelo menos um serviço ou produto para gerar o PDF.');
      return;
    }
    this.gerandoPDF = true;
    try {
      const { default: jsPDF } = await import('jspdf');
      const { default: html2canvas } = await import('html2canvas');
      const el = document.getElementById('recibo-orcamento');
      if (!el) return;
      const canvas = await html2canvas(el, { scale: 2, useCORS: true, backgroundColor: '#ffffff' });
      const imgData = canvas.toDataURL('image/png');
      const pdf = new jsPDF({ orientation: 'portrait', unit: 'mm', format: 'a4' });
      const pdfWidth = pdf.internal.pageSize.getWidth();
      const pdfHeight = (canvas.height * pdfWidth) / canvas.width;
      let posY = 0;
      const pageHeight = pdf.internal.pageSize.getHeight();
      while (posY < pdfHeight) {
        if (posY > 0) pdf.addPage();
        pdf.addImage(imgData, 'PNG', 0, -posY, pdfWidth, pdfHeight);
        posY += pageHeight;
      }
      pdf.save(`orcamento-${this.orcamento.numero || this.orcamento.id}.pdf`);
    } catch {
      alert('Não foi possível gerar o PDF.');
    } finally {
      this.gerandoPDF = false;
    }
  }

  async exportarPNG(): Promise<void> {
    if (!isPlatformBrowser(this.platformId) || !this.orcamento) return;
    if (!this.orcamento.itensServico?.length && !this.orcamento.itensPeca?.length) {
      alert('Adicione pelo menos um serviço ou produto para gerar a imagem.');
      return;
    }
    this.gerandoPNG = true;
    try {
      const { default: html2canvas } = await import('html2canvas');
      const el = document.getElementById('recibo-orcamento');
      if (!el) return;
      const canvas = await html2canvas(el, { scale: 2, useCORS: true, backgroundColor: '#ffffff' });
      const link = document.createElement('a');
      link.download = `orcamento-${this.orcamento.numero || this.orcamento.id}.png`;
      link.href = canvas.toDataURL('image/png');
      link.click();
    } catch {
      alert('Não foi possível gerar a imagem PNG.');
    } finally {
      this.gerandoPNG = false;
    }
  }

  // ── Manutenção Periódica ──────────────────────────────────────────────────

  abrirModalManutencao(): void {
    if (!this.orcamento?.veiculoId) return;
    this.formManutencao = {
      tipoManutencao: '',
      periodicidadeDias: 180,
      intervaloKm: 5000,
      kmAvisoAntecipado: 1000,
      dataUltimaManutencao: new Date().toISOString().substring(0, 10)
    };
    this.modalManutencaoAberto = true;
  }

  criarManutencaoPeriodica(): void {
    if (!this.orcamento || !this.formManutencao.tipoManutencao.trim()) {
      alert('Informe o tipo de manutenção.');
      return;
    }
    this.salvandoManutencao = true;
    const payload = {
      clienteId: this.orcamento.clienteId!,
      veiculoId: this.orcamento.veiculoId!,
      tipoManutencao: this.formManutencao.tipoManutencao.trim(),
      descricao: '',
      dataUltimaManutencao: this.formManutencao.dataUltimaManutencao,
      periodicidadeDias: this.formManutencao.periodicidadeDias,
      intervaloKm: this.formManutencao.intervaloKm,
      kmAvisoAntecipado: this.formManutencao.kmAvisoAntecipado,
      observacoes: ''
    };
    this.api.createManutencaoPeriodica(payload).subscribe({
      next: () => {
        this.modalManutencaoAberto = false;
        this.salvandoManutencao = false;
        this.exibirSucesso('Manutenção periódica criada!');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao criar manutenção periódica.');
        this.salvandoManutencao = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── Helpers ───────────────────────────────────────────────────────────────

  recarregar(): void {
    if (!this.orcamento) return;
    this.api.getOrcamento(this.orcamento.id).subscribe({
      next: (o) => {
        this.orcamento = o;
        this.preencherFormulario(o);
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  exibirSucesso(msg: string): void {
    this.mensagemSucesso = msg;
    setTimeout(() => this.mensagemSucesso = '', 3500);
  }

  voltar(): void {
    this.router.navigate(['/orcamentos']);
  }

  formatarMoeda(v: number): string {
    return v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
  }

  formatarData(d: string): string {
    if (!d) return '';
    return new Date(d).toLocaleDateString('pt-BR');
  }

  formatarDateInput(d: Date): string {
    return d.toISOString().substring(0, 10);
  }

  getStatusLabel(s: StatusOrcamento): string {
    return STATUS_ORCAMENTO_LABELS[s] ?? '';
  }

  getStatusClass(s: StatusOrcamento): string {
    return STATUS_ORCAMENTO_CLASSES[s] ?? '';
  }

  calcularSubtotal(itensServico: ItemServicoOrcamento[], itensPeca: ItemPecaOrcamento[]): number {
    const s = itensServico.reduce((acc, i) => acc + i.valorTotal, 0);
    const p = itensPeca.reduce((acc, i) => acc + i.valorTotal, 0);
    return s + p;
  }

  podeEditar(): boolean {
    if (!this.orcamento) return true;
    return this.orcamento.status !== StatusOrcamento.ConvertidoEmOS &&
      this.orcamento.status !== StatusOrcamento.Cancelado;
  }

  podeAprovar(): boolean {
    if (!this.orcamento) return false;
    return this.orcamento.status !== StatusOrcamento.Aprovado &&
      this.orcamento.status !== StatusOrcamento.ConvertidoEmOS &&
      this.orcamento.status !== StatusOrcamento.Cancelado;
  }

  podeConverter(): boolean {
    if (!this.orcamento) return false;
    return this.orcamento.status !== StatusOrcamento.Cancelado;
  }

  podeCancelar(): boolean {
    if (!this.orcamento) return false;
    return this.orcamento.status !== StatusOrcamento.ConvertidoEmOS &&
      this.orcamento.status !== StatusOrcamento.Cancelado;
  }

  podeArquivar(): boolean {
    if (!this.orcamento) return false;
    return (this.orcamento.status === StatusOrcamento.Cancelado ||
      this.orcamento.status === StatusOrcamento.Reprovado ||
      this.orcamento.status === StatusOrcamento.Vencido) && !this.orcamento.arquivado;
  }

  arquivarOrcamento(): void {
    if (!this.orcamento || !confirm('Arquivar este orçamento?\n\nEle não aparecerá mais na lista, mas será mantido no histórico.')) return;
    this.api.arquivarOrcamento(this.orcamento.id).subscribe({
      next: (o) => {
        this.orcamento = o;
        this.exibirSucesso('Orçamento arquivado. Não aparecerá mais na lista.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao arquivar.');
        this.cdr.detectChanges();
      }
    });
  }

  totalItensServico(): number {
    return (this.orcamento?.itensServico ?? []).reduce((acc, i) => acc + i.valorTotal, 0);
  }

  totalItensPeca(): number {
    return (this.orcamento?.itensPeca ?? []).reduce((acc, i) => acc + i.valorTotal, 0);
  }

  formatarTelefone(tel: string): string {
    if (!tel) return '';
    const v = tel.replace(/\D/g, '').slice(0, 11);
    if (v.length > 10) return `(${v.slice(0,2)}) ${v.slice(2,7)}-${v.slice(7)}`;
    if (v.length > 6) return `(${v.slice(0,2)}) ${v.slice(2,6)}-${v.slice(6)}`;
    if (v.length > 2) return `(${v.slice(0,2)}) ${v.slice(2)}`;
    return v;
  }

  formatarCpfCnpj(valor: string): string {
    if (!valor) return '';
    const v = valor.replace(/\D/g, '').slice(0, 14);
    if (v.length <= 3) return v;
    if (v.length <= 6) return `${v.slice(0,3)}.${v.slice(3)}`;
    if (v.length <= 9) return `${v.slice(0,3)}.${v.slice(3,6)}.${v.slice(6)}`;
    if (v.length <= 11) return `${v.slice(0,3)}.${v.slice(3,6)}.${v.slice(6,9)}-${v.slice(9)}`;
    if (v.length <= 12) return `${v.slice(0,2)}.${v.slice(2,5)}.${v.slice(5,8)}/${v.slice(8)}`;
    if (v.length <= 13) return `${v.slice(0,2)}.${v.slice(2,5)}.${v.slice(5,8)}/${v.slice(8,12)}-${v.slice(12)}`;
    return `${v.slice(0,2)}.${v.slice(2,5)}.${v.slice(5,8)}/${v.slice(8,12)}-${v.slice(12,14)}`;
  }

  cpfCnpjValido(): boolean {
    const v = this.form.cpfCnpjCliente.replace(/\D/g, '');
    return v.length === 0 || v.length === 11 || v.length === 14;
  }
}
