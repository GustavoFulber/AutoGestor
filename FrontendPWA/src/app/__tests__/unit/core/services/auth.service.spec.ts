import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { PLATFORM_ID } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { PerfilUsuario } from '../../../../core/models/usuario';

const BASE = 'http://localhost:5019/api';

function criarFakeToken(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  return `${header}.${body}.fakesignature`;
}

const payloadAdmin = {
  nameid: '1',
  unique_name: 'Admin',
  email: 'admin@autogestor.local',
  Perfil: 'Administrador',
  Ativo: 'True',
  exp: Math.floor(Date.now() / 1000) + 3600,
};

const payloadMecanico = {
  nameid: '2',
  unique_name: 'Mecânico',
  email: 'mecanico@autogestor.local',
  Perfil: 'Mecanico',
  Ativo: 'True',
  exp: Math.floor(Date.now() / 1000) + 3600,
};

describe('AuthService - plataforma browser', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        { provide: PLATFORM_ID, useValue: 'browser' },
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('deve ser criado', () => expect(service).toBeTruthy());

  describe('checkAuthStatus (chamado no construtor)', () => {
    it('não autenticado quando localStorage vazio', () => {
      expect(service.isLoggedIn()).toBe(false);
    });

    it('autenticado quando token existe no localStorage', () => {
      localStorage.clear();
      localStorage.setItem('auth_token', criarFakeToken(payloadAdmin));
      TestBed.resetTestingModule();
      TestBed.configureTestingModule({
        providers: [
          { provide: PLATFORM_ID, useValue: 'browser' },
          provideHttpClient(),
          provideHttpClientTesting(),
        ],
      });
      const svc2 = TestBed.inject(AuthService);
      expect(svc2.isLoggedIn()).toBe(true);
      TestBed.inject(HttpTestingController).verify();
    });

    it('remove current_user legado do localStorage', () => {
      localStorage.setItem('current_user', JSON.stringify({ id: 1 }));
      TestBed.resetTestingModule();
      TestBed.configureTestingModule({
        providers: [
          { provide: PLATFORM_ID, useValue: 'browser' },
          provideHttpClient(),
          provideHttpClientTesting(),
        ],
      });
      TestBed.inject(AuthService);
      TestBed.inject(HttpTestingController).verify();
      expect(localStorage.getItem('current_user')).toBeNull();
    });
  });

  describe('login', () => {
    it('retorna true e armazena token em caso de sucesso', async () => {
      const token = criarFakeToken(payloadAdmin);
      const promise = firstValueFrom(service.login('admin@autogestor.local', 'senha'));
      http.expectOne(`${BASE}/auth/login`).flush({ token });
      const ok = await promise;
      expect(ok).toBe(true);
      expect(localStorage.getItem('auth_token')).toBe(token);
      expect(service.isLoggedIn()).toBe(true);
    });

    it('retorna false em caso de erro HTTP', async () => {
      const promise = firstValueFrom(service.login('x@y.com', 'errada'));
      http.expectOne(`${BASE}/auth/login`).error(new ProgressEvent('error'));
      const ok = await promise;
      expect(ok).toBe(false);
    });

    it('isAuthenticated$ emite true após login com sucesso', async () => {
      const valores: boolean[] = [];
      service.isAuthenticated$.subscribe((v) => valores.push(v));
      const promise = firstValueFrom(service.login('admin@autogestor.local', 'senha'));
      http.expectOne(`${BASE}/auth/login`).flush({ token: criarFakeToken(payloadAdmin) });
      await promise;
      expect(valores).toContain(true);
    });
  });

  describe('logout', () => {
    it('remove token e emite false', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadAdmin));
      service.logout();
      expect(localStorage.getItem('auth_token')).toBeNull();
      expect(service.isLoggedIn()).toBe(false);
    });
  });

  describe('getToken', () => {
    it('retorna null quando não logado', () => {
      expect(service.getToken()).toBeNull();
    });

    it('retorna o token quando existe', () => {
      const token = criarFakeToken(payloadAdmin);
      localStorage.setItem('auth_token', token);
      expect(service.getToken()).toBe(token);
    });
  });

  describe('getCurrentUser', () => {
    it('retorna null quando não há token', () => {
      expect(service.getCurrentUser()).toBeNull();
    });

    it('retorna usuário admin quando token válido', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadAdmin));
      const user = service.getCurrentUser();
      expect(user).not.toBeNull();
      expect(user!.nome).toBe('Admin');
      expect(user!.email).toBe('admin@autogestor.local');
      expect(user!.perfil).toBe(PerfilUsuario.Administrador);
      expect(user!.ativo).toBe(true);
    });

    it('retorna usuário mecânico quando token com perfil Mecanico', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadMecanico));
      const user = service.getCurrentUser();
      expect(user!.perfil).toBe(PerfilUsuario.Mecanico);
    });

    it('retorna null para token malformado', () => {
      localStorage.setItem('auth_token', 'token.invalido.xxx');
      expect(service.getCurrentUser()).toBeNull();
    });

    it('retorna null para perfil desconhecido no JWT', () => {
      const payloadInvalido = { ...payloadAdmin, Perfil: 'PerfilInexistente' };
      localStorage.setItem('auth_token', criarFakeToken(payloadInvalido));
      expect(service.getCurrentUser()).toBeNull();
    });
  });

  describe('isAdmin', () => {
    it('retorna true para administrador', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadAdmin));
      expect(service.isAdmin()).toBe(true);
    });

    it('retorna false para mecânico', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadMecanico));
      expect(service.isAdmin()).toBe(false);
    });

    it('retorna false sem usuário logado', () => {
      expect(service.isAdmin()).toBe(false);
    });
  });

  describe('hasRole', () => {
    it('retorna true quando perfil confere', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadAdmin));
      expect(service.hasRole(PerfilUsuario.Administrador)).toBe(true);
    });

    it('retorna true quando um dos perfis confere', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadMecanico));
      expect(service.hasRole(PerfilUsuario.Administrador, PerfilUsuario.Mecanico)).toBe(true);
    });

    it('retorna false quando perfil não confere', () => {
      localStorage.setItem('auth_token', criarFakeToken(payloadMecanico));
      expect(service.hasRole(PerfilUsuario.Administrador)).toBe(false);
    });

    it('retorna false sem usuário logado', () => {
      expect(service.hasRole(PerfilUsuario.Administrador)).toBe(false);
    });
  });
});

describe('AuthService - plataforma server (SSR)', () => {
  let service: AuthService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        { provide: PLATFORM_ID, useValue: 'server' },
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(AuthService);
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('getToken retorna null no servidor', () => {
    expect(service.getToken()).toBeNull();
  });

  it('isLoggedIn retorna false no servidor', () => {
    expect(service.isLoggedIn()).toBe(false);
  });

  it('logout não lança exceção no servidor', () => {
    expect(() => service.logout()).not.toThrow();
  });
});
