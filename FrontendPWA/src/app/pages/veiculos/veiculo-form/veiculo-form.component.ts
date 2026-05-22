import { Component, OnInit, OnDestroy, ChangeDetectorRef, DestroyRef, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable, Subscription } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Veiculo, Cliente } from '../../../core/models';
import { ApiService } from '../../../core/api';

@Component({
  selector: 'app-veiculo-form',
  templateUrl: './veiculo-form.component.html',
  styleUrls: ['./veiculo-form.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class VeiculoFormComponent implements OnInit, OnDestroy {
  maxAno = new Date().getFullYear() + 1;

  veiculo: Partial<Veiculo> = {
    placa: '',
    marca: '',
    modelo: '',
    ano: new Date().getFullYear(),
    cor: '',
    clienteId: 0,
    ativo: true
  };

  private veiculoOriginal: Partial<Veiculo> = {};

  clientes: Cliente[] = [];
  isEditing = false;
  loading = false;
  loadingClientes = false;
  error = '';
  success = '';
  
  private routeSub?: Subscription;
  private destroyRef = inject(DestroyRef);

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
        this.loadVeiculo(+id);
      }
    });
  }

  ngOnDestroy(): void {
    this.routeSub?.unsubscribe();
  }

  private loadVeiculo(id: number): void {
    this.loading = true;
    this.apiService.getVeiculo(id).subscribe({
      next: (veiculo) => {
        this.veiculo = { ...veiculo };
        this.veiculoOriginal = { ...veiculo };
        this.loading = false;
        this.error = '';
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.error = 'Erro ao carregar veículo. Tente novamente.';
        this.cdr.detectChanges();
      }
    });
  }

  private loadClientes(): void {
    this.loadingClientes = true;
    this.apiService.getClientes(true)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (clientes) => {
          this.clientes = clientes;
          this.loadingClientes = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.loadingClientes = false;
          this.cdr.detectChanges();
          console.error('Erro ao carregar clientes:', err);
        }
      });
  }

  onSubmit(): void {
    if (!this.validateForm()) {
      return;
    }

    this.loading = true;
    this.error = '';
    this.success = '';

    if (this.isEditing && this.veiculo.id) {
      this.apiService.updateVeiculo(this.veiculo.id, this.veiculo).subscribe({
        next: () => {
          this.loading = false;
          this.veiculoOriginal = { ...this.veiculo };
          this.success = 'Veículo atualizado com sucesso!';
          this.cdr.detectChanges();
          setTimeout(() => { this.router.navigate(['/veiculos']); }, 1500);
        },
        error: (err: any) => {
          this.loading = false;
          this.error = this.extractError(err, 'Erro ao atualizar veículo.');
          this.cdr.detectChanges();
        }
      });
    } else {
      this.apiService.createVeiculo(this.veiculo).subscribe({
        next: () => {
          this.loading = false;
          this.success = 'Veículo cadastrado com sucesso!';
          this.cdr.detectChanges();
          setTimeout(() => { this.router.navigate(['/veiculos']); }, 1500);
        },
        error: (err: any) => {
          this.loading = false;
          if (err?.status === 409 && err?.error?.duplicado) {
            const veiculoId = err.error.veiculoExistenteId;
            const msg = 'Este veículo já está cadastrado para este cliente.';
            if (confirm(`${msg}\n\nDeseja abrir o cadastro existente para edição?`)) {
              this.router.navigate(['/veiculos', veiculoId]);
            } else {
              this.error = msg;
            }
          } else {
            this.error = this.extractError(err, 'Erro ao cadastrar veículo.');
          }
          this.cdr.detectChanges();
        }
      });
    }
  }

  private validateForm(): boolean {
    if (!this.veiculo.placa || this.veiculo.placa.trim().length < 7) {
      this.error = 'Placa é obrigatória e deve ter pelo menos 7 caracteres.';
      return false;
    }

    if (!this.validatePlaca(this.veiculo.placa)) {
      this.error = 'Placa inválida. Use o formato ABC-1234 ou ABC1D23.';
      return false;
    }

    if (!this.veiculo.clienteId || this.veiculo.clienteId <= 0) {
      this.error = 'Cliente é obrigatório.';
      return false;
    }

    if (this.veiculo.ano && (this.veiculo.ano < 1900 || this.veiculo.ano > this.maxAno)) {
      this.error = 'Ano inválido.';
      return false;
    }

    return true;
  }

  private validatePlaca(placa: string): boolean {
    const placaRegex = /^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$/;
    const placaMercosulRegex = /^[A-Z]{3}[0-9]{1}[A-Z]{1}[0-9]{2}$/;
    const cleaned = placa.toUpperCase().replace(/[^A-Z0-9]/g, '');
    
    return placaRegex.test(cleaned) || placaMercosulRegex.test(cleaned);
  }

  onPlacaChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.veiculo.placa = this.formatPlaca(input.value);
  }

  private formatPlaca(value: string): string {
    const cleaned = value.toUpperCase().replace(/[^A-Z0-9]/g, '');
    
    if (cleaned.length <= 3) {
      return cleaned;
    } else if (cleaned.length <= 4) {
      return `${cleaned.slice(0, 3)}-${cleaned.slice(3)}`;
    } else if (cleaned.length <= 5) {
      return `${cleaned.slice(0, 3)}-${cleaned.slice(3, 4)}${cleaned.slice(4, 5) || ''}`;
    } else if (cleaned.length <= 6) {
      return `${cleaned.slice(0, 3)}-${cleaned.slice(3, 4)}${cleaned.slice(4, 5)}${cleaned.slice(5, 6) || ''}`;
    } else {
      return `${cleaned.slice(0, 3)}-${cleaned.slice(3, 4)}${cleaned.slice(4, 5)}${cleaned.slice(5, 7)}`;
    }
  }

  getClienteNome(clienteId: number): string {
    const cliente = this.clientes.find(c => c.id === clienteId);
    return cliente ? cliente.nome : 'Cliente não encontrado';
  }

  onClearForm(): void {
    if (confirm('Tem certeza que deseja limpar todos os campos?')) {
      this.veiculo = {
        placa: '',
        marca: '',
        modelo: '',
        ano: new Date().getFullYear(),
        cor: '',
        clienteId: 0,
        ativo: true
      };
      this.error = '';
      this.success = '';
    }
  }

  onCancel(): void {
    if (this.hasUnsavedChanges()) {
      if (confirm('Tem alterações não salvas. Tem certeza que deseja sair?')) {
        this.router.navigate(['/veiculos']);
      }
    } else {
      this.router.navigate(['/veiculos']);
    }
  }

  private hasUnsavedChanges(): boolean {
    if (!this.isEditing) {
      return !!(this.veiculo.placa || this.veiculo.marca || this.veiculo.modelo ||
               this.veiculo.cor || this.veiculo.clienteId);
    }
    const o = this.veiculoOriginal;
    return this.veiculo.placa !== o.placa ||
           this.veiculo.marca !== o.marca ||
           this.veiculo.modelo !== o.modelo ||
           this.veiculo.ano !== o.ano ||
           this.veiculo.cor !== o.cor ||
           this.veiculo.clienteId !== o.clienteId ||
           this.veiculo.quilometragemAtual !== o.quilometragemAtual ||
           this.veiculo.observacoes !== o.observacoes;
  }

  get pageTitle(): string {
    return this.isEditing ? 'Editar Veículo' : 'Novo Veículo';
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
