import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, map, catchError, of } from 'rxjs';
import { isPlatformBrowser } from '@angular/common';
import { Usuario, PerfilUsuario } from '../models/usuario';
import { environment } from '../../../environments/environment';

interface LoginResponse {
  token: string;
}

interface JwtPayload {
  nameid: string;
  unique_name: string;
  email: string;
  Perfil: string;
  Ativo: string;
  exp: number;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly API_URL = environment.apiUrl;
  private readonly TOKEN_KEY = 'auth_token';

  private isAuthenticatedSubject = new BehaviorSubject<boolean>(false);
  public isAuthenticated$: Observable<boolean> = this.isAuthenticatedSubject.asObservable();

  constructor(
    @Inject(PLATFORM_ID) private platformId: Object,
    private http: HttpClient
  ) {
    this.checkAuthStatus();
  }

  private checkAuthStatus(): void {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem('current_user');
      const token = localStorage.getItem(this.TOKEN_KEY);
      this.isAuthenticatedSubject.next(!!token);
    }
  }

  private decodeToken(token: string): JwtPayload | null {
    try {
      const payload = token.split('.')[1];
      const decoded = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
      return JSON.parse(decoded) as JwtPayload;
    } catch {
      return null;
    }
  }

  login(email: string, senha: string): Observable<boolean> {
    return this.http.post<LoginResponse>(`${this.API_URL}/auth/login`, { email, senha }).pipe(
      map(response => {
        if (isPlatformBrowser(this.platformId)) {
          localStorage.setItem(this.TOKEN_KEY, response.token);
        }
        this.isAuthenticatedSubject.next(true);
        return true;
      }),
      catchError(() => of(false))
    );
  }

  logout(): void {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem(this.TOKEN_KEY);
    }
    this.isAuthenticatedSubject.next(false);
  }

  getToken(): string | null {
    if (isPlatformBrowser(this.platformId)) {
      return localStorage.getItem(this.TOKEN_KEY);
    }
    return null;
  }

  getCurrentUser(): Usuario | null {
    const token = this.getToken();
    if (!token) return null;

    const payload = this.decodeToken(token);
    if (!payload) return null;

    const perfil = PerfilUsuario[payload.Perfil as keyof typeof PerfilUsuario];
    if (perfil === undefined) return null;

    return {
      id: parseInt(payload.nameid, 10),
      nome: payload.unique_name,
      email: payload.email,
      perfil,
      ativo: payload.Ativo === 'True',
      createdAt: ''
    };
  }

  isLoggedIn(): boolean {
    return this.isAuthenticatedSubject.value;
  }

  isAdmin(): boolean {
    return this.getCurrentUser()?.perfil === PerfilUsuario.Administrador;
  }

  hasRole(...perfis: PerfilUsuario[]): boolean {
    const user = this.getCurrentUser();
    return user ? perfis.includes(user.perfil) : false;
  }
}
