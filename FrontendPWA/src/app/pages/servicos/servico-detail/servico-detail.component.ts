import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, Inject } from '@angular/core';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api';
import { Servico, StatusServico, ItemServico, ItemPeca } from '../../../core/models/servico';
import { EmpresaConfiguracao } from '../../../core/models/empresa-configuracao';
import { PixService, PixResponse } from '../../../core/services/pix.service';
import { PixModalComponent } from '../../../components/pix-modal/pix-modal.component';
import { PecaBase, TipoServico } from '../../../core/models/catalogo';

@Component({
  selector: 'app-servico-detail',
  templateUrl: './servico-detail.component.html',
  styleUrls: ['./servico-detail.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, PixModalComponent]
})
export class ServicoDetailComponent implements OnInit {
  servico: Servico | null = null;
  empresa: EmpresaConfiguracao | null = null;
  isLoading = true;
  salvando = false;
  erro = '';
  mensagemSucesso = '';

  editandoKm = false;
  kmInput: number | undefined;
  salvandoKm = false;
  atualizandoStatus = false;

  novoItemServico = { descricao: '', quantidade: 1 as number | undefined, valorUnitario: undefined as number | undefined, observacao: '' };
  novoItemPeca = { descricao: '', referencia: '', quantidade: 1 as number | undefined, valorUnitario: undefined as number | undefined, observacao: '' };
  editandoItemServico: ItemServico | null = null;
  editandoItemPeca: ItemPeca | null = null;

  pixModalVisivel = false;
  pixData: PixResponse | null = null;
  gerandoPix = false;
  registrandoPagamento = false;

  gerandoPDF = false;
  gerandoPNG = false;

  modalManutencaoAberto = false;
  formManutencao = { tipoManutencao: '', periodicidadeDias: 180, intervaloKm: 5000, kmAvisoAntecipado: 1000, dataUltimaManutencao: '' };
  salvandoManutencao = false;

  sugestoesPeca: PecaBase[] = [];
  sugestoesServico: TipoServico[] = [];
  private _debounceTimerPeca: any;
  private _debounceTimerServico: any;

  readonly StatusServico = StatusServico;

  readonly statusLabels: Record<number, string> = {
    1: 'Aberto', 2: 'Em Andamento', 3: 'Aguardando Peça', 4: 'Finalizado', 5: 'Cancelado'
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private api: ApiService,
    private pixService: PixService,
    private cdr: ChangeDetectorRef,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (isNaN(id)) { this.router.navigate(['/servicos']); return; }
    this.carregar(id);
    this.api.getEmpresaConfiguracao().subscribe({ next: e => this.empresa = e, error: () => {} });
  }

  carregar(id: number): void {
    this.isLoading = true;
    this.api.getServico(id).subscribe({
      next: (s) => { this.servico = s; this.kmInput = s.quilometragem ?? undefined; this.isLoading = false; this.cdr.detectChanges(); },
      error: () => { this.isLoading = false; this.erro = 'Serviço não encontrado.'; this.cdr.detectChanges(); }
    });
  }

  get podeFinalizar(): boolean {
    return !!this.servico && this.servico.status !== StatusServico.Finalizado && this.servico.status !== StatusServico.Cancelado;
  }

  get podeEditar(): boolean {
    return !!this.servico && this.servico.status !== StatusServico.Finalizado && this.servico.status !== StatusServico.Cancelado;
  }

  atualizarStatus(novoStatus: StatusServico): void {
    if (!this.servico || this.atualizandoStatus) return;
    const statusAnterior = this.servico.status;
    this.atualizandoStatus = true;
    this.servico = { ...this.servico, status: novoStatus };
    this.cdr.detectChanges();
    this.api.updateServicoStatus(this.servico.id, novoStatus).subscribe({
      next: (s) => {
        this.servico = s;
        this.atualizandoStatus = false;
        this.exibirSucesso('Status atualizado com sucesso.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.servico = { ...this.servico!, status: statusAnterior };
        this.atualizandoStatus = false;
        this.erro = err?.error?.message ?? 'Erro ao atualizar status. Tente novamente.';
        setTimeout(() => { this.erro = ''; this.cdr.detectChanges(); }, 4000);
        this.cdr.detectChanges();
      }
    });
  }

  finalizar(): void {
    if (!this.servico || this.salvando) return;
    if (!confirm('Deseja finalizar esta Ordem de Serviço e enviar o valor para o financeiro?')) return;
    this.salvando = true;
    this.api.finalizarServico(this.servico.id, true).subscribe({
      next: (s) => {
        this.servico = s;
        this.salvando = false;
        this.exibirSucesso('Ordem de Serviço finalizada e enviada ao financeiro com sucesso.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err?.error?.message ?? 'Erro ao finalizar serviço.');
        this.salvando = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ── KM ─────────────────────────────────────────────────────────────────────

  iniciarEdicaoKm(): void {
    this.kmInput = this.servico?.quilometragem ?? undefined;
    this.editandoKm = true;
  }

  salvarKm(): void {
    if (!this.servico || this.salvandoKm) return;
    const kmAnterior = this.servico.veiculo?.quilometragemAtual ?? 0;

    const executar = () => {
      this.salvandoKm = true;
      const payload = {
        descricaoProblema: this.servico!.descricaoProblema,
        servicosRealizados: this.servico!.servicosRealizados,
        pecasUtilizadas: this.servico!.pecasUtilizadas,
        valorMaoDeObra: this.servico!.valorMaoDeObra,
        valorPecas: this.servico!.valorPecas,
        status: this.servico!.status,
        observacoes: this.servico!.observacoes,
        observacoesCliente: this.servico!.observacoesCliente,
        quilometragem: this.kmInput ?? undefined
      };
      this.api.updateServico(this.servico!.id, payload).subscribe({
        next: (s) => {
          this.servico = s;
          this.editandoKm = false;
          this.salvandoKm = false;
          this.exibirSucesso('KM atualizado com sucesso.');
          this.cdr.detectChanges();
        },
        error: () => { this.salvandoKm = false; this.cdr.detectChanges(); }
      });
    };

    if (this.kmInput && this.kmInput < kmAnterior) {
      if (!confirm(`O KM informado (${this.kmInput.toLocaleString('pt-BR')} km) é menor que o KM atual cadastrado para este veículo (${kmAnterior.toLocaleString('pt-BR')} km). Deseja manter mesmo assim?`)) return;
    }
    executar();
  }

  cancelarEdicaoKm(): void {
    this.editandoKm = false;
    this.kmInput = this.servico?.quilometragem ?? undefined;
  }

  // ── Serviços ─────────────────────────────────────────────────────────────

  onDescricaoServicoChange(valor: string): void {
    this.novoItemServico.descricao = valor;
    if (this._debounceTimerServico) clearTimeout(this._debounceTimerServico);
    if (!valor || valor.length < 2) { this.sugestoesServico = []; return; }
    this._debounceTimerServico = setTimeout(() => {
      this.api.searchTiposServico(valor).subscribe({
        next: (lista) => { this.sugestoesServico = lista; this.cdr.detectChanges(); },
        error: () => {}
      });
    }, 300);
  }

  selecionarSugestaoServico(tipo: TipoServico): void {
    this.novoItemServico.descricao = tipo.nome;
    this.novoItemServico.valorUnitario = tipo.valorPadrao || undefined;
    this.novoItemServico.observacao = tipo.observacaoPadrao || '';
    this.sugestoesServico = [];
    this.cdr.detectChanges();
  }

  adicionarItemServico(): void {
    if (!this.servico || !this.novoItemServico.descricao.trim()) return;
    this.sugestoesServico = [];

    this.api.createTipoServico({
      nome: this.novoItemServico.descricao.trim(),
      valorPadrao: this.novoItemServico.valorUnitario ?? 0,
      observacaoPadrao: this.novoItemServico.observacao
    }).subscribe({ next: () => {}, error: () => {} });

    this.api.addItemServico(this.servico.id, this.novoItemServico).subscribe({
      next: (item) => {
        const lista = [...(this.servico!.itensServico ?? []), item];
        this.servico!.itensServico = lista;
        this.servico!.valorMaoDeObra = lista.reduce((s, i) => s + i.valorTotal, 0);
        this.novoItemServico = { descricao: '', quantidade: 1, valorUnitario: undefined, observacao: '' };
        this.cdr.detectChanges();
      },
      error: (err) => { alert(err?.error?.message ?? 'Erro ao salvar serviço.'); this.cdr.detectChanges(); }
    });
  }

  salvarEdicaoItemServico(): void {
    if (!this.servico || !this.editandoItemServico) return;
    const item = this.editandoItemServico;
    this.api.updateItemServico(this.servico.id, item.id, item).subscribe({
      next: () => { this.editandoItemServico = null; this.carregar(this.servico!.id); }
    });
  }

  excluirItemServico(itemId: number): void {
    if (!this.servico || !confirm('Remover este item?')) return;
    this.api.deleteItemServico(this.servico.id, itemId).subscribe({
      next: () => { this.carregar(this.servico!.id); }
    });
  }

  // ── Peças ──────────────────────────────────────────────────────────────────

  onDescricaoPecaChange(valor: string): void {
    this.novoItemPeca.descricao = valor;
    if (this._debounceTimerPeca) clearTimeout(this._debounceTimerPeca);
    if (!valor || valor.length < 2) { this.sugestoesPeca = []; return; }
    this._debounceTimerPeca = setTimeout(() => {
      this.api.searchPecasBase(valor).subscribe({
        next: (lista) => { this.sugestoesPeca = lista; this.cdr.detectChanges(); },
        error: () => {}
      });
    }, 300);
  }

  selecionarSugestaoPeca(peca: PecaBase): void {
    this.novoItemPeca.descricao = peca.nome;
    this.novoItemPeca.referencia = peca.referencia || '';
    this.novoItemPeca.valorUnitario = peca.valorPadrao || undefined;
    this.novoItemPeca.observacao = peca.observacaoPadrao || '';
    this.sugestoesPeca = [];
    this.cdr.detectChanges();
  }

  adicionarItemPeca(): void {
    if (!this.servico || !this.novoItemPeca.descricao.trim()) return;
    this.sugestoesPeca = [];

    this.api.createPecaBase({
      nome: this.novoItemPeca.descricao.trim(),
      referencia: this.novoItemPeca.referencia || '',
      valorPadrao: this.novoItemPeca.valorUnitario ?? 0,
      observacaoPadrao: this.novoItemPeca.observacao
    }).subscribe({ next: () => {}, error: () => {} });

    this.api.addItemPeca(this.servico.id, this.novoItemPeca).subscribe({
      next: (item) => {
        const lista = [...(this.servico!.itensPeca ?? []), item];
        this.servico!.itensPeca = lista;
        this.servico!.valorPecas = lista.reduce((s, i) => s + i.valorTotal, 0);
        this.novoItemPeca = { descricao: '', referencia: '', quantidade: 1, valorUnitario: undefined, observacao: '' };
        this.cdr.detectChanges();
      },
      error: (err) => { alert(err?.error?.message ?? 'Erro ao salvar peça.'); this.cdr.detectChanges(); }
    });
  }

  salvarEdicaoItemPeca(): void {
    if (!this.servico || !this.editandoItemPeca) return;
    const item = this.editandoItemPeca;
    this.api.updateItemPeca(this.servico.id, item.id, item).subscribe({
      next: () => { this.editandoItemPeca = null; this.carregar(this.servico!.id); }
    });
  }

  excluirItemPeca(itemId: number): void {
    if (!this.servico || !confirm('Remover esta peça?')) return;
    this.api.deleteItemPeca(this.servico.id, itemId).subscribe({
      next: () => { this.carregar(this.servico!.id); }
    });
  }

  // ── WhatsApp ───────────────────────────────────────────────────────────────

  private gerarTextoRecibo(): string {
    if (!this.servico) return '';
    const s = this.servico;
    const empresa = this.empresa?.nomeEmpresa || 'Oficina';
    const fmt = (v: number) => v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });

    let msg = '';
    if (s.cliente?.nome) msg += `Olá, ${s.cliente.nome.split(' ')[0]}! Tudo bem?\n\n`;
    msg += `Segue o recibo da Ordem de Serviço #${s.id}.\n\n`;

    if (s.veiculo) {
      msg += `*Veículo:* ${s.veiculo.marca} ${s.veiculo.modelo}\n`;
      msg += `*Placa:* ${s.veiculo.placa}\n`;
    }
    if (s.quilometragem) msg += `*KM:* ${s.quilometragem.toLocaleString('pt-BR')} km\n`;

    if ((s.itensServico?.length ?? 0) > 0) {
      msg += `\n*Serviços realizados:*\n`;
      s.itensServico!.forEach(i => msg += `• ${i.descricao} — ${fmt(i.valorTotal)}\n`);
    }
    if ((s.itensPeca?.length ?? 0) > 0) {
      msg += `\n*Produtos/peças:*\n`;
      s.itensPeca!.forEach(i => msg += `• ${i.descricao} — ${fmt(i.valorTotal)}\n`);
    }

    msg += `\n*Valor total: ${fmt(s.valorMaoDeObra + s.valorPecas)}*\n`;
    if (s.observacoesCliente) msg += `\n*Observações:* ${s.observacoesCliente}\n`;
    msg += `\nObrigado pela preferência! — ${empresa}`;
    return msg;
  }

  enviarWhatsApp(): void {
    if (!this.servico || !isPlatformBrowser(this.platformId)) return;
    const telefone = this.servico.cliente?.whatsApp ?? this.servico.cliente?.telefone ?? '';
    const mensagem = this.gerarTextoRecibo();
    if (telefone) {
      const numero = telefone.replace(/\D/g, '');
      window.open(`https://wa.me/55${numero}?text=${encodeURIComponent(mensagem)}`, '_blank');
    } else {
      navigator.clipboard.writeText(mensagem).then(() =>
        this.exibirSucesso('Mensagem copiada! Cole no WhatsApp manualmente.')
      );
    }
  }

  copiarMensagemRecibo(): void {
    const mensagem = this.gerarTextoRecibo();
    navigator.clipboard.writeText(mensagem).then(() =>
      this.exibirSucesso('Mensagem copiada!')
    );
  }

  // ── PDF / PNG ──────────────────────────────────────────────────────────────

  async exportarPDF(): Promise<void> {
    if (!isPlatformBrowser(this.platformId) || !this.servico) return;
    if ((this.servico.itensServico?.length ?? 0) === 0 && (this.servico.itensPeca?.length ?? 0) === 0) {
      alert('Adicione pelo menos um serviço ou produto para gerar o recibo.');
      return;
    }
    this.gerandoPDF = true;
    this.cdr.detectChanges();

    try {
      const { default: jsPDF } = await import('jspdf');
      const { default: html2canvas } = await import('html2canvas');
      const el = document.getElementById('recibo-os');
      if (!el) { this.gerandoPDF = false; return; }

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

      pdf.save(`recibo-os-${this.servico.id}.pdf`);
    } catch (e) {
      alert('Não foi possível gerar o recibo PDF.');
    } finally {
      this.gerandoPDF = false;
      this.cdr.detectChanges();
    }
  }

  async exportarPNG(): Promise<void> {
    if (!isPlatformBrowser(this.platformId) || !this.servico) return;
    if ((this.servico.itensServico?.length ?? 0) === 0 && (this.servico.itensPeca?.length ?? 0) === 0) {
      alert('Adicione pelo menos um serviço ou produto para gerar o recibo.');
      return;
    }
    this.gerandoPNG = true;
    this.cdr.detectChanges();

    try {
      const { default: html2canvas } = await import('html2canvas');
      const el = document.getElementById('recibo-os');
      if (!el) { this.gerandoPNG = false; return; }

      const canvas = await html2canvas(el, { scale: 2, useCORS: true, backgroundColor: '#ffffff' });
      const link = document.createElement('a');
      link.download = `recibo-os-${this.servico.id}.png`;
      link.href = canvas.toDataURL('image/png');
      link.click();
    } catch (e) {
      alert('Não foi possível gerar o recibo PNG.');
    } finally {
      this.gerandoPNG = false;
      this.cdr.detectChanges();
    }
  }

  // ── PIX / Pagamento ────────────────────────────────────────────────────────

  gerarPix(): void {
    if (!this.servico) return;
    const total = this.servico.valorMaoDeObra + this.servico.valorPecas;
    if (total <= 0) { alert('Valor total zerado, não é possível gerar Pix.'); return; }
    this.gerandoPix = true;
    const descricao = `OS ${this.servico.id} - ${this.servico.cliente?.nome ?? 'Cliente'}`;
    this.pixService.gerar({ origem: 'SERVICO', origemId: this.servico.id, valor: total, descricao }).subscribe({
      next: (data) => { this.pixData = data; this.pixModalVisivel = true; this.gerandoPix = false; this.cdr.detectChanges(); },
      error: (err) => { alert(err?.error?.message ?? 'Erro ao gerar Pix.'); this.gerandoPix = false; this.cdr.detectChanges(); }
    });
  }

  fecharPixModal(): void { this.pixModalVisivel = false; this.pixData = null; }

  registrarPagamento(): void {
    if (!this.servico || !confirm('Registrar entrada no financeiro para esta OS?')) return;
    const total = this.servico.valorMaoDeObra + this.servico.valorPecas;
    if (total <= 0) { alert('Valor total zerado.'); return; }
    this.registrandoPagamento = true;
    this.api.registrarPagamentoServico(this.servico.id, total).subscribe({
      next: () => { this.exibirSucesso('Entrada registrada no financeiro!'); this.registrandoPagamento = false; this.cdr.detectChanges(); },
      error: (err) => { alert(err?.error?.message ?? 'Erro ao registrar pagamento.'); this.registrandoPagamento = false; this.cdr.detectChanges(); }
    });
  }

  // ── Manutenção Periódica ───────────────────────────────────────────────────

  abrirModalManutencao(): void {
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
    if (!this.servico || !this.formManutencao.tipoManutencao.trim()) {
      alert('Informe o tipo de manutenção.');
      return;
    }
    this.salvandoManutencao = true;
    const payload = {
      clienteId: this.servico.clienteId!,
      veiculoId: this.servico.veiculoId!,
      tipoManutencao: this.formManutencao.tipoManutencao.trim(),
      descricao: '',
      dataUltimaManutencao: this.formManutencao.dataUltimaManutencao,
      quilometragemUltimaManutencao: this.servico.quilometragem ?? undefined,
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

  // ── Helpers ────────────────────────────────────────────────────────────────

  exibirSucesso(msg: string): void {
    this.mensagemSucesso = msg;
    setTimeout(() => { this.mensagemSucesso = ''; this.cdr.detectChanges(); }, 3500);
  }

  statusClass(status: number): string {
    switch (status) {
      case 1: return 'status-aberto';
      case 2: return 'status-andamento';
      case 3: return 'status-peca';
      case 4: return 'status-finalizado';
      default: return 'status-cancelado';
    }
  }

  formatarMoeda(valor: number): string {
    return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
  }

  nomeEmpresa(): string {
    return this.empresa?.nomeEmpresa || 'AutoGestor Oficinas';
  }
}
