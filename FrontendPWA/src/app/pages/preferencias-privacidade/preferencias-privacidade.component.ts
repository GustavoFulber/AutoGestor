import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { LgpdService } from '../../core/services/lgpd.service';
import { PreferenciasCookies } from '../../core/models/lgpd';

@Component({
  selector: 'app-preferencias-privacidade',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './preferencias-privacidade.component.html',
  styleUrls: ['./preferencias-privacidade.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PreferenciasPrivacidadeComponent implements OnInit {
  preferencias: Omit<PreferenciasCookies, 'dataAceite'> = { essenciais: true, analytics: false, marketing: false };
  salvo = false;

  constructor(
    private lgpdService: LgpdService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const salvas = this.lgpdService.obterPreferenciasCookies();
    if (salvas) {
      this.preferencias = { essenciais: salvas.essenciais, analytics: salvas.analytics, marketing: salvas.marketing };
    }
  }

  salvar(): void {
    this.lgpdService.salvarPreferenciasCookies(this.preferencias);
    this.salvo = true;
    this.cdr.markForCheck();
    setTimeout(() => {
      this.salvo = false;
      this.cdr.markForCheck();
    }, 3000);
  }

  aceitarTodos(): void {
    this.preferencias = { essenciais: true, analytics: true, marketing: false };
    this.salvar();
  }

  apenasEssenciais(): void {
    this.preferencias = { essenciais: true, analytics: false, marketing: false };
    this.salvar();
  }
}
