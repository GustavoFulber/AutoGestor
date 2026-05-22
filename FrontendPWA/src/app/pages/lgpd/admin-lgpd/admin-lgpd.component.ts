import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { LgpdService } from '../../../core/services/lgpd.service';
import { SolicitacaoLgpd, StatusSolicitacaoLgpd } from '../../../core/models/lgpd';

@Component({
  selector: 'app-admin-lgpd',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './admin-lgpd.component.html',
  styleUrls: ['./admin-lgpd.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminLgpdComponent implements OnInit {
  solicitacoes: SolicitacaoLgpd[] = [];
  isLoading = true;
  respondendo: number | null = null;
  respostaTexto = '';
  novoStatus: StatusSolicitacaoLgpd = StatusSolicitacaoLgpd.Concluida;
  StatusSolicitacao = StatusSolicitacaoLgpd;

  constructor(
    private lgpdService: LgpdService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.isLoading = true;
    this.lgpdService.listarTodasSolicitacoes().subscribe({
      next: (lista) => {
        this.solicitacoes = lista;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  iniciarResposta(id: number): void {
    this.respondendo = id;
    this.respostaTexto = '';
    this.novoStatus = StatusSolicitacaoLgpd.Concluida;
    this.cdr.markForCheck();
  }

  cancelarResposta(): void {
    this.respondendo = null;
    this.cdr.markForCheck();
  }

  enviarResposta(id: number): void {
    if (!this.respostaTexto.trim()) return;

    this.lgpdService.responderSolicitacao(id, this.novoStatus, this.respostaTexto).subscribe({
      next: () => {
        this.respondendo = null;
        this.carregar();
      },
      error: () => {}
    });
  }
}
