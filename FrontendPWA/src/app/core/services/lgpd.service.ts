import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AceiteTermoStatus,
  PreferenciasCookies,
  SolicitacaoLgpd,
  StatusSolicitacaoLgpd,
  TipoSolicitacaoLgpd
} from '../models/lgpd';

const COOKIE_PREFS_KEY = 'cookie_preferences';

@Injectable({ providedIn: 'root' })
export class LgpdService {
  private readonly API = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // --- Aceite de termos ---

  registrarAceite(versaoPolitica: string, versaoTermos: string): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.API}/lgpd/aceite-termos`, {
      versaoPoliticaPrivacidade: versaoPolitica,
      versaoTermosUso: versaoTermos
    });
  }

  obterMeuAceite(): Observable<AceiteTermoStatus> {
    return this.http.get<AceiteTermoStatus>(`${this.API}/lgpd/aceite-termos/meu`);
  }

  obterVersoes(): Observable<{ versaoPoliticaPrivacidade: string; versaoTermosUso: string }> {
    return this.http.get<{ versaoPoliticaPrivacidade: string; versaoTermosUso: string }>(
      `${this.API}/lgpd/versoes`
    );
  }

  // --- Solicitações LGPD ---

  criarSolicitacao(tipo: TipoSolicitacaoLgpd, descricao: string): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.API}/lgpd/solicitacoes`, {
      tipoSolicitacao: tipo,
      descricao
    });
  }

  listarMinhasSolicitacoes(): Observable<SolicitacaoLgpd[]> {
    return this.http.get<SolicitacaoLgpd[]>(`${this.API}/lgpd/solicitacoes/minhas`);
  }

  listarTodasSolicitacoes(): Observable<SolicitacaoLgpd[]> {
    return this.http.get<SolicitacaoLgpd[]>(`${this.API}/lgpd/solicitacoes`);
  }

  responderSolicitacao(id: number, novoStatus: StatusSolicitacaoLgpd, resposta: string): Observable<void> {
    return this.http.put<void>(`${this.API}/lgpd/solicitacoes/${id}/responder`, {
      novoStatus,
      resposta
    });
  }

  // --- Exportação ---

  exportarDados(): Observable<unknown> {
    return this.http.get<unknown>(`${this.API}/lgpd/exportar-dados`);
  }

  // --- Anonimização ---

  anonimizarUsuario(id: number): Observable<{ mensagem: string }> {
    return this.http.post<{ mensagem: string }>(`${this.API}/lgpd/anonimizar-usuario/${id}`, {});
  }

  anonimizarCliente(id: number): Observable<{ mensagem: string }> {
    return this.http.post<{ mensagem: string }>(`${this.API}/lgpd/anonimizar-cliente/${id}`, {});
  }

  // --- Preferências de cookies (localStorage) ---

  obterPreferenciasCookies(): PreferenciasCookies | null {
    try {
      const raw = localStorage.getItem(COOKIE_PREFS_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }

  salvarPreferenciasCookies(prefs: Omit<PreferenciasCookies, 'dataAceite'>): void {
    const completo: PreferenciasCookies = {
      ...prefs,
      dataAceite: new Date().toISOString()
    };
    localStorage.setItem(COOKIE_PREFS_KEY, JSON.stringify(completo));
  }

  aceitouCookies(): boolean {
    return this.obterPreferenciasCookies() !== null;
  }

  aceitouAnalytics(): boolean {
    return this.obterPreferenciasCookies()?.analytics ?? false;
  }
}
