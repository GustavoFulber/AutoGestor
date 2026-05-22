import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable, Subscription } from 'rxjs';
import { Cliente } from '../../../core/models';
import { ApiService } from '../../../core/api';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-cliente-form',
  templateUrl: './cliente-form.component.html',
  styleUrls: ['./cliente-form.component.scss'],
  standalone: true,
  imports: [FormsModule, CommonModule]
})
export class ClienteFormComponent implements OnInit, OnDestroy {
  cliente: Partial<Cliente> = {
    nome: '',
    telefone: '',
    whatsapp: '',
    cpfCnpj: '',
    endereco: '',
    observacoes: '',
    ativo: true
  };

  private clienteOriginal: Partial<Cliente> = {};

  isEditing = false;
  loading = false;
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
    this.routeSub = this.route.params.subscribe(params => {
      const id = params['id'];
      
      if (id && id !== 'novo') {
        this.isEditing = true;
        this.loadCliente(+id);
      }
    });
  }

  ngOnDestroy(): void {
    this.routeSub?.unsubscribe();
  }

  private loadCliente(id: number): void {
    this.loading = true;
    this.apiService.getCliente(id).subscribe({
      next: (cliente) => {
        this.cliente = { ...cliente };
        this.clienteOriginal = { ...cliente };
        this.loading = false;
        this.error = '';
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.error = 'Erro ao carregar cliente. Tente novamente.';
        this.cdr.detectChanges();
      }
    });
  }

  onSubmit(): void {
    this.clearMessages();
    if (!this.validateForm()) {
      return;
    }

    this.loading = true;
    this.error = '';
    this.success = '';

    if (this.isEditing && this.cliente.id) {
      this.apiService.updateCliente(this.cliente.id, this.cliente).subscribe({
        next: () => {
          this.loading = false;
          this.clienteOriginal = { ...this.cliente };
          this.success = 'Cliente atualizado com sucesso!';
          this.cdr.detectChanges();
          setTimeout(() => { this.router.navigate(['/clientes']); }, 1500);
        },
        error: (err: any) => {
          this.loading = false;
          this.error = this.extractError(err, 'Erro ao atualizar cliente.');
          this.cdr.detectChanges();
        }
      });
    } else {
      this.apiService.createCliente(this.cliente).subscribe({
        next: () => {
          this.loading = false;
          this.success = 'Cliente cadastrado com sucesso!';
          this.cdr.detectChanges();
          setTimeout(() => { this.router.navigate(['/clientes']); }, 1500);
        },
        error: (err: any) => {
          this.loading = false;
          this.error = this.extractError(err, 'Erro ao cadastrar cliente.');
          this.cdr.detectChanges();
        }
      });
    }
  }

  private validateForm(): boolean {
    if (!this.cliente.nome || this.cliente.nome.trim().length < 3) {
      this.error = 'Nome é obrigatório e deve ter pelo menos 3 caracteres.';
      return false;
    }

    if (this.cliente.telefone && !this.validateTelefone(this.cliente.telefone)) {
      this.error = 'Telefone inválido. Use o formato (XX) XXXXX-XXXX.';
      return false;
    }

    if (this.cliente.whatsapp && !this.validateTelefone(this.cliente.whatsapp)) {
      this.error = 'WhatsApp inválido. Use o formato (XX) XXXXX-XXXX.';
      return false;
    }

    if (this.cliente.cpfCnpj && !this.validateCpfCnpj(this.cliente.cpfCnpj)) {
      this.error = 'CPF/CNPJ inválido.';
      return false;
    }

    return true;
  }

  private validateTelefone(telefone: string): boolean {
    const cleaned = telefone.replace(/\D/g, '');
    return cleaned.length === 10 || cleaned.length === 11;
  }

  private validateCpfCnpj(cpfCnpj: string): boolean {
    const cleaned = cpfCnpj.replace(/\D/g, '');
    return cleaned.length === 11 || cleaned.length === 14;
  }

  onTelefoneChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.cliente.telefone = this.formatTelefone(input.value);
  }

  onWhatsAppChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.cliente.whatsapp = this.formatTelefone(input.value);
  }

  onCpfCnpjChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.cliente.cpfCnpj = this.formatCpfCnpj(input.value);
  }

  private formatTelefone(value: string): string {
    const cleaned = value.replace(/\D/g, '');
    
    if (cleaned.length <= 2) {
      return cleaned;
    } else if (cleaned.length <= 6) {
      return `(${cleaned.slice(0, 2)}) ${cleaned.slice(2)}`;
    } else if (cleaned.length <= 10) {
      return `(${cleaned.slice(0, 2)}) ${cleaned.slice(2, 6)}-${cleaned.slice(6)}`;
    } else {
      return `(${cleaned.slice(0, 2)}) ${cleaned.slice(2, 7)}-${cleaned.slice(7, 11)}`;
    }
  }

  private formatCpfCnpj(value: string): string {
    const cleaned = value.replace(/\D/g, '');
    
    // CPF formatting
    if (cleaned.length <= 11) {
      if (cleaned.length <= 3) {
        return cleaned;
      } else if (cleaned.length <= 6) {
        return `${cleaned.slice(0, 3)}.${cleaned.slice(3)}`;
      } else if (cleaned.length <= 9) {
        return `${cleaned.slice(0, 3)}.${cleaned.slice(3, 6)}.${cleaned.slice(6)}`;
      } else {
        return `${cleaned.slice(0, 3)}.${cleaned.slice(3, 6)}.${cleaned.slice(6, 9)}-${cleaned.slice(9, 11)}`;
      }
    }
    
    // CNPJ formatting
    if (cleaned.length <= 2) {
      return cleaned;
    } else if (cleaned.length <= 5) {
      return `${cleaned.slice(0, 2)}.${cleaned.slice(2)}`;
    } else if (cleaned.length <= 8) {
      return `${cleaned.slice(0, 2)}.${cleaned.slice(2, 5)}.${cleaned.slice(5, 8)}`;
    } else if (cleaned.length <= 12) {
      return `${cleaned.slice(0, 2)}.${cleaned.slice(2, 5)}.${cleaned.slice(5, 8)}/${cleaned.slice(8, 12)}`;
    } else {
      return `${cleaned.slice(0, 2)}.${cleaned.slice(2, 5)}.${cleaned.slice(5, 8)}/${cleaned.slice(8, 12)}-${cleaned.slice(12, 14)}`;
    }
  }

  copyTelefoneToWhatsApp(): void {
    if (this.cliente.telefone) {
      this.cliente.whatsapp = this.cliente.telefone;
    }
  }

  onClearForm(): void {
    if (confirm('Tem certeza que deseja limpar todos os campos?')) {
      this.cliente = {
        nome: '',
        telefone: '',
        whatsapp: '',
        cpfCnpj: '',
        endereco: '',
        observacoes: '',
        ativo: true
      };
      this.error = '';
      this.success = '';
    }
  }

  onCancel(): void {
    if (this.hasUnsavedChanges()) {
      if (confirm('Tem alterações não salvas. Tem certeza que deseja sair?')) {
        this.router.navigate(['/clientes']);
      }
    } else {
      this.router.navigate(['/clientes']);
    }
  }

  private hasUnsavedChanges(): boolean {
    if (!this.isEditing) {
      return !!(this.cliente.nome || this.cliente.telefone || this.cliente.cpfCnpj ||
               this.cliente.endereco || this.cliente.observacoes);
    }
    const o = this.clienteOriginal;
    return this.cliente.nome !== o.nome ||
           this.cliente.telefone !== o.telefone ||
           this.cliente.whatsapp !== o.whatsapp ||
           this.cliente.cpfCnpj !== o.cpfCnpj ||
           this.cliente.endereco !== o.endereco ||
           this.cliente.observacoes !== o.observacoes;
  }

  get pageTitle(): string {
    return this.isEditing ? 'Editar Cliente' : 'Novo Cliente';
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
}
