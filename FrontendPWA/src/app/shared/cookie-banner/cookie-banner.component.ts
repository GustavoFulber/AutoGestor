import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { LgpdService } from '../../core/services/lgpd.service';

@Component({
  selector: 'app-cookie-banner',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './cookie-banner.component.html',
  styleUrls: ['./cookie-banner.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CookieBannerComponent implements OnInit {
  visivel = false;
  mostrarPersonalizar = false;
  analytics = false;

  constructor(
    private lgpdService: LgpdService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.visivel = !this.lgpdService.aceitouCookies();
    this.cdr.markForCheck();
  }

  aceitarTodos(): void {
    this.lgpdService.salvarPreferenciasCookies({ essenciais: true, analytics: true, marketing: false });
    this.visivel = false;
    this.cdr.markForCheck();
  }

  apenasEssenciais(): void {
    this.lgpdService.salvarPreferenciasCookies({ essenciais: true, analytics: false, marketing: false });
    this.visivel = false;
    this.cdr.markForCheck();
  }

  salvarPersonalizados(): void {
    this.lgpdService.salvarPreferenciasCookies({ essenciais: true, analytics: this.analytics, marketing: false });
    this.visivel = false;
    this.cdr.markForCheck();
  }
}
