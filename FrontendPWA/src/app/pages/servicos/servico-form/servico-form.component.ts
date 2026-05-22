import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable, Subscription } from 'rxjs';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Veiculo, Cliente, Servico, StatusServico } from '../../../core/models';
import { ApiService } from '../../../core/api';

@Component({
  selector: 'app-servico-form',
  templateUrl: './servico-form.component.html',
  styleUrls: ['./servico-form.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class ServicoFormComponent implements OnInit, OnDestroy {
  servico: Partial<Servico> = {
    descricaoProblema: '',
    servicosRealizados: '',
    pecasUtilizadas: '',
    valorMaoDeObra: 0,
    valorPecas: 0,
    valorTotal: 0,
    status: StatusServico.Aberto,
    dataEntrada: new Date().toISOString().split('T')[0],
    dataConclusao: undefined,
    veiculoId: 0,
    clienteId: 0,
    observacoes: ''
  };
  
  clientes: Cliente[] = [];
  veiculos: Veiculo[] = [];
  statusOptions = Object.values(StatusServico);
  isEditing = false;
  loading = false;
  loadingClientes = false;
  loadingVeiculos = false;
  error = '';
  success = '';
  
  private routeSub?: Subscription;

  constructor(
    private apiService: ApiService,
    private route: ActivatedRoute,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadClientes();
    
    this.routeSub = this.route.params.subscribe(params => {
      const id = params['id'];
      
      if (id && id !== 'novo') {
        this.isEditing = true;
        this.loadServico(+id);
      }
    });
  }

  ngOnDestroy(): void {
    this.routeSub?.unsubscribe();
  }

  private loadServico(id: number): void {
    this.loading = true;
    this.apiService.getServico(id).subscribe({
      next: (servico) => {
        this.servico = { ...servico };
        this.servico.dataEntrada = servico.dataEntrada || new Date().toISOString().split('T')[0];
        this.servico.dataConclusao = servico.dataConclusao || undefined;
        if (servico.clienteId) {
          this.loadVeiculosByCliente(servico.clienteId);
        }
        this.loading = false;
        this.error = '';
      },
      error: (err) => {
        this.loading = false;
        this.error = 'Erro ao carregar serviço. Tente novamente.';
        console.error('Error loading servico:', err);
      }
    });
  }

  private loadClientes(): void {
    this.loadingClientes = true;
    this.apiService.getClientes().subscribe({
      next: (clientes) => {
        this.clientes = clientes;
        this.loadingClientes = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.loadingClientes = false;
        this.cdr.detectChanges();
        console.error('Error loading clientes:', err);
      }
    });
  }

  private loadVeiculosByCliente(clienteId: number): void {
    if (!clienteId) {
      this.veiculos = [];
      return;
    }

    this.loadingVeiculos = true;
    this.apiService.getVeiculosByCliente(clienteId).subscribe({
      next: (veiculos) => {
        this.veiculos = veiculos.filter(v => v.ativo);
        this.loadingVeiculos = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.loadingVeiculos = false;
        this.cdr.detectChanges();
        console.error('Error loading veiculos:', err);
      }
    });
  }

  onClienteChange(): void {
    this.servico.veiculoId = 0;
    if (this.servico.clienteId) {
      this.loadVeiculosByCliente(this.servico.clienteId);
    }
  }

  onValorChange(): void {
    this.calculateTotal();
  }

  private calculateTotal(): void {
    this.servico.valorTotal = (this.servico.valorMaoDeObra || 0) + (this.servico.valorPecas || 0);
  }

  onSubmit(): void {
    if (!this.validateForm()) {
      return;
    }

    this.loading = true;
    this.error = '';
    this.success = '';

    const servicoToSave = {
      ...this.servico,
      valorTotal: this.totalValue
    };

    if (this.isEditing && this.servico.id) {
      this.apiService.updateServico(this.servico.id, servicoToSave).subscribe({
        next: () => {
          this.loading = false;
          this.success = 'Serviço atualizado com sucesso!';
          this.cdr.detectChanges();
          setTimeout(() => { this.router.navigate(['/servicos']); }, 1500);
        },
        error: (err: any) => {
          this.loading = false;
          this.error = this.extractError(err, 'Erro ao atualizar serviço.');
          this.cdr.detectChanges();
        }
      });
    } else {
      this.apiService.createServico(servicoToSave).subscribe({
        next: (result) => {
          this.loading = false;
          this.success = 'Serviço cadastrado! Redirecionando para adicionar itens...';
          this.cdr.detectChanges();
          setTimeout(() => { this.router.navigate(['/servicos', result.id]); }, 1200);
        },
        error: (err: any) => {
          this.loading = false;
          this.error = this.extractError(err, 'Erro ao cadastrar serviço.');
          this.cdr.detectChanges();
        }
      });
    }
  }

  private validateForm(): boolean {
    if (!this.servico.descricaoProblema || this.servico.descricaoProblema.trim().length < 5) {
      this.error = 'Descrição do problema é obrigatória e deve ter pelo menos 5 caracteres.';
      return false;
    }

    if (!this.servico.clienteId || this.servico.clienteId <= 0) {
      this.error = 'Cliente é obrigatório.';
      return false;
    }

    if (!this.servico.veiculoId || this.servico.veiculoId <= 0) {
      this.error = 'Veículo é obrigatório.';
      return false;
    }

    if ((this.servico.valorMaoDeObra || 0) < 0) {
      this.error = 'Valor da mão de obra não pode ser negativo.';
      return false;
    }

    if ((this.servico.valorPecas || 0) < 0) {
      this.error = 'Valor das peças não pode ser negativo.';
      return false;
    }

    if (!this.servico.dataEntrada) {
      this.error = 'Data de entrada é obrigatória.';
      return false;
    }

    if (this.servico.dataConclusao && this.servico.dataConclusao < this.servico.dataEntrada) {
      this.error = 'Data de conclusão não pode ser anterior à data de entrada.';
      return false;
    }


    return true;
  }

  onStatusChange(): void {
    if (this.servico.status === StatusServico.Finalizado && !this.servico.dataConclusao) {
      this.servico.dataConclusao = new Date().toISOString().split('T')[0];
    } else if (this.servico.status !== StatusServico.Finalizado) {
      this.servico.dataConclusao = undefined;
    }
  }

  getClienteNome(clienteId: number): string {
    const cliente = this.clientes.find(c => c.id === clienteId);
    return cliente ? cliente.nome : 'Cliente não encontrado';
  }

  getVeiculoInfo(veiculoId: number): string {
    const veiculo = this.veiculos.find(v => v.id === veiculoId);
    return veiculo ? `${veiculo.placa} - ${veiculo.marca} ${veiculo.modelo}` : 'Veículo não encontrado';
  }

  getStatusDescription(status: StatusServico | string): string {
    const statusMap = {
      [StatusServico.Aberto]: 'Aberto',
      [StatusServico.EmAndamento]: 'Em Andamento',
      [StatusServico.AguardandoPeca]: 'Aguardando Peça',
      [StatusServico.Finalizado]: 'Finalizado',
      [StatusServico.Cancelado]: 'Cancelado'
    };
    return statusMap[status as StatusServico] || status.toString();
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(value);
  }

  formatDate(date: string | undefined): string {
    if (!date) return '';
    return new Date(date).toLocaleDateString('pt-BR');
  }

  onClearForm(): void {
    if (confirm('Tem certeza que deseja limpar todos os campos?')) {
      this.servico = {
        descricaoProblema: '',
        servicosRealizados: '',
        pecasUtilizadas: '',
        valorMaoDeObra: 0,
        valorPecas: 0,
        valorTotal: 0,
        status: StatusServico.Aberto,
        dataEntrada: new Date().toISOString().split('T')[0],
        dataConclusao: undefined,
        veiculoId: 0,
        clienteId: 0,
        observacoes: ''
      };
      this.veiculos = [];
      this.error = '';
      this.success = '';
    }
  }

  onCancel(): void {
    if (this.hasUnsavedChanges()) {
      if (confirm('Tem alterações não salvas. Tem certeza que deseja sair?')) {
        this.router.navigate(['/servicos']);
      }
    } else {
      this.router.navigate(['/servicos']);
    }
  }

  private hasUnsavedChanges(): boolean {
    return !!(this.servico.descricaoProblema || this.servico.servicosRealizados || this.servico.pecasUtilizadas || 
             this.servico.valorMaoDeObra || this.servico.valorPecas || this.servico.observacoes || 
             this.servico.clienteId || this.servico.veiculoId);
  }

  get pageTitle(): string {
    return this.isEditing ? 'Editar Serviço' : 'Novo Serviço';
  }

  get submitButtonText(): string {
    return this.isEditing ? 'Atualizar' : 'Cadastrar';
  }

  clearMessages(): void {
    this.error = '';
    this.success = '';
  }

  private extractError(err: any, fallback: string): string {
    return err?.error?.message || err?.error || fallback;
  }

  get totalValue(): number {
    return (this.servico.valorMaoDeObra || 0) + (this.servico.valorPecas || 0);
  }
}
