import { Injectable, PLATFORM_ID, Inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { isPlatformBrowser } from '@angular/common';
import { BehaviorSubject, Observable, tap, catchError, of } from 'rxjs';
import { EmpresaConfiguracao } from '../models/empresa-configuracao';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class EmpresaConfigService {
  private readonly url = `${environment.apiUrl}/empresa/configuracao`;

  private readonly defaults: EmpresaConfiguracao = {
    nomeEmpresa: 'AutoGestor Oficinas',
    nomeCurto: 'AutoGestor',
    slogan: '',
    corPrimaria: '#0f766e',
    corSecundaria: '#000000',
    corTexto: '#ffffff',
    logoUrl: '',
    telefone: '',
    whatsApp: '',
    email: '',
    endereco: '',
    horarioFuncionamento: ''
  };

  private configSubject = new BehaviorSubject<EmpresaConfiguracao>(this.defaults);
  config$ = this.configSubject.asObservable();

  constructor(
    private http: HttpClient,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  carregar(): Observable<EmpresaConfiguracao> {
    if (!isPlatformBrowser(this.platformId)) {
      return of(this.defaults);
    }

    return this.http.get<EmpresaConfiguracao>(this.url).pipe(
      tap(config => {
        this.configSubject.next(config);
        if (isPlatformBrowser(this.platformId)) {
          this.aplicarCssVars(config);
        }
      }),
      catchError(() => of(this.defaults))
    );
  }

  salvar(config: EmpresaConfiguracao): Observable<EmpresaConfiguracao> {
    return this.http.put<EmpresaConfiguracao>(this.url, config).pipe(
      tap(salvo => {
        this.configSubject.next(salvo);
        if (isPlatformBrowser(this.platformId)) {
          this.aplicarCssVars(salvo);
        }
      })
    );
  }

  get config(): EmpresaConfiguracao {
    return this.configSubject.value;
  }

  private aplicarCssVars(config: EmpresaConfiguracao): void {
    const root = document.documentElement;
    root.style.setProperty('--cor-primaria', config.corPrimaria || '#0f766e');
    root.style.setProperty('--cor-secundaria', config.corSecundaria || '#000000');
    root.style.setProperty('--cor-texto', config.corTexto || '#ffffff');
  }
}
