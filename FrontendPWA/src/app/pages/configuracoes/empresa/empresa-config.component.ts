import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmpresaConfigService } from '../../../core/services/empresa-config.service';
import { EmpresaConfiguracao } from '../../../core/models/empresa-configuracao';

const SENHA_CONFIG = '713648';
const SESSION_KEY = 'empresa_config_auth';

@Component({
  selector: 'app-empresa-config',
  templateUrl: './empresa-config.component.html',
  styleUrls: ['./empresa-config.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class EmpresaConfigComponent implements OnInit {
  autenticado = false;
  senhaDigitada = '';
  erroSenha = '';

  form: EmpresaConfiguracao = {
    nomeEmpresa: '', nomeCurto: '', slogan: '',
    corPrimaria: '#0f766e', corSecundaria: '#000000', corTexto: '#ffffff',
    logoUrl: '', telefone: '', whatsApp: '', email: '', endereco: '', horarioFuncionamento: ''
  };

  salvando = false;
  sucesso = false;
  erro = '';

  constructor(private empresaConfig: EmpresaConfigService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.autenticado = sessionStorage.getItem(SESSION_KEY) === '1';
    if (this.autenticado) this.carregarForm();
  }

  verificarSenha(): void {
    if (this.senhaDigitada === SENHA_CONFIG) {
      sessionStorage.setItem(SESSION_KEY, '1');
      this.autenticado = true;
      this.erroSenha = '';
      this.carregarForm();
    } else {
      this.erroSenha = 'Senha incorreta.';
      this.senhaDigitada = '';
    }
  }

  private carregarForm(): void {
    const atual = this.empresaConfig.config;
    this.form = { ...atual };
  }

  salvar(): void {
    if (!this.form.nomeEmpresa.trim()) { this.erro = 'Nome da empresa é obrigatório.'; return; }
    this.salvando = true;
    this.sucesso = false;
    this.erro = '';
    this.empresaConfig.salvar(this.form).subscribe({
      next: (salvo) => {
        this.form = { ...salvo };
        this.salvando = false;
        this.sucesso = true;
        setTimeout(() => { this.sucesso = false; this.cdr.detectChanges(); }, 3000);
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.erro = err?.error?.message ?? 'Erro ao salvar configurações.';
        this.salvando = false;
        this.cdr.detectChanges();
      }
    });
  }

  get previewStyle(): Record<string, string> {
    return {
      '--cor-primaria': this.form.corPrimaria,
      '--cor-secundaria': this.form.corSecundaria,
      'background': this.form.corSecundaria,
      'color': this.form.corTexto
    };
  }
}
