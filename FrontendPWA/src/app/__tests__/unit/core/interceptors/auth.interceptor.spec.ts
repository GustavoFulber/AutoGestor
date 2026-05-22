import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors, HttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { PLATFORM_ID, Component } from '@angular/core';
import { provideRouter } from '@angular/router';
import { authInterceptor } from '../../../../core/interceptors/auth.interceptor';
import { AuthService } from '../../../../core/services/auth.service';

@Component({ template: '', standalone: true })
class DummyComponent {}

function setup(platformId = 'browser') {
  localStorage.clear();
  TestBed.resetTestingModule();
  TestBed.configureTestingModule({
    providers: [
      { provide: PLATFORM_ID, useValue: platformId },
      provideRouter([
        { path: 'login', component: DummyComponent },
        { path: 'dashboard', component: DummyComponent },
      ]),
      provideHttpClient(withInterceptors([authInterceptor])),
      provideHttpClientTesting(),
    ],
  });
}

describe('authInterceptor - browser', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let authService: AuthService;

  beforeEach(() => {
    setup('browser');
    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    authService = TestBed.inject(AuthService);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('request sem token não adiciona Authorization', () => {
    http.get('/api/dados').subscribe();
    const req = httpMock.expectOne('/api/dados');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('request com token adiciona Authorization Bearer', () => {
    localStorage.setItem('auth_token', 'meu-token');
    http.get('/api/dados').subscribe();
    const req = httpMock.expectOne('/api/dados');
    expect(req.request.headers.get('Authorization')).toBe('Bearer meu-token');
    req.flush({});
  });

  it('erro 401 com token em rota não-login chama logout', () => {
    localStorage.setItem('auth_token', 'meu-token');
    const logoutSpy = vi.spyOn(authService, 'logout');

    http.get('/api/dados').subscribe({ error: () => {} });
    const req = httpMock.expectOne('/api/dados');
    req.flush('Unauthorized', { status: 401, statusText: 'Unauthorized' });

    expect(logoutSpy).toHaveBeenCalled();
  });

  it('erro 401 na rota /auth/login NÃO chama logout', () => {
    localStorage.setItem('auth_token', 'meu-token');
    const logoutSpy = vi.spyOn(authService, 'logout');

    http.post('/api/auth/login', {}).subscribe({ error: () => {} });
    const req = httpMock.expectOne('/api/auth/login');
    req.flush('Unauthorized', { status: 401, statusText: 'Unauthorized' });

    expect(logoutSpy).not.toHaveBeenCalled();
  });

  it('erro 401 sem token não chama logout', () => {
    const logoutSpy = vi.spyOn(authService, 'logout');

    http.get('/api/dados').subscribe({ error: () => {} });
    const req = httpMock.expectOne('/api/dados');
    req.flush('Unauthorized', { status: 401, statusText: 'Unauthorized' });

    expect(logoutSpy).not.toHaveBeenCalled();
  });

  it('erro 500 com token não chama logout', () => {
    localStorage.setItem('auth_token', 'meu-token');
    const logoutSpy = vi.spyOn(authService, 'logout');

    http.get('/api/dados').subscribe({ error: () => {} });
    const req = httpMock.expectOne('/api/dados');
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });

    expect(logoutSpy).not.toHaveBeenCalled();
  });
});

describe('authInterceptor - server (SSR)', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    setup('server');
    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('no servidor passa o request sem modificação', () => {
    http.get('/api/dados').subscribe();
    const req = httpMock.expectOne('/api/dados');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });
});
