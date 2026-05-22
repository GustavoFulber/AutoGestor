import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LgpdService } from '../../../core/services/lgpd.service';
import { SolicitacaoLgpd, TipoSolicitacaoLgpd, TIPOS_SOLICITACAO_LGPD } from '../../../core/models/lgpd';
import { PublicHeaderComponent } from '../../../shared/public-header/public-header.component';

@Component({
  selector: 'app-solicitacao-lgpd',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, PublicHeaderComponent],
  templateUrl: './solicitacao-lgpd.component.html',
  styleUrls: ['./solicitacao-lgpd.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SolicitacaoLgpdComponent implements OnInit {
  form: FormGroup;
  tipos = TIPOS_SOLICITACAO_LGPD;
  minhasSolicitacoes: SolicitacaoLgpd[] = [];
  isLoading = false;
  enviado = false;
  erro = '';

  constructor(
    private fb: FormBuilder,
    private lgpdService: LgpdService,
    private cdr: ChangeDetectorRef
  ) {
    this.form = this.fb.group({
      tipoSolicitacao: [null, Validators.required],
      descricao: ['', [Validators.required, Validators.minLength(20), Validators.maxLength(2000)]]
    });
  }

  ngOnInit(): void {
    this.carregarSolicitacoes();
  }

  carregarSolicitacoes(): void {
    this.lgpdService.listarMinhasSolicitacoes().subscribe({
      next: (lista) => {
        this.minhasSolicitacoes = lista;
        this.cdr.markForCheck();
      },
      error: () => {}
    });
  }

  onSubmit(): void {
    if (this.form.invalid || this.isLoading) {
      this.form.markAllAsTouched();
      this.cdr.markForCheck();
      return;
    }
    this.isLoading = true;
    this.erro = '';

    const tipoSolicitacao = Number(this.form.value.tipoSolicitacao) as TipoSolicitacaoLgpd;
    const { descricao } = this.form.value;

    this.lgpdService.criarSolicitacao(tipoSolicitacao, descricao).subscribe({
      next: () => {
        this.enviado = true;
        this.isLoading = false;
        this.form.reset();
        this.carregarSolicitacoes();
        this.cdr.markForCheck();
      },
      error: (err) => {
        if (err?.status === 401) {
          this.erro = 'Você precisa estar logado para enviar uma solicitação. Faça login e tente novamente.';
        } else {
          this.erro = err?.error?.message || 'Não foi possível enviar a solicitação. Verifique os dados e tente novamente.';
        }
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  get tipoSolicitacao() { return this.form.get('tipoSolicitacao'); }
  get descricao() { return this.form.get('descricao'); }
}
