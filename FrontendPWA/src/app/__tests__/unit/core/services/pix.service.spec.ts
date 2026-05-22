import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { firstValueFrom } from 'rxjs';
import { PixService, PixRequest, PixResponse } from '../../../../core/services/pix.service';

const BASE = 'http://localhost:5019/api';

describe('PixService', () => {
  let service: PixService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(PixService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('deve ser criado', () => expect(service).toBeTruthy());

  it('gerar faz POST e retorna PixResponse com whatsApp', async () => {
    const req: PixRequest = { origem: 'SERVICO', origemId: 10, valor: 500, descricao: 'OS 001' };
    const resp: PixResponse = {
      pixCopiaECola: '00020126...',
      txid: 'SERV10',
      valor: 500,
      descricao: 'OS 001',
      whatsAppCliente: '45999999999',
    };

    const promise = firstValueFrom(service.gerar(req));
    const httpReq = http.expectOne(`${BASE}/pix/gerar`);
    expect(httpReq.request.method).toBe('POST');
    expect(httpReq.request.body).toEqual(req);
    httpReq.flush(resp);

    const result = await promise;
    expect(result.pixCopiaECola).toBe('00020126...');
    expect(result.txid).toBe('SERV10');
    expect(result.whatsAppCliente).toBe('45999999999');
  });

  it('gerar sem whatsAppCliente (campo opcional)', async () => {
    const req: PixRequest = { origem: 'MOVIMENTACAO', origemId: 3, valor: 200, descricao: 'Mov 3' };
    const resp: PixResponse = { pixCopiaECola: 'pix...', txid: 'FIN3', valor: 200, descricao: 'Mov 3' };

    const promise = firstValueFrom(service.gerar(req));
    http.expectOne(`${BASE}/pix/gerar`).flush(resp);

    const result = await promise;
    expect(result.whatsAppCliente).toBeUndefined();
  });
});
