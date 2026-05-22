import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Veiculo, Cliente } from '../../../core/models';
import { ApiService } from '../../../core/api';

@Component({
  selector: 'app-veiculo-list',
  templateUrl: './veiculo-list.component.html',
  styleUrls: ['./veiculo-list.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class VeiculoListComponent implements OnInit, OnDestroy {
  veiculos: Veiculo[] = [];
  clientes: Cliente[] = [];
  filteredVeiculos: Veiculo[] = [];
  loading = false;
  error = '';
  sucesso = '';
  searchTerm = '';
  selectedCliente = 0;
  apenasAtivos = true;

  private destroy$ = new Subject<void>();

  constructor(
    private apiService: ApiService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadData(): void {
    this.loading = true;
    this.error = '';

    // Load both veiculos and clientes
    this.apiService.getVeiculos(this.apenasAtivos).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (veiculos) => {
        this.veiculos = veiculos;
        this.applyFilters();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.loading = false;
        this.error = 'Erro ao carregar veículos. Tente novamente.';
        console.error('Error loading veiculos:', err);
        this.cdr.detectChanges();
      }
    });

    this.apiService.getClientes().pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (clientes) => {
        this.clientes = clientes;
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  onSearch(): void {
    this.applyFilters();
  }

  onClienteFilterChange(): void {
    this.applyFilters();
  }

  onAtivosFilterChange(): void {
    this.loadData();
  }

  private applyFilters(): void {
    this.filteredVeiculos = this.veiculos.filter(veiculo => {
      // Search filter
      const searchMatch = !this.searchTerm || 
        veiculo.placa.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        veiculo.marca.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        veiculo.modelo.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        veiculo.cor?.toLowerCase().includes(this.searchTerm.toLowerCase());

      // Cliente filter
      const clienteMatch = !+this.selectedCliente || veiculo.clienteId === +this.selectedCliente;

      return searchMatch && clienteMatch;
    });
  }

  getClienteNome(clienteId: number): string {
    const cliente = this.clientes.find(c => c.id === clienteId);
    return cliente ? cliente.nome : 'Cliente não encontrado';
  }

  onEditVeiculo(veiculo: Veiculo): void {
    this.router.navigate(['/veiculos', veiculo.id]);
  }

  onAddVeiculo(): void {
    this.router.navigate(['/veiculos', 'novo']);
  }

  onDeleteVeiculo(veiculo: Veiculo): void {
    if (confirm(`Tem certeza que deseja excluir o veículo ${veiculo.placa} - ${veiculo.marca} ${veiculo.modelo}?`)) {
      this.apiService.deleteVeiculo(veiculo.id!).subscribe({
        next: () => {
          this.loadData();
        },
        error: (err) => {
          this.error = err?.error?.message || 'Erro ao excluir veículo. Tente novamente.';
          this.cdr.detectChanges();
        }
      });
    }
  }

  onToggleStatus(veiculo: Veiculo): void {
    const ativando = !veiculo.ativo;
    const action = ativando ? 'ativar' : 'desativar';
    const msg = ativando
      ? `Tem certeza que deseja ativar o veículo ${veiculo.placa}?`
      : `Desativar o veículo ${veiculo.placa}?\n\nO veículo será mantido no sistema e pode ser reativado a qualquer momento.`;

    if (confirm(msg)) {
      const payload = {
        id: veiculo.id!,
        clienteId: veiculo.clienteId,
        placa: veiculo.placa,
        marca: veiculo.marca,
        modelo: veiculo.modelo,
        ano: veiculo.ano,
        cor: veiculo.cor || '',
        quilometragemAtual: veiculo.quilometragemAtual || 0,
        observacoes: veiculo.observacoes || '',
        ativo: ativando
      };
      this.apiService.updateVeiculo(veiculo.id!, payload).subscribe({
        next: () => {
          if (!ativando && this.apenasAtivos) {
            veiculo.ativo = false;
            this.applyFilters();
            this.sucesso = `Veículo ${veiculo.placa} desativado. Desmarque "Apenas ativos" para visualizá-lo.`;
            setTimeout(() => { this.sucesso = ''; this.cdr.detectChanges(); }, 5000);
            this.cdr.detectChanges();
          } else {
            this.loadData();
          }
        },
        error: (err) => {
          this.error = err?.error?.message || `Erro ao ${action} veículo. Tente novamente.`;
          this.cdr.detectChanges();
        }
      });
    }
  }

  clearSearch(): void {
    this.searchTerm = '';
    this.selectedCliente = 0;
    this.applyFilters();
  }

  getStatusBadgeClass(veiculo: Veiculo): string {
    return veiculo.ativo ? 'status-active' : 'status-inactive';
  }

  getStatusText(veiculo: Veiculo): string {
    return veiculo.ativo ? 'Ativo' : 'Inativo';
  }

  getAnoFormatado(ano: number): string {
    return ano.toString();
  }

  getPlacaFormatada(placa: string): string {
    if (!placa) return '';
    
    // Format old pattern ABC-1234
    if (placa.length === 7) {
      return placa.slice(0, 3) + '-' + placa.slice(3);
    }
    
    // Format new pattern ABC1D23
    if (placa.length === 7) {
      return placa.slice(0, 3) + '-' + placa.slice(3, 4) + placa.slice(4, 5) + '-' + placa.slice(5);
    }
    
    return placa;
  }

  get totalCount(): number {
    return this.filteredVeiculos.length;
  }

  get activeCount(): number {
    return this.filteredVeiculos.filter(v => v.ativo).length;
  }

  get inactiveCount(): number {
    return this.filteredVeiculos.filter(v => !v.ativo).length;
  }
}
