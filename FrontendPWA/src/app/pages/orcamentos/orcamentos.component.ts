import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api';
import { Orcamento, StatusOrcamento, STATUS_ORCAMENTO_LABELS, STATUS_ORCAMENTO_CLASSES } from '../../core/models/orcamento';

@Component({
  selector: 'app-orcamentos',
  templateUrl: './orcamentos.component.html',
  styleUrls: ['./orcamentos.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule]
})
export class OrcamentosComponent implements OnInit {
  orcamentos: Orcamento[] = [];
  orcamentosFiltrados: Orcamento[] = [];
  carregando = true;
  erro = '';
  termoBusca = '';
  filtroStatus: StatusOrcamento | '' = '';
  mostrarArquivados = false;

  StatusOrcamento = StatusOrcamento;
  statusLabels = STATUS_ORCAMENTO_LABELS;
  statusClasses = STATUS_ORCAMENTO_CLASSES;

  statusOptions = [
    { valor: StatusOrcamento.Rascunho, label: 'Rascunho' },
    { valor: StatusOrcamento.Enviado, label: 'Enviado' },
    { valor: StatusOrcamento.AguardandoAprovacao, label: 'Aguardando Aprovação' },
    { valor: StatusOrcamento.Aprovado, label: 'Aprovado' },
    { valor: StatusOrcamento.Reprovado, label: 'Reprovado' },
    { valor: StatusOrcamento.Vencido, label: 'Vencido' },
    { valor: StatusOrcamento.ConvertidoEmOS, label: 'Convertido em OS' },
    { valor: StatusOrcamento.Cancelado, label: 'Cancelado' },
  ];

  confirmandoCancelamento: number | null = null;
  processando = false;
  mensagemSucesso = '';

  constructor(private api: ApiService, private router: Router, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando = true;
    this.erro = '';
    this.api.getOrcamentos(undefined, undefined, this.mostrarArquivados).subscribe({
      next: (data) => {
        this.orcamentos = data;
        this.aplicarFiltros();
        this.carregando = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.erro = 'Não foi possível carregar os orçamentos.';
        this.carregando = false;
        this.cdr.detectChanges();
      }
    });
  }

  alternarArquivados(): void {
    this.mostrarArquivados = !this.mostrarArquivados;
    this.carregar();
  }

  aplicarFiltros(): void {
    let resultado = [...this.orcamentos];

    resultado = resultado.filter(o => o.arquivado === this.mostrarArquivados);

    if (this.filtroStatus !== '') {
      resultado = resultado.filter(o => o.status === +this.filtroStatus);
    }

    if (this.termoBusca.trim()) {
      const termo = this.termoBusca.toLowerCase().trim();
      resultado = resultado.filter(o =>
        o.numero.toLowerCase().includes(termo) ||
        o.nomeCliente.toLowerCase().includes(termo) ||
        o.placa.toLowerCase().includes(termo) ||
        o.modeloVeiculo.toLowerCase().includes(termo)
      );
    }

    this.orcamentosFiltrados = resultado;
  }

  limparFiltros(): void {
    this.termoBusca = '';
    this.filtroStatus = '';
    this.aplicarFiltros();
  }

  novoOrcamento(): void {
    this.router.navigate(['/orcamentos/novo']);
  }

  verOrcamento(id: number): void {
    this.router.navigate(['/orcamentos', id]);
  }

  editarOrcamento(id: number): void {
    this.router.navigate(['/orcamentos', id]);
  }

  verOS(osId: number): void {
    this.router.navigate(['/servicos', osId]);
  }

  aprovar(orcamento: Orcamento, event: Event): void {
    event.stopPropagation();
    if (!confirm('Deseja aprovar este orçamento?')) return;
    this.processando = true;
    this.api.aprovarOrcamento(orcamento.id).subscribe({
      next: (atualizado) => {
        const idx = this.orcamentos.findIndex(o => o.id === orcamento.id);
        if (idx >= 0) this.orcamentos[idx] = atualizado;
        this.aplicarFiltros();
        this.processando = false;
        this.exibirMensagem('Orçamento aprovado com sucesso.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao aprovar orçamento.');
        this.processando = false;
        this.cdr.detectChanges();
      }
    });
  }

  cancelar(orcamento: Orcamento, event: Event): void {
    event.stopPropagation();
    if (!confirm('Deseja cancelar este orçamento?')) return;
    this.processando = true;
    this.api.cancelarOrcamento(orcamento.id).subscribe({
      next: (atualizado) => {
        const idx = this.orcamentos.findIndex(o => o.id === orcamento.id);
        if (idx >= 0) this.orcamentos[idx] = atualizado;
        this.aplicarFiltros();
        this.processando = false;
        this.exibirMensagem('Orçamento cancelado.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao cancelar orçamento.');
        this.processando = false;
        this.cdr.detectChanges();
      }
    });
  }

  enviarWhatsApp(orcamento: Orcamento, event: Event): void {
    event.stopPropagation();
    const mensagem = this.gerarMensagemWhatsApp(orcamento);
    const telefone = orcamento.telefoneCliente;
    if (telefone) {
      const numero = telefone.replace(/\D/g, '');
      window.open(`https://wa.me/55${numero}?text=${encodeURIComponent(mensagem)}`, '_blank');
    } else {
      navigator.clipboard.writeText(mensagem).then(() => {
        this.exibirMensagem('Mensagem copiada! Cole no WhatsApp manualmente.');
      });
    }
  }

  gerarMensagemWhatsApp(o: Orcamento): string {
    const fmt = (v: number) => v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    const fmtData = (d: string) => new Date(d).toLocaleDateString('pt-BR');
    let msg = '';
    if (o.nomeCliente) msg += `Olá, ${o.nomeCliente.split(' ')[0]}! Tudo bem?\n\n`;
    msg += `Seu orçamento ficou pronto. 😊\n\n`;
    msg += `📋 *Orçamento ${o.numero}*\n`;
    msg += `📅 Data: ${fmtData(o.dataCriacao)}\n`;
    msg += `⏳ Válido até: ${fmtData(o.dataValidade)}\n`;
    if (o.placa || o.modeloVeiculo) {
      msg += `\n🚗 *Veículo*\n`;
      if (o.modeloVeiculo) msg += `${o.marcaVeiculo} ${o.modeloVeiculo}`;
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

  exibirMensagem(msg: string): void {
    this.mensagemSucesso = msg;
    setTimeout(() => this.mensagemSucesso = '', 3500);
  }

  isVencido(orcamento: Orcamento): boolean {
    return new Date(orcamento.dataValidade) < new Date() &&
      orcamento.status !== StatusOrcamento.Aprovado &&
      orcamento.status !== StatusOrcamento.ConvertidoEmOS;
  }

  getStatusLabel(status: StatusOrcamento): string {
    return STATUS_ORCAMENTO_LABELS[status] ?? 'Desconhecido';
  }

  getStatusClass(status: StatusOrcamento): string {
    return STATUS_ORCAMENTO_CLASSES[status] ?? '';
  }

  formatarMoeda(v: number): string {
    return v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
  }

  formatarData(d: string): string {
    return new Date(d).toLocaleDateString('pt-BR');
  }

  podeAprovar(o: Orcamento): boolean {
    return o.status !== StatusOrcamento.Aprovado &&
      o.status !== StatusOrcamento.ConvertidoEmOS &&
      o.status !== StatusOrcamento.Cancelado;
  }

  podeCancelar(o: Orcamento): boolean {
    return o.status !== StatusOrcamento.ConvertidoEmOS &&
      o.status !== StatusOrcamento.Cancelado;
  }

  podeArquivar(o: Orcamento): boolean {
    return (o.status === StatusOrcamento.Cancelado ||
      o.status === StatusOrcamento.Reprovado ||
      o.status === StatusOrcamento.Vencido) && !o.arquivado;
  }

  arquivar(orcamento: Orcamento, event: Event): void {
    event.stopPropagation();
    if (!confirm(`Arquivar o orçamento ${orcamento.numero || '#' + orcamento.id}?\n\nO orçamento será mantido no histórico. Use o filtro "Arquivados" para encontrá-lo depois.`)) return;
    this.processando = true;
    this.api.arquivarOrcamento(orcamento.id).subscribe({
      next: () => {
        this.carregar();
        this.processando = false;
        this.exibirMensagem('Orçamento arquivado. Use o filtro "Arquivados" para visualizá-lo.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao arquivar orçamento.');
        this.processando = false;
        this.cdr.detectChanges();
      }
    });
  }

  desarquivar(orcamento: Orcamento, event: Event): void {
    event.stopPropagation();
    if (!confirm(`Restaurar o orçamento ${orcamento.numero || '#' + orcamento.id}?\n\nO orçamento voltará para a lista normal.`)) return;
    this.processando = true;
    this.api.desarquivarOrcamento(orcamento.id).subscribe({
      next: () => {
        this.carregar();
        this.processando = false;
        this.exibirMensagem('Orçamento restaurado com sucesso.');
        this.cdr.detectChanges();
      },
      error: (err) => {
        alert(err.error?.message || 'Erro ao restaurar orçamento.');
        this.processando = false;
        this.cdr.detectChanges();
      }
    });
  }
}
