import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ApiService } from '../../../../core/api';

const BASE = 'http://localhost:5019/api';

describe('ApiService', () => {
  let service: ApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), ApiService],
    });
    service = TestBed.inject(ApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('deve ser criado', () => expect(service).toBeTruthy());

  // ─── Clientes ─────────────────────────────────────────────────────────────

  describe('getClientes', () => {
    it('sem filtro', () => {
      service.getClientes().subscribe();
      const req = http.expectOne(r => r.url === `${BASE}/clientes`);
      expect(req.request.method).toBe('GET');
      req.flush([]);
    });

    it('com apenasAtivos=true', () => {
      service.getClientes(true).subscribe();
      const req = http.expectOne(r => r.url === `${BASE}/clientes`);
      expect(req.request.params.get('apenasAtivos')).toBe('true');
      req.flush([]);
    });
  });

  it('getCliente', () => {
    service.getCliente(1).subscribe();
    http.expectOne(`${BASE}/clientes/1`).flush({});
  });

  it('createCliente', () => {
    service.createCliente({ nome: 'Teste' }).subscribe();
    const req = http.expectOne(`${BASE}/clientes`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateCliente', () => {
    service.updateCliente(1, { nome: 'Novo' }).subscribe();
    const req = http.expectOne(`${BASE}/clientes/1`);
    expect(req.request.method).toBe('PUT');
    req.flush(null);
  });

  it('deleteCliente', () => {
    service.deleteCliente(1).subscribe();
    const req = http.expectOne(`${BASE}/clientes/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  // ─── Veículos ─────────────────────────────────────────────────────────────

  describe('getVeiculos', () => {
    it('sem filtro', () => {
      service.getVeiculos().subscribe();
      http.expectOne(r => r.url === `${BASE}/veiculos`).flush([]);
    });

    it('com apenasAtivos=true', () => {
      service.getVeiculos(true).subscribe();
      const req = http.expectOne(r => r.url === `${BASE}/veiculos`);
      expect(req.request.params.get('apenasAtivos')).toBe('true');
      req.flush([]);
    });
  });

  it('getVeiculo', () => {
    service.getVeiculo(2).subscribe();
    http.expectOne(`${BASE}/veiculos/2`).flush({});
  });

  it('getVeiculoByPlaca', () => {
    service.getVeiculoByPlaca('ABC1234').subscribe();
    http.expectOne(`${BASE}/veiculos/placa/ABC1234`).flush({});
  });

  it('getVeiculosByCliente', () => {
    service.getVeiculosByCliente(5).subscribe();
    http.expectOne(`${BASE}/veiculos/cliente/5`).flush([]);
  });

  it('createVeiculo', () => {
    service.createVeiculo({ placa: 'XYZ9999' }).subscribe();
    const req = http.expectOne(`${BASE}/veiculos`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateVeiculo', () => {
    service.updateVeiculo(2, { placa: 'NEW0001' }).subscribe();
    const req = http.expectOne(`${BASE}/veiculos/2`);
    expect(req.request.method).toBe('PUT');
    req.flush(null);
  });

  it('deleteVeiculo', () => {
    service.deleteVeiculo(2).subscribe();
    const req = http.expectOne(`${BASE}/veiculos/2`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('atualizarKmVeiculo sem forcar', () => {
    service.atualizarKmVeiculo(2, 50000).subscribe();
    const req = http.expectOne(`${BASE}/veiculos/2/quilometragem`);
    expect(req.request.method).toBe('PATCH');
    expect(req.request.body).toEqual({ quilometragem: 50000, forcarAtualizacao: false });
    req.flush({});
  });

  it('atualizarKmVeiculo com forcar=true', () => {
    service.atualizarKmVeiculo(2, 60000, true).subscribe();
    const req = http.expectOne(`${BASE}/veiculos/2/quilometragem`);
    expect(req.request.body.forcarAtualizacao).toBe(true);
    req.flush({});
  });

  // ─── Serviços ─────────────────────────────────────────────────────────────

  it('getServicos', () => {
    service.getServicos().subscribe();
    http.expectOne(`${BASE}/servicos`).flush([]);
  });

  it('getServico', () => {
    service.getServico(10).subscribe();
    http.expectOne(`${BASE}/servicos/10`).flush({});
  });

  it('getServicosByCliente', () => {
    service.getServicosByCliente(5).subscribe();
    http.expectOne(`${BASE}/servicos/cliente/5`).flush([]);
  });

  it('getServicosByVeiculo', () => {
    service.getServicosByVeiculo(3).subscribe();
    http.expectOne(`${BASE}/servicos/veiculo/3`).flush([]);
  });

  it('getServicosByStatus', () => {
    service.getServicosByStatus(1 as any).subscribe();
    http.expectOne(`${BASE}/servicos/status/1`).flush([]);
  });

  it('createServico', () => {
    service.createServico({ descricaoProblema: 'Teste' }).subscribe();
    const req = http.expectOne(`${BASE}/servicos`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateServico', () => {
    service.updateServico(10, { descricaoProblema: 'Novo' }).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('updateServicoStatus', () => {
    service.updateServicoStatus(10, 2 as any).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/status`);
    expect(req.request.body).toEqual({ status: 2 });
    req.flush({});
  });

  it('finalizarServico com gerarMovimentacao=true', () => {
    service.finalizarServico(10).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/finalizar`);
    expect(req.request.body).toEqual({ gerarMovimentacaoFinanceira: true });
    req.flush({});
  });

  it('finalizarServico com gerarMovimentacao=false', () => {
    service.finalizarServico(10, false).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/finalizar`);
    expect(req.request.body).toEqual({ gerarMovimentacaoFinanceira: false });
    req.flush({});
  });

  it('registrarPagamentoServico', () => {
    service.registrarPagamentoServico(10, 500, 'Pago').subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/registrar-pagamento`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('deleteServico', () => {
    service.deleteServico(10).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  // ─── Itens de Serviço e Peça ─────────────────────────────────────────────

  it('addItemServico', () => {
    service.addItemServico(10, { descricao: 'Alinhamento' }).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/itens-servico`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateItemServico', () => {
    service.updateItemServico(10, 1, { descricao: 'Novo' }).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/itens-servico/1`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('deleteItemServico', () => {
    service.deleteItemServico(10, 1).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/itens-servico/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('addItemPeca', () => {
    service.addItemPeca(10, { descricao: 'Filtro' }).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/itens-peca`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateItemPeca', () => {
    service.updateItemPeca(10, 2, { descricao: 'Filtro Novo' }).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/itens-peca/2`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('deleteItemPeca', () => {
    service.deleteItemPeca(10, 2).subscribe();
    const req = http.expectOne(`${BASE}/servicos/10/itens-peca/2`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  // ─── Agendamentos ─────────────────────────────────────────────────────────

  it('getAgendamentos sem filtros', () => {
    service.getAgendamentos().subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/agendamentos`);
    expect(req.request.params.keys()).toHaveLength(0);
    req.flush([]);
  });

  it('getAgendamentos com todos os filtros', () => {
    service.getAgendamentos({
      status: 1 as any,
      data: '2026-01-01',
      dataInicio: '2026-01-01',
      dataFim: '2026-01-31',
      clienteNome: 'João',
      placa: 'ABC1234',
      tipoServico: 'Revisão',
    }).subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/agendamentos`);
    expect(req.request.params.get('status')).toBe('1');
    expect(req.request.params.get('data')).toBe('2026-01-01');
    expect(req.request.params.get('clienteNome')).toBe('João');
    req.flush([]);
  });

  it('getAgendamento por id', () => {
    service.getAgendamento(5).subscribe();
    http.expectOne(`${BASE}/agendamentos/5`).flush({});
  });

  it('criarAgendamento', () => {
    service.criarAgendamento({ nome: 'João' } as any).subscribe();
    const req = http.expectOne(`${BASE}/agendamentos`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('editarAgendamento', () => {
    service.editarAgendamento(5, { observacoes: 'Ok' } as any).subscribe();
    const req = http.expectOne(`${BASE}/agendamentos/5`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('aprovarAgendamento', () => {
    service.aprovarAgendamento(5).subscribe();
    const req = http.expectOne(`${BASE}/agendamentos/5/aprovar`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('cancelarAgendamento', () => {
    service.cancelarAgendamento(5, 'Motivo').subscribe();
    const req = http.expectOne(`${BASE}/agendamentos/5/cancelar`);
    expect(req.request.body).toEqual({ motivo: 'Motivo' });
    req.flush({});
  });

  it('reagendarAgendamento', () => {
    service.reagendarAgendamento(5, '2026-02-01', '10:00').subscribe();
    const req = http.expectOne(`${BASE}/agendamentos/5/reagendar`);
    expect(req.request.body).toEqual({ novaData: '2026-02-01', novoHorario: '10:00' });
    req.flush({});
  });

  it('criarOSDeAgendamento', () => {
    service.criarOSDeAgendamento(5).subscribe();
    const req = http.expectOne(`${BASE}/agendamentos/5/criar-os`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  // ─── Usuários ─────────────────────────────────────────────────────────────

  it('getUsuarios', () => {
    service.getUsuarios().subscribe();
    http.expectOne(`${BASE}/usuarios`).flush([]);
  });

  it('getUsuario', () => {
    service.getUsuario(1).subscribe();
    http.expectOne(`${BASE}/usuarios/1`).flush({});
  });

  it('createUsuario', () => {
    service.createUsuario({ nome: 'Admin' }).subscribe();
    const req = http.expectOne(`${BASE}/usuarios`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateUsuario', () => {
    service.updateUsuario(1, { nome: 'Admin 2' }).subscribe();
    const req = http.expectOne(`${BASE}/usuarios/1`);
    expect(req.request.method).toBe('PUT');
    req.flush(null);
  });

  it('deleteUsuario', () => {
    service.deleteUsuario(1).subscribe();
    const req = http.expectOne(`${BASE}/usuarios/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  // ─── Consulta Pública ─────────────────────────────────────────────────────

  it('consultarServicosPorCpf', () => {
    service.consultarServicosPorCpf('12345678900').subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/consulta/servicos`);
    expect(req.request.params.get('cpf')).toBe('12345678900');
    req.flush([]);
  });

  it('consultarOrdensPorCpf', () => {
    service.consultarOrdensPorCpf('12345678900').subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/consulta/ordens`);
    expect(req.request.params.get('cpf')).toBe('12345678900');
    req.flush([]);
  });

  it('consultarOrdensPorPlaca', () => {
    service.consultarOrdensPorPlaca('ABC1234').subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/consulta/ordens`);
    expect(req.request.params.get('placa')).toBe('ABC1234');
    req.flush([]);
  });

  it('consultarManutencoesPorCpf', () => {
    service.consultarManutencoesPorCpf('12345678900').subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/consulta/manutencoes`);
    expect(req.request.params.get('cpf')).toBe('12345678900');
    req.flush([]);
  });

  it('consultarManutencoesPorPlaca', () => {
    service.consultarManutencoesPorPlaca('ABC1234').subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/consulta/manutencoes`);
    expect(req.request.params.get('placa')).toBe('ABC1234');
    req.flush([]);
  });

  it('consultarHistoricoPorPlaca', () => {
    service.consultarHistoricoPorPlaca('ABC1234').subscribe();
    http.expectOne(`${BASE}/consulta/historico/ABC1234`).flush([]);
  });

  it('verificarCpf', () => {
    service.verificarCpf('12345678900').subscribe();
    http.expectOne(`${BASE}/consulta/verificar-cpf/12345678900`).flush({});
  });

  it('verificarPlaca', () => {
    service.verificarPlaca('ABC1234').subscribe();
    http.expectOne(`${BASE}/consulta/verificar-placa/ABC1234`).flush({});
  });

  it('solicitarAgendamento', () => {
    service.solicitarAgendamento({ nome: 'João' } as any).subscribe();
    const req = http.expectOne(`${BASE}/consulta/agendamentos/solicitar`);
    expect(req.request.method).toBe('POST');
    req.flush({ id: 1, message: 'ok' });
  });

  it('gerarPixServico', () => {
    service.gerarPixServico(10).subscribe();
    const req = http.expectOne(`${BASE}/consulta/pix/gerar`);
    expect(req.request.body).toEqual({ servicoId: 10 });
    req.flush({});
  });

  // ─── Orçamentos ───────────────────────────────────────────────────────────

  it('getOrcamentos sem params', () => {
    service.getOrcamentos().subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/orcamentos`);
    expect(req.request.params.keys()).toHaveLength(0);
    req.flush([]);
  });

  it('getOrcamentos com clienteId', () => {
    service.getOrcamentos(5).subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/orcamentos`);
    expect(req.request.params.get('clienteId')).toBe('5');
    req.flush([]);
  });

  it('getOrcamentos com status', () => {
    service.getOrcamentos(undefined, 2 as any).subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/orcamentos`);
    expect(req.request.params.get('status')).toBe('2');
    req.flush([]);
  });

  it('getOrcamentos com clienteId e status', () => {
    service.getOrcamentos(5, 2 as any).subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/orcamentos`);
    expect(req.request.params.get('clienteId')).toBe('5');
    expect(req.request.params.get('status')).toBe('2');
    req.flush([]);
  });

  it('getOrcamento', () => {
    service.getOrcamento(7).subscribe();
    http.expectOne(`${BASE}/orcamentos/7`).flush({});
  });

  it('createOrcamento', () => {
    service.createOrcamento({ nomeCliente: 'Maria' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateOrcamento', () => {
    service.updateOrcamento(7, { nomeCliente: 'Maria 2' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('addItemServicoOrcamento', () => {
    service.addItemServicoOrcamento(7, { descricao: 'Alinhamento' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/itens-servico`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateItemServicoOrcamento', () => {
    service.updateItemServicoOrcamento(7, 1, { descricao: 'Novo' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/itens-servico/1`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('deleteItemServicoOrcamento', () => {
    service.deleteItemServicoOrcamento(7, 1).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/itens-servico/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('addItemPecaOrcamento', () => {
    service.addItemPecaOrcamento(7, { descricao: 'Filtro' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/itens-peca`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateItemPecaOrcamento', () => {
    service.updateItemPecaOrcamento(7, 2, { descricao: 'Filtro Novo' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/itens-peca/2`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('deleteItemPecaOrcamento', () => {
    service.deleteItemPecaOrcamento(7, 2).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/itens-peca/2`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('aprovarOrcamento', () => {
    service.aprovarOrcamento(7).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/aprovar`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('cancelarOrcamento', () => {
    service.cancelarOrcamento(7).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/cancelar`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('converterOrcamentoEmOS sem dados extras', () => {
    service.converterOrcamentoEmOS(7).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/converter-ordem-servico`);
    expect(req.request.body).toEqual({});
    req.flush({});
  });

  it('converterOrcamentoEmOS com dados extras', () => {
    service.converterOrcamentoEmOS(7, { nomeCliente: 'João' }).subscribe();
    const req = http.expectOne(`${BASE}/orcamentos/7/converter-ordem-servico`);
    expect(req.request.body).toEqual({ nomeCliente: 'João' });
    req.flush({});
  });

  // ─── Catálogo ─────────────────────────────────────────────────────────────

  it('searchPecasBase', () => {
    service.searchPecasBase('filtro').subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/pecas-base/search`);
    expect(req.request.params.get('busca')).toBe('filtro');
    expect(req.request.params.get('limite')).toBe('10');
    req.flush([]);
  });

  it('createPecaBase', () => {
    service.createPecaBase({ nome: 'Filtro' }).subscribe();
    const req = http.expectOne(`${BASE}/pecas-base`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('searchTiposServico', () => {
    service.searchTiposServico('revisao', 5).subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/tipos-servico/search`);
    expect(req.request.params.get('busca')).toBe('revisao');
    expect(req.request.params.get('limite')).toBe('5');
    req.flush([]);
  });

  it('createTipoServico', () => {
    service.createTipoServico({ nome: 'Revisão' }).subscribe();
    const req = http.expectOne(`${BASE}/tipos-servico`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  // ─── Manutenções Periódicas ───────────────────────────────────────────────

  it('getManutencoesPeriodicas', () => {
    service.getManutencoesPeriodicas().subscribe();
    http.expectOne(`${BASE}/manutencoesperiodicas`).flush([]);
  });

  it('getManutencaoPeriodica', () => {
    service.getManutencaoPeriodica(3).subscribe();
    http.expectOne(`${BASE}/manutencoesperiodicas/3`).flush({});
  });

  it('getManutencoesPorVeiculo', () => {
    service.getManutencoesPorVeiculo(2).subscribe();
    http.expectOne(`${BASE}/manutencoesperiodicas/veiculo/2`).flush([]);
  });

  it('getManutencoesVencidas', () => {
    service.getManutencoesVencidas().subscribe();
    http.expectOne(`${BASE}/manutencoesperiodicas/vencidas`).flush([]);
  });

  it('getManutencoesVencendo com dias default', () => {
    service.getManutencoesVencendo().subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/manutencoesperiodicas/vencendo`);
    expect(req.request.params.get('dias')).toBe('30');
    req.flush([]);
  });

  it('getManutencoesVencendo com dias customizado', () => {
    service.getManutencoesVencendo(15).subscribe();
    const req = http.expectOne(r => r.url === `${BASE}/manutencoesperiodicas/vencendo`);
    expect(req.request.params.get('dias')).toBe('15');
    req.flush([]);
  });

  it('getAlertasManutencao', () => {
    service.getAlertasManutencao().subscribe();
    http.expectOne(`${BASE}/manutencoesperiodicas/alertas`).flush({});
  });

  it('createManutencaoPeriodica', () => {
    service.createManutencaoPeriodica({ tipoManutencao: 'Óleo' }).subscribe();
    const req = http.expectOne(`${BASE}/manutencoesperiodicas`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('updateManutencaoPeriodica', () => {
    service.updateManutencaoPeriodica(3, { tipoManutencao: 'Óleo 2' }).subscribe();
    const req = http.expectOne(`${BASE}/manutencoesperiodicas/3`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body.id).toBe(3);
    req.flush({});
  });

  it('realizarManutencao', () => {
    service.realizarManutencao(3, { dataRealizacao: '2026-05-15', quilometragemAtual: 50000 }).subscribe();
    const req = http.expectOne(`${BASE}/manutencoesperiodicas/3/realizar`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('recalcularManutencoesPorVeiculo', () => {
    service.recalcularManutencoesPorVeiculo(2).subscribe();
    const req = http.expectOne(`${BASE}/manutencoesperiodicas/recalcular-por-veiculo/2`);
    expect(req.request.method).toBe('POST');
    req.flush({});
  });

  it('deleteManutencaoPeriodica', () => {
    service.deleteManutencaoPeriodica(3).subscribe();
    const req = http.expectOne(`${BASE}/manutencoesperiodicas/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  // ─── Empresa ──────────────────────────────────────────────────────────────

  it('getEmpresaConfiguracao', () => {
    service.getEmpresaConfiguracao().subscribe();
    http.expectOne(`${BASE}/empresa/configuracao`).flush({});
  });

  it('salvarEmpresaConfiguracao', () => {
    service.salvarEmpresaConfiguracao({ nomeEmpresa: 'AutoGestor' } as any).subscribe();
    const req = http.expectOne(`${BASE}/empresa/configuracao`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });
});
