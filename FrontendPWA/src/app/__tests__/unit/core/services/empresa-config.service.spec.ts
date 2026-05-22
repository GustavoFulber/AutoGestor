import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { PLATFORM_ID } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { EmpresaConfigService } from '../../../../core/services/empresa-config.service';

const URL = 'http://localhost:5019/api/empresa/configuracao';

const configMock = {
  nomeEmpresa: 'AutoGestor',
  nomeCurto: 'AG',
  slogan: 'Qualidade garantida',
  corPrimaria: '#0f766e',
  corSecundaria: '#000000',
  corTexto: '#ffffff',
  logoUrl: '',
  telefone: '11999999999',
  whatsApp: '11999999999',
  email: 'contato@autogestor.local',
  endereco: 'Rua Teste, 1',
  horarioFuncionamento: '08-18',
};

describe('EmpresaConfigService - browser', () => {
  let service: EmpresaConfigService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        { provide: PLATFORM_ID, useValue: 'browser' },
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(EmpresaConfigService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('deve ser criado', () => expect(service).toBeTruthy());

  it('config getter retorna os defaults iniciais', () => {
    const c = service.config;
    expect(c.nomeEmpresa).toBe('AutoGestor Oficinas');
    expect(c.corPrimaria).toBe('#0f766e');
  });

  it('config$ emite o valor inicial dos defaults', async () => {
    const c = await firstValueFrom(service.config$);
    expect(c.nomeEmpresa).toBe('AutoGestor Oficinas');
  });

  describe('carregar', () => {
    it('sucesso: atualiza subject e aplica CSS vars', async () => {
      const promise = firstValueFrom(service.carregar());
      http.expectOne(URL).flush(configMock);
      const c = await promise;
      expect(c.nomeEmpresa).toBe('AutoGestor');
      expect(service.config.nomeEmpresa).toBe('AutoGestor');
      const root = document.documentElement;
      expect(root.style.getPropertyValue('--cor-primaria')).toBe('#0f766e');
    });

    it('erro: retorna defaults sem lançar exceção', async () => {
      const promise = firstValueFrom(service.carregar());
      http.expectOne(URL).error(new ProgressEvent('error'));
      const c = await promise;
      expect(c.nomeEmpresa).toBe('AutoGestor Oficinas');
    });

    it('aplica CSS vars com valores padrão quando propriedades ausentes', async () => {
      const semCores = { ...configMock, corPrimaria: '', corSecundaria: '', corTexto: '' };
      const promise = firstValueFrom(service.carregar());
      http.expectOne(URL).flush(semCores);
      await promise;
      const root = document.documentElement;
      expect(root.style.getPropertyValue('--cor-primaria')).toBe('#0f766e');
      expect(root.style.getPropertyValue('--cor-secundaria')).toBe('#000000');
      expect(root.style.getPropertyValue('--cor-texto')).toBe('#ffffff');
    });
  });

  describe('salvar', () => {
    it('atualiza subject e aplica CSS vars após salvar', async () => {
      const promise = firstValueFrom(service.salvar(configMock));
      const req = http.expectOne(URL);
      expect(req.request.method).toBe('PUT');
      req.flush(configMock);
      const c = await promise;
      expect(c.nomeEmpresa).toBe('AutoGestor');
      expect(service.config.nomeEmpresa).toBe('AutoGestor');
    });
  });
});

describe('EmpresaConfigService - server (SSR)', () => {
  let service: EmpresaConfigService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        { provide: PLATFORM_ID, useValue: 'server' },
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    service = TestBed.inject(EmpresaConfigService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('carregar retorna defaults sem chamar API no servidor', async () => {
    const c = await firstValueFrom(service.carregar());
    http.expectNone(URL);
    expect(c.nomeEmpresa).toBe('AutoGestor Oficinas');
  });
});
