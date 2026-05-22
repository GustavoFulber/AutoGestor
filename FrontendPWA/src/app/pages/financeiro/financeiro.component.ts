import { Component, OnInit, ChangeDetectorRef, DestroyRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { environment } from '../../../environments/environment';
import { PixService, PixResponse } from '../../core/services/pix.service';
import { PixModalComponent } from '../../components/pix-modal/pix-modal.component';

interface MovimentacaoFinanceira {
  id: number;
  tipo: number;
  data: string;
  descricao: string;
  categoria: number;
  valor: number;
  observacoes: string;
  servicoId?: number;
}

interface SaldoResponse {
  totalEntradas: number;
  totalSaidas: number;
  saldo: number;
}

@Component({
  selector: 'app-financeiro',
  templateUrl: './financeiro.component.html',
  styleUrls: ['./financeiro.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, PixModalComponent]
})
export class FinanceiroComponent implements OnInit {
  private readonly API = environment.apiUrl;

  movimentacoes: MovimentacaoFinanceira[] = [];
  saldo: SaldoResponse = { totalEntradas: 0, totalSaidas: 0, saldo: 0 };
  isLoading = false;
  salvandoForm = false;
  erroForm = '';
  showForm = false;
  form!: FormGroup;
  filtroTipo: '' | '1' | '2' = '';
  filtroDataInicial = '';
  filtroDataFinal = '';
  filtroCategoria = '';

  readonly categorias: Record<number, string> = {
    1: 'Serviço', 2: 'Peças', 3: 'Adiantamento', 4: 'Outros Recebimentos',
    5: 'Compra de Peças', 6: 'Ferramentas', 7: 'Aluguel',
    8: 'Energia', 9: 'Água', 10: 'Salários', 11: 'Outras Despesas'
  };

  readonly categoriasEntrada = [1, 2, 3, 4];
  readonly categoriasSaida = [5, 6, 7, 8, 9, 10, 11];

  pixModalVisivel = false;
  pixData: PixResponse | null = null;
  gerandoPix: number | null = null;

  private destroyRef = inject(DestroyRef);

  constructor(private http: HttpClient, private fb: FormBuilder, private cdr: ChangeDetectorRef, private pixService: PixService) {}

  ngOnInit(): void {
    this.initForm();
    this.load();
  }

  initForm(): void {
    this.form = this.fb.group({
      tipo: [1, Validators.required],
      descricao: ['', [Validators.required, Validators.minLength(3)]],
      categoria: [1, Validators.required],
      valor: [null, [Validators.required, Validators.min(0.01)]],
      data: [new Date().toISOString().substring(0, 10), Validators.required],
      observacoes: ['']
    });
  }

  private buildParams(): string {
    const p: string[] = [];
    if (this.filtroDataInicial) p.push(`dataInicial=${this.filtroDataInicial}`);
    if (this.filtroDataFinal) p.push(`dataFinal=${this.filtroDataFinal}`);
    if (this.filtroCategoria) p.push(`categoria=${this.filtroCategoria}`);
    if (this.filtroTipo) p.push(`tipo=${this.filtroTipo}`);
    return p.length ? `?${p.join('&')}` : '';
  }

  load(): void {
    this.isLoading = true;
    const qs = this.buildParams();
    this.http.get<MovimentacaoFinanceira[]>(`${this.API}/movimentacoesfinanceiras${qs}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => { this.movimentacoes = data; this.isLoading = false; this.cdr.detectChanges(); },
        error: () => { this.isLoading = false; this.cdr.detectChanges(); }
      });
    this.http.get<SaldoResponse>(`${this.API}/movimentacoesfinanceiras/saldo${qs}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => { this.saldo = data; this.cdr.detectChanges(); },
        error: () => { this.cdr.detectChanges(); }
      });
  }

  aplicarFiltros(): void { this.load(); }

  limparFiltros(): void {
    this.filtroDataInicial = '';
    this.filtroDataFinal = '';
    this.filtroCategoria = '';
    this.filtroTipo = '';
    this.load();
  }

  get filtradas(): MovimentacaoFinanceira[] {
    return this.movimentacoes;
  }

  get categoriasDisponiveis(): number[] {
    const tipo = +this.form.get('tipo')?.value;
    return tipo === 1 ? this.categoriasEntrada : this.categoriasSaida;
  }

  onTipoChange(): void {
    const tipo = +this.form.get('tipo')?.value;
    const primeiraCat = tipo === 1 ? 1 : 5;
    this.form.get('categoria')?.setValue(primeiraCat);
  }

  salvar(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.erroForm = '';
    const valorStr = String(this.form.value.valor ?? '').replace(/\./g, '').replace(',', '.');
    const valor = parseFloat(valorStr);
    if (!valor || valor <= 0) {
      this.erroForm = 'Informe um valor válido maior que zero.';
      return;
    }
    const payload = {
      ...this.form.value,
      valor,
      tipo: Number(this.form.value.tipo),
      categoria: Number(this.form.value.categoria)
    };
    this.salvandoForm = true;
    this.http.post<MovimentacaoFinanceira>(`${this.API}/movimentacoesfinanceiras`, payload)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.salvandoForm = false;
          this.showForm = false;
          this.initForm();
          this.load();
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.salvandoForm = false;
          this.erroForm = err?.error?.message || 'Erro ao salvar movimentação. Verifique os dados e tente novamente.';
          this.cdr.detectChanges();
        }
      });
  }

  excluir(id: number): void {
    if (!confirm('Confirma a exclusão desta movimentação?')) return;
    this.http.delete(`${this.API}/movimentacoesfinanceiras/${id}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.load()
      });
  }

  gerarPix(m: MovimentacaoFinanceira): void {
    if (m.valor <= 0) {
      alert('Não é possível gerar Pix para valor zerado ou inválido.');
      return;
    }
    this.gerandoPix = m.id;
    this.pixService.gerar({ origem: 'MOVIMENTACAO', origemId: m.id, valor: m.valor, descricao: m.descricao }).subscribe({
      next: (data) => {
        this.pixData = data;
        this.pixModalVisivel = true;
        this.gerandoPix = null;
        this.cdr.detectChanges();
      },
      error: (err) => {
        const msg = err?.error?.message ?? 'Não foi possível gerar o Pix. Tente novamente.';
        alert(msg);
        this.gerandoPix = null;
        this.cdr.detectChanges();
      }
    });
  }

  fecharPixModal(): void {
    this.pixModalVisivel = false;
    this.pixData = null;
  }

  tipoLabel(tipo: number): string { return tipo === 1 ? 'Entrada' : 'Saída'; }
  categoriaLabel(cat: number): string { return this.categorias[cat] ?? 'Outro'; }
}
