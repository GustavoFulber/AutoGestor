import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { PublicHeaderComponent } from '../../shared/public-header/public-header.component';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-redefinir-senha',
  templateUrl: './redefinir-senha.component.html',
  styleUrls: ['./redefinir-senha.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, PublicHeaderComponent]
})
export class RedefinirSenhaComponent implements OnInit {
  token = '';
  novaSenha = '';
  confirmarSenha = '';
  showSenha = false;
  showConfirmar = false;
  enviando = false;
  sucesso = false;
  error = '';
  tokenValido: boolean | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.token = this.route.snapshot.queryParamMap.get('token') ?? '';
    if (!this.token) {
      this.tokenValido = false;
      return;
    }
    this.http.get<{ valido: boolean }>(
      `${environment.apiUrl}/auth/validar-token-recuperacao?token=${encodeURIComponent(this.token)}`
    ).subscribe({
      next: (r) => { this.tokenValido = r.valido; this.cdr.detectChanges(); },
      error: () => { this.tokenValido = false; this.cdr.detectChanges(); }
    });
  }

  redefinir(): void {
    this.error = '';
    if (!this.novaSenha || this.novaSenha.length < 6) {
      this.error = 'A senha deve ter pelo menos 6 caracteres.';
      return;
    }
    if (this.novaSenha !== this.confirmarSenha) {
      this.error = 'As senhas não coincidem.';
      return;
    }

    this.enviando = true;
    this.http.post<{ message: string }>(
      `${environment.apiUrl}/auth/redefinir-senha`,
      { token: this.token, novaSenha: this.novaSenha }
    ).subscribe({
      next: () => {
        this.sucesso = true;
        this.enviando = false;
        this.cdr.detectChanges();
        setTimeout(() => this.router.navigate(['/login']), 3000);
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Erro ao redefinir senha. Tente novamente.';
        this.enviando = false;
        this.cdr.detectChanges();
      }
    });
  }
}
