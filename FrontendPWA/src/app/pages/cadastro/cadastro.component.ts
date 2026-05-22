import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { PerfilUsuario } from '../../core/models/usuario';

@Component({
  selector: 'app-cadastro',
  templateUrl: './cadastro.component.html',
  styleUrls: ['./cadastro.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule]
})
export class CadastroComponent {
  cadastroForm: FormGroup;
  isLoading = false;
  showPassword = false;
  showConfirmPassword = false;
  error = '';
  success = '';

  readonly perfis = [
    { valor: PerfilUsuario.Atendente, label: 'Atendente' },
    { valor: PerfilUsuario.Mecanico, label: 'Mecânico' },
    { valor: PerfilUsuario.Financeiro, label: 'Financeiro' },
    { valor: PerfilUsuario.Administrador, label: 'Administrador' }
  ];

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private http: HttpClient
  ) {
    this.cadastroForm = this.fb.group({
      nome: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      senha: ['', [Validators.required, Validators.minLength(6)]],
      confirmarSenha: ['', [Validators.required]],
      perfil: [PerfilUsuario.Atendente, [Validators.required]]
    }, {
      validators: this.passwordMatchValidator
    });
  }

  passwordMatchValidator(form: FormGroup) {
    const senha = form.get('senha')?.value;
    const confirmarSenha = form.get('confirmarSenha')?.value;
    return senha === confirmarSenha ? null : { passwordMismatch: true };
  }

  onSubmit(): void {
    this.error = '';
    this.success = '';
    if (this.cadastroForm.invalid) {
      this.cadastroForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    const { nome, email, senha, perfil } = this.cadastroForm.value;

    this.http.post<any>(`${environment.apiUrl}/usuarios`, { nome, email, senha, perfil }).subscribe({
      next: () => {
        this.success = 'Usuário cadastrado com sucesso!';
        this.isLoading = false;
        setTimeout(() => this.router.navigate(['/usuarios']), 1500);
      },
      error: (err: any) => {
        this.isLoading = false;
        this.error = err?.error?.message ?? 'Erro ao cadastrar usuário. Verifique os dados e tente novamente.';
      }
    });
  }

  togglePassword(field: 'senha' | 'confirmarSenha'): void {
    if (field === 'senha') {
      this.showPassword = !this.showPassword;
    } else {
      this.showConfirmPassword = !this.showConfirmPassword;
    }
  }

  get nome() { return this.cadastroForm.get('nome'); }
  get email() { return this.cadastroForm.get('email'); }
  get senha() { return this.cadastroForm.get('senha'); }
  get confirmarSenha() { return this.cadastroForm.get('confirmarSenha'); }
  get perfil() { return this.cadastroForm.get('perfil'); }
}
