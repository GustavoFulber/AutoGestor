import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { Cliente } from '../../core/models';
import { ApiService } from '../../core/api';

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.component.html',
  styleUrls: ['./clientes.component.scss'],
  standalone: true,
  imports: [CommonModule, DatePipe, RouterModule]
})
export class ClientesComponent implements OnInit {
  clientes: Cliente[] = [];
  filteredClientes: Cliente[] = [];
  searchTerm = '';
  loading = false;
  error = '';

  constructor(
    private apiService: ApiService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadClientes();
  }

  loadClientes(): void {
    this.loading = true;
    this.error = '';
    this.apiService.getClientes(true).subscribe({
      next: (dados) => {
        this.clientes = dados;
        this.filteredClientes = [...dados];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.error = 'Não foi possível carregar os clientes. Tente novamente.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(event: Event): void {
    this.searchTerm = (event.target as HTMLInputElement).value;
    this.filterClientes(this.searchTerm);
  }

  onSearchClear(): void {
    this.searchTerm = '';
    this.filteredClientes = [...this.clientes];
  }

  private filterClientes(term: string): void {
    const t = term.toLowerCase();
    this.filteredClientes = t
      ? this.clientes.filter(c =>
          c.nome.toLowerCase().includes(t) ||
          c.telefone.includes(term) ||
          c.cpfCnpj.includes(term) ||
          (c.whatsapp ?? '').includes(term)
        )
      : [...this.clientes];
  }

  onEdit(cliente: Cliente): void {
    this.router.navigate(['/clientes', cliente.id, 'editar']);
  }

  onView(cliente: Cliente): void {
    this.router.navigate(['/clientes', cliente.id]);
  }

  onNewCliente(): void {
    this.router.navigate(['/clientes', 'novo']);
  }

  onDelete(cliente: Cliente): void {
    if (confirm(`Tem certeza que deseja excluir o cliente "${cliente.nome}"?`)) {
      this.loading = true;
      this.apiService.deleteCliente(cliente.id).subscribe({
        next: () => { this.loadClientes(); },
        error: () => {
          this.loading = false;
          this.error = 'Erro ao excluir cliente. Tente novamente.';
        }
      });
    }
  }

  onToggleStatus(cliente: Cliente): void {
    const novoStatus = !cliente.ativo;
    const acao = novoStatus ? 'ativar' : 'desativar';
    if (confirm(`Tem certeza que deseja ${acao} o cliente "${cliente.nome}"?`)) {
      this.loading = true;
      const payload = {
        id: cliente.id,
        nome: cliente.nome,
        telefone: cliente.telefone || '',
        whatsapp: cliente.whatsapp || '',
        cpfCnpj: cliente.cpfCnpj || '',
        endereco: cliente.endereco || '',
        observacoes: cliente.observacoes || '',
        ativo: novoStatus
      };
      this.apiService.updateCliente(cliente.id, payload).subscribe({
        next: () => { this.loadClientes(); },
        error: () => {
          this.loading = false;
          this.error = `Erro ao ${acao} cliente. Tente novamente.`;
          this.cdr.detectChanges();
        }
      });
    }
  }

  formatTelefone(telefone: string): string {
    if (!telefone) return '';
    const n = telefone.replace(/\D/g, '');
    if (n.length === 11) return `(${n.slice(0, 2)}) ${n.slice(2, 7)}-${n.slice(7)}`;
    if (n.length === 10) return `(${n.slice(0, 2)}) ${n.slice(2, 6)}-${n.slice(6)}`;
    return telefone;
  }

  formatCpfCnpj(cpfCnpj: string): string {
    if (!cpfCnpj) return '';
    const n = cpfCnpj.replace(/\D/g, '');
    if (n.length === 11)
      return `${n.slice(0, 3)}.${n.slice(3, 6)}.${n.slice(6, 9)}-${n.slice(9)}`;
    if (n.length === 14)
      return `${n.slice(0, 2)}.${n.slice(2, 5)}.${n.slice(5, 8)}/${n.slice(8, 12)}-${n.slice(12)}`;
    return cpfCnpj;
  }

  getStatusLabel(ativo: boolean): string { return ativo ? 'Ativo' : 'Inativo'; }
  getStatusColor(ativo: boolean): string { return ativo ? '#28a745' : '#dc3545'; }
  getStatusBgColor(ativo: boolean): string {
    return ativo ? 'rgba(40,167,69,0.1)' : 'rgba(220,53,69,0.1)';
  }

  trackByClienteId(_index: number, cliente: Cliente): number { return cliente.id; }
}
