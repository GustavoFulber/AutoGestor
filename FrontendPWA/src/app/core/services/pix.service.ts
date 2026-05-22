import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PixRequest {
  origem: string;
  origemId: number;
  valor: number;
  descricao: string;
}

export interface PixResponse {
  pixCopiaECola: string;
  txid: string;
  valor: number;
  descricao: string;
  whatsAppCliente?: string;
}

@Injectable({ providedIn: 'root' })
export class PixService {
  private readonly API = environment.apiUrl;

  constructor(private http: HttpClient) {}

  gerar(request: PixRequest): Observable<PixResponse> {
    return this.http.post<PixResponse>(`${this.API}/pix/gerar`, request);
  }
}
