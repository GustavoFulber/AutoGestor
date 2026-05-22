import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Usuario, PerfilUsuario } from '../../core/models/usuario';
import { AuthService } from '../../core/services/auth.service';

interface UsuarioListItem {
  id: number;
  nome: string;
  email: string;
  perfil: PerfilUsuario;
  ativo: boolean;
  ultimoLogin?: string;
}

@Component({
  selector: 'app-usuarios',
  templateUrl: './usuarios.component.html',
  styleUrls: ['./usuarios.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule]
})
export class UsuariosComponent implements OnInit {
  private readonly API = `${environment.apiUrl}/usuarios`;

  usuarios: UsuarioListItem[] = [];
  usuariosFiltrados: UsuarioListItem[] = [];
  busca = '';
  loading = false;
  error = '';
  success = '';

  modalAberto = false;
  usuarioEditando: Partial<UsuarioListItem & { novaSenha?: string }> = {};
  isEditing = false;
  salvando = false;
  modalError = '';

  usuarioAtual: Usuario | null = null;

  readonly perfis = [
    { valor: PerfilUsuario.Atendente, label: 'Atendente' },
    { valor: PerfilUsuario.Mecanico, label: 'Mecânico' },
    { valor: PerfilUsuario.Financeiro, label: 'Financeiro' },
    { valor: PerfilUsuario.Administrador, label: 'Administrador' }
  ];

  readonly perfilLabels: Record<number, string> = {
    1: 'Administrador',
    2: 'Atendente',
    3: 'Mecânico',
    4: 'Financeiro'
  };

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.usuarioAtual = this.authService.getCurrentUser();
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.http.get<UsuarioListItem[]>(this.API).subscribe({
      next: (data) => {
        this.usuarios = data;
        this.aplicarFiltro();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.error = 'Não foi possível carregar os usuários.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onSearch(): void {
    this.aplicarFiltro();
  }

  private aplicarFiltro(): void {
    const t = this.busca.toLowerCase();
    this.usuariosFiltrados = t
      ? this.usuarios.filter(u =>
          u.nome.toLowerCase().includes(t) ||
          u.email.toLowerCase().includes(t))
      : [...this.usuarios];
  }

  abrirEditar(usuario: UsuarioListItem): void {
    this.usuarioEditando = { ...usuario, novaSenha: '' };
    this.isEditing = true;
    this.modalError = '';
    this.modalAberto = true;
  }

  fecharModal(): void {
    this.modalAberto = false;
  }

  salvar(): void {
    if (!this.usuarioEditando.nome?.trim()) {
      this.modalError = 'Nome é obrigatório.';
      return;
    }
    this.salvando = true;
    this.modalError = '';

    const payload: any = {
      nome: this.usuarioEditando.nome,
      perfil: this.usuarioEditando.perfil,
      ativo: this.usuarioEditando.ativo
    };
    if (this.usuarioEditando.novaSenha?.trim()) {
      payload.novaSenha = this.usuarioEditando.novaSenha;
    }

    this.http.put<UsuarioListItem>(`${this.API}/${this.usuarioEditando.id}`, payload).subscribe({
      next: () => {
        this.success = 'Usuário atualizado com sucesso!';
        this.salvando = false;
        this.modalAberto = false;
        this.load();
        setTimeout(() => { this.success = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: (err: any) => {
        this.modalError = err?.error?.message ?? 'Erro ao salvar. Tente novamente.';
        this.salvando = false;
        this.cdr.detectChanges();
      }
    });
  }

  toggleAtivo(usuario: UsuarioListItem): void {
    const acao = usuario.ativo ? 'desativar' : 'ativar';
    if (!confirm(`Deseja ${acao} o usuário "${usuario.nome}"?`)) return;

    const payload = { nome: usuario.nome, perfil: usuario.perfil, ativo: !usuario.ativo };
    this.http.put<UsuarioListItem>(`${this.API}/${usuario.id}`, payload).subscribe({
      next: () => {
        this.success = `Usuário ${acao}do com sucesso!`;
        this.load();
        setTimeout(() => { this.success = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? `Erro ao ${acao} usuário.`;
        this.cdr.detectChanges();
      }
    });
  }

  excluir(usuario: UsuarioListItem): void {
    if (usuario.id === this.usuarioAtual?.id) {
      this.error = 'Você não pode excluir seu próprio usuário.';
      return;
    }
    if (!confirm(`Excluir o usuário "${usuario.nome}"? Esta ação não pode ser desfeita.`)) return;
    this.http.delete(`${this.API}/${usuario.id}`).subscribe({
      next: () => {
        this.success = 'Usuário excluído com sucesso!';
        this.load();
        setTimeout(() => { this.success = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: (err: any) => {
        this.error = err?.error?.message ?? 'Erro ao excluir usuário.';
        this.cdr.detectChanges();
      }
    });
  }

  ehUsuarioAtual(id: number): boolean {
    return id === this.usuarioAtual?.id;
  }

  trackById(_i: number, u: UsuarioListItem): number { return u.id; }
}
