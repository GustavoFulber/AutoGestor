import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { PublicHeaderComponent } from '../../shared/public-header/public-header.component';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-recuperar-senha',
  templateUrl: './recuperar-senha.component.html',
  styleUrls: ['./recuperar-senha.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, PublicHeaderComponent]
})
export class RecuperarSenhaComponent {
  email = '';
  enviando = false;
  sucesso = false;
  error = '';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  enviar(): void {
    if (!this.email.trim()) {
      this.error = 'Informe seu e-mail.';
      return;
    }
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.email)) {
      this.error = 'Informe um e-mail válido.';
      return;
    }

    this.enviando = true;
    this.error = '';

    this.http.post<{ message: string }>(`${environment.apiUrl}/auth/recuperar-senha`, { email: this.email }).subscribe({
      next: () => {
        this.sucesso = true;
        this.enviando = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.sucesso = true;
        this.enviando = false;
        this.cdr.detectChanges();
      }
    });
  }
}
