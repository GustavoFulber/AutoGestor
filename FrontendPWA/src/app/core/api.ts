import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Cliente } from '../core/models/cliente';
import { Veiculo } from '../core/models/veiculo';
import { Servico, StatusServico, ItemServico, ItemPeca } from '../core/models/servico';
import { Agendamento, StatusAgendamento, CreateAgendamentoPayload, EditarAgendamentoPayload, FiltrosAgendamento } from '../core/models/agendamento';
import { EmpresaConfiguracao } from '../core/models/empresa-configuracao';
import { Usuario } from '../core/models/usuario';
import { Orcamento, ItemServicoOrcamento, ItemPecaOrcamento, StatusOrcamento } from '../core/models/orcamento';
import { PecaBase, TipoServico } from '../core/models/catalogo';
import { ManutencaoPeriodica } from '../core/models/manutencao-periodica';
import { environment } from '../../environments/environment';

export interface ClientePublico {
  encontrado: boolean;
  clienteId?: number;
  nome: string;
  telefone: string;
  whatsApp: string;
}

export interface VeiculoPublico {
  encontrado: boolean;
  veiculoId?: number;
  clienteId?: number;
  placa: string;
  marca: string;
  modelo: string;
  ano?: number;
}

export interface SolicitacaoAgendamento {
  nome: string;
  cpf: string;
  telefone: string;
  whatsApp: string;
  placa: string;
  marca: string;
  modelo: string;
  tipoServico: string;
  descricaoProblema: string;
  dataDesejada: string;
  horarioDesejado: string;
  observacoes: string;
}

export interface ServicoPublico {
  id: number;
  dataEntrada: string;
  dataConclusao?: string;
  descricaoProblema: string;
  servicosRealizados: string;
  pecasUtilizadas: string;
  valorTotal: number;
  status: string;
  statusId: number;
  observacoes: string;
  placa: string;
  veiculo: string;
}

export interface ManutencaoPublica {
  id: number;
  tipoManutencao: string;
  dataUltimaManutencao: string;
  dataPrevistaProximaManutencao: string;
  quilometragemProximaManutencao?: number;
  status: string;
  statusId: number;
  observacoes: string;
  placa: string;
  veiculo: string;
}

export interface PixPublicoResponse {
  pixCopiaECola: string;
  txid: string;
  valor: number;
  descricao: string;
  whatsAppCliente?: string;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {
  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // ─── Clientes ───────────────────────────────────────────────────────────────

  getClientes(apenasAtivos = false): Observable<Cliente[]> {
    const params = new HttpParams().set('apenasAtivos', apenasAtivos);
    return this.http.get<Cliente[]>(`${this.baseUrl}/clientes`, { params });
  }

  getCliente(id: number): Observable<Cliente> {
    return this.http.get<Cliente>(`${this.baseUrl}/clientes/${id}`);
  }

  createCliente(cliente: Partial<Cliente>): Observable<Cliente> {
    return this.http.post<Cliente>(`${this.baseUrl}/clientes`, cliente);
  }

  updateCliente(id: number, cliente: Partial<Cliente>): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/clientes/${id}`, cliente);
  }

  deleteCliente(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/clientes/${id}`);
  }

  // ─── Veículos ───────────────────────────────────────────────────────────────

  getVeiculos(apenasAtivos = false): Observable<Veiculo[]> {
    const params = new HttpParams().set('apenasAtivos', apenasAtivos);
    return this.http.get<Veiculo[]>(`${this.baseUrl}/veiculos`, { params });
  }

  getVeiculo(id: number): Observable<Veiculo> {
    return this.http.get<Veiculo>(`${this.baseUrl}/veiculos/${id}`);
  }

  getVeiculoByPlaca(placa: string): Observable<Veiculo> {
    return this.http.get<Veiculo>(`${this.baseUrl}/veiculos/placa/${placa}`);
  }

  getVeiculosByCliente(clienteId: number): Observable<Veiculo[]> {
    return this.http.get<Veiculo[]>(`${this.baseUrl}/veiculos/cliente/${clienteId}`);
  }

  createVeiculo(veiculo: Partial<Veiculo>): Observable<Veiculo> {
    return this.http.post<Veiculo>(`${this.baseUrl}/veiculos`, veiculo);
  }

  updateVeiculo(id: number, veiculo: Partial<Veiculo>): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/veiculos/${id}`, veiculo);
  }

  deleteVeiculo(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/veiculos/${id}`);
  }

  atualizarKmVeiculo(id: number, quilometragem: number, forcarAtualizacao = false): Observable<Veiculo> {
    return this.http.patch<Veiculo>(`${this.baseUrl}/veiculos/${id}/quilometragem`, { quilometragem, forcarAtualizacao });
  }

  // ─── Serviços ───────────────────────────────────────────────────────────────

  getServicos(): Observable<Servico[]> {
    return this.http.get<Servico[]>(`${this.baseUrl}/servicos`);
  }

  getServico(id: number): Observable<Servico> {
    return this.http.get<Servico>(`${this.baseUrl}/servicos/${id}`);
  }

  getServicosByCliente(clienteId: number): Observable<Servico[]> {
    return this.http.get<Servico[]>(`${this.baseUrl}/servicos/cliente/${clienteId}`);
  }

  getServicosByVeiculo(veiculoId: number): Observable<Servico[]> {
    return this.http.get<Servico[]>(`${this.baseUrl}/servicos/veiculo/${veiculoId}`);
  }

  getServicosByStatus(status: StatusServico): Observable<Servico[]> {
    return this.http.get<Servico[]>(`${this.baseUrl}/servicos/status/${status}`);
  }

  createServico(servico: Partial<Servico>): Observable<Servico> {
    return this.http.post<Servico>(`${this.baseUrl}/servicos`, servico);
  }

  updateServico(id: number, servico: Partial<Servico>): Observable<Servico> {
    return this.http.put<Servico>(`${this.baseUrl}/servicos/${id}`, servico);
  }

  updateServicoStatus(id: number, status: StatusServico): Observable<Servico> {
    return this.http.put<Servico>(`${this.baseUrl}/servicos/${id}/status`, { status });
  }

  finalizarServico(id: number, gerarMovimentacao = true): Observable<Servico> {
    return this.http.post<Servico>(`${this.baseUrl}/servicos/${id}/finalizar`, { gerarMovimentacaoFinanceira: gerarMovimentacao });
  }

  registrarPagamentoServico(id: number, valor?: number, observacoes?: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/servicos/${id}/registrar-pagamento`, { valor, observacoes });
  }

  deleteServico(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/servicos/${id}`);
  }

  // ─── Itens de Serviço ───────────────────────────────────────────────────────

  addItemServico(servicoId: number, item: Partial<ItemServico>): Observable<ItemServico> {
    return this.http.post<ItemServico>(`${this.baseUrl}/servicos/${servicoId}/itens-servico`, item);
  }

  updateItemServico(servicoId: number, itemId: number, item: Partial<ItemServico>): Observable<ItemServico> {
    return this.http.put<ItemServico>(`${this.baseUrl}/servicos/${servicoId}/itens-servico/${itemId}`, item);
  }

  deleteItemServico(servicoId: number, itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/servicos/${servicoId}/itens-servico/${itemId}`);
  }

  // ─── Itens de Peça ──────────────────────────────────────────────────────────

  addItemPeca(servicoId: number, item: Partial<ItemPeca>): Observable<ItemPeca> {
    return this.http.post<ItemPeca>(`${this.baseUrl}/servicos/${servicoId}/itens-peca`, item);
  }

  updateItemPeca(servicoId: number, itemId: number, item: Partial<ItemPeca>): Observable<ItemPeca> {
    return this.http.put<ItemPeca>(`${this.baseUrl}/servicos/${servicoId}/itens-peca/${itemId}`, item);
  }

  deleteItemPeca(servicoId: number, itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/servicos/${servicoId}/itens-peca/${itemId}`);
  }

  // ─── Agendamentos ───────────────────────────────────────────────────────────

  getAgendamentos(filtros?: FiltrosAgendamento): Observable<Agendamento[]> {
    let params = new HttpParams();
    if (filtros?.status !== undefined) params = params.set('status', filtros.status);
    if (filtros?.data) params = params.set('data', filtros.data);
    if (filtros?.dataInicio) params = params.set('dataInicio', filtros.dataInicio);
    if (filtros?.dataFim) params = params.set('dataFim', filtros.dataFim);
    if (filtros?.clienteNome) params = params.set('clienteNome', filtros.clienteNome);
    if (filtros?.placa) params = params.set('placa', filtros.placa);
    if (filtros?.tipoServico) params = params.set('tipoServico', filtros.tipoServico);
    return this.http.get<Agendamento[]>(`${this.baseUrl}/agendamentos`, { params });
  }

  getAgendamento(id: number): Observable<Agendamento> {
    return this.http.get<Agendamento>(`${this.baseUrl}/agendamentos/${id}`);
  }

  criarAgendamento(payload: CreateAgendamentoPayload): Observable<Agendamento> {
    return this.http.post<Agendamento>(`${this.baseUrl}/agendamentos`, payload);
  }

  editarAgendamento(id: number, payload: EditarAgendamentoPayload): Observable<Agendamento> {
    return this.http.put<Agendamento>(`${this.baseUrl}/agendamentos/${id}`, payload);
  }

  aprovarAgendamento(id: number): Observable<Agendamento> {
    return this.http.post<Agendamento>(`${this.baseUrl}/agendamentos/${id}/aprovar`, {});
  }

  cancelarAgendamento(id: number, motivo: string): Observable<Agendamento> {
    return this.http.post<Agendamento>(`${this.baseUrl}/agendamentos/${id}/cancelar`, { motivo });
  }

  reagendarAgendamento(id: number, dataDesejada: string, horarioDesejado: string): Observable<Agendamento> {
    return this.http.post<Agendamento>(`${this.baseUrl}/agendamentos/${id}/reagendar`, { novaData: dataDesejada, novoHorario: horarioDesejado });
  }

  criarOSDeAgendamento(id: number): Observable<Servico> {
    return this.http.post<Servico>(`${this.baseUrl}/agendamentos/${id}/criar-os`, {});
  }

  // ─── Usuários ───────────────────────────────────────────────────────────────

  getUsuarios(): Observable<Usuario[]> {
    return this.http.get<Usuario[]>(`${this.baseUrl}/usuarios`);
  }

  getUsuario(id: number): Observable<Usuario> {
    return this.http.get<Usuario>(`${this.baseUrl}/usuarios/${id}`);
  }

  createUsuario(usuario: Partial<Usuario>): Observable<Usuario> {
    return this.http.post<Usuario>(`${this.baseUrl}/usuarios`, usuario);
  }

  updateUsuario(id: number, usuario: Partial<Usuario>): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/usuarios/${id}`, usuario);
  }

  deleteUsuario(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/usuarios/${id}`);
  }

  // ─── Consulta Pública (sem autenticação) ────────────────────────────────────

  consultarServicosPorCpf(cpf: string): Observable<ServicoPublico[]> {
    const params = new HttpParams().set('cpf', cpf);
    return this.http.get<ServicoPublico[]>(`${this.baseUrl}/consulta/servicos`, { params });
  }

  consultarOrdensPorCpf(cpf: string): Observable<ServicoPublico[]> {
    const params = new HttpParams().set('cpf', cpf);
    return this.http.get<ServicoPublico[]>(`${this.baseUrl}/consulta/ordens`, { params });
  }

  consultarOrdensPorPlaca(placa: string): Observable<ServicoPublico[]> {
    const params = new HttpParams().set('placa', placa);
    return this.http.get<ServicoPublico[]>(`${this.baseUrl}/consulta/ordens`, { params });
  }

  consultarManutencoesPorCpf(cpf: string): Observable<ManutencaoPublica[]> {
    const params = new HttpParams().set('cpf', cpf);
    return this.http.get<ManutencaoPublica[]>(`${this.baseUrl}/consulta/manutencoes`, { params });
  }

  consultarManutencoesPorPlaca(placa: string): Observable<ManutencaoPublica[]> {
    const params = new HttpParams().set('placa', placa);
    return this.http.get<ManutencaoPublica[]>(`${this.baseUrl}/consulta/manutencoes`, { params });
  }

  consultarHistoricoPorPlaca(placa: string): Observable<ManutencaoPublica[]> {
    return this.http.get<ManutencaoPublica[]>(`${this.baseUrl}/consulta/historico/${encodeURIComponent(placa)}`);
  }

  verificarCpf(cpf: string): Observable<ClientePublico> {
    return this.http.get<ClientePublico>(`${this.baseUrl}/consulta/verificar-cpf/${encodeURIComponent(cpf)}`);
  }

  verificarPlaca(placa: string): Observable<VeiculoPublico> {
    return this.http.get<VeiculoPublico>(`${this.baseUrl}/consulta/verificar-placa/${encodeURIComponent(placa)}`);
  }

  solicitarAgendamento(dados: SolicitacaoAgendamento): Observable<{ id: number; message: string }> {
    return this.http.post<{ id: number; message: string }>(`${this.baseUrl}/consulta/agendamentos/solicitar`, dados);
  }

  complementarAgendamento(id: number, dados: SolicitacaoAgendamento): Observable<{ id: number; message: string }> {
    return this.http.put<{ id: number; message: string }>(`${this.baseUrl}/consulta/agendamentos/${id}/complementar`, dados);
  }

  gerarPixServico(servicoId: number): Observable<PixPublicoResponse> {
    return this.http.post<PixPublicoResponse>(`${this.baseUrl}/consulta/pix/gerar`, { servicoId });
  }

  // ─── Orçamentos ─────────────────────────────────────────────────────────────

  getOrcamentos(clienteId?: number, status?: StatusOrcamento, incluirArquivados = false): Observable<Orcamento[]> {
    let params = new HttpParams();
    if (clienteId !== undefined) params = params.set('clienteId', clienteId);
    if (status !== undefined) params = params.set('status', status);
    if (incluirArquivados) params = params.set('incluirArquivados', true);
    return this.http.get<Orcamento[]>(`${this.baseUrl}/orcamentos`, { params });
  }

  getOrcamento(id: number): Observable<Orcamento> {
    return this.http.get<Orcamento>(`${this.baseUrl}/orcamentos/${id}`);
  }

  createOrcamento(orcamento: Partial<Orcamento>): Observable<Orcamento> {
    return this.http.post<Orcamento>(`${this.baseUrl}/orcamentos`, orcamento);
  }

  updateOrcamento(id: number, orcamento: Partial<Orcamento>): Observable<Orcamento> {
    return this.http.put<Orcamento>(`${this.baseUrl}/orcamentos/${id}`, orcamento);
  }

  addItemServicoOrcamento(orcamentoId: number, item: Partial<ItemServicoOrcamento>): Observable<ItemServicoOrcamento> {
    return this.http.post<ItemServicoOrcamento>(`${this.baseUrl}/orcamentos/${orcamentoId}/itens-servico`, item);
  }

  updateItemServicoOrcamento(orcamentoId: number, itemId: number, item: Partial<ItemServicoOrcamento>): Observable<ItemServicoOrcamento> {
    return this.http.put<ItemServicoOrcamento>(`${this.baseUrl}/orcamentos/${orcamentoId}/itens-servico/${itemId}`, item);
  }

  deleteItemServicoOrcamento(orcamentoId: number, itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/orcamentos/${orcamentoId}/itens-servico/${itemId}`);
  }

  addItemPecaOrcamento(orcamentoId: number, item: Partial<ItemPecaOrcamento>): Observable<ItemPecaOrcamento> {
    return this.http.post<ItemPecaOrcamento>(`${this.baseUrl}/orcamentos/${orcamentoId}/itens-peca`, item);
  }

  updateItemPecaOrcamento(orcamentoId: number, itemId: number, item: Partial<ItemPecaOrcamento>): Observable<ItemPecaOrcamento> {
    return this.http.put<ItemPecaOrcamento>(`${this.baseUrl}/orcamentos/${orcamentoId}/itens-peca/${itemId}`, item);
  }

  deleteItemPecaOrcamento(orcamentoId: number, itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/orcamentos/${orcamentoId}/itens-peca/${itemId}`);
  }

  aprovarOrcamento(id: number): Observable<Orcamento> {
    return this.http.post<Orcamento>(`${this.baseUrl}/orcamentos/${id}/aprovar`, {});
  }

  cancelarOrcamento(id: number): Observable<Orcamento> {
    return this.http.post<Orcamento>(`${this.baseUrl}/orcamentos/${id}/cancelar`, {});
  }

  arquivarOrcamento(id: number): Observable<Orcamento> {
    return this.http.post<Orcamento>(`${this.baseUrl}/orcamentos/${id}/arquivar`, {});
  }

  desarquivarOrcamento(id: number): Observable<Orcamento> {
    return this.http.post<Orcamento>(`${this.baseUrl}/orcamentos/${id}/desarquivar`, {});
  }

  converterOrcamentoEmOS(id: number, dados?: any): Observable<Servico> {
    return this.http.post<Servico>(`${this.baseUrl}/orcamentos/${id}/converter-ordem-servico`, dados ?? {});
  }

  // ─── Catálogo de Peças e Serviços ───────────────────────────────────────────

  getPecasBase(busca = ''): Observable<PecaBase[]> {
    const params = new HttpParams().set('busca', busca);
    return this.http.get<PecaBase[]>(`${this.baseUrl}/pecas-base`, { params });
  }

  searchPecasBase(busca: string, limite = 10): Observable<PecaBase[]> {
    const params = new HttpParams().set('busca', busca).set('limite', limite);
    return this.http.get<PecaBase[]>(`${this.baseUrl}/pecas-base/search`, { params });
  }

  getPecaBase(id: number): Observable<PecaBase> {
    return this.http.get<PecaBase>(`${this.baseUrl}/pecas-base/${id}`);
  }

  createPecaBase(peca: Partial<PecaBase>): Observable<PecaBase> {
    return this.http.post<PecaBase>(`${this.baseUrl}/pecas-base`, peca);
  }

  updatePecaBase(id: number, peca: Partial<PecaBase>): Observable<PecaBase> {
    return this.http.put<PecaBase>(`${this.baseUrl}/pecas-base/${id}`, peca);
  }

  deletePecaBase(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/pecas-base/${id}`);
  }

  getTiposServico(busca = ''): Observable<TipoServico[]> {
    const params = new HttpParams().set('busca', busca);
    return this.http.get<TipoServico[]>(`${this.baseUrl}/tipos-servico`, { params });
  }

  searchTiposServico(busca: string, limite = 10): Observable<TipoServico[]> {
    const params = new HttpParams().set('busca', busca).set('limite', limite);
    return this.http.get<TipoServico[]>(`${this.baseUrl}/tipos-servico/search`, { params });
  }

  getTipoServico(id: number): Observable<TipoServico> {
    return this.http.get<TipoServico>(`${this.baseUrl}/tipos-servico/${id}`);
  }

  createTipoServico(tipo: Partial<TipoServico>): Observable<TipoServico> {
    return this.http.post<TipoServico>(`${this.baseUrl}/tipos-servico`, tipo);
  }

  updateTipoServico(id: number, tipo: Partial<TipoServico>): Observable<TipoServico> {
    return this.http.put<TipoServico>(`${this.baseUrl}/tipos-servico/${id}`, tipo);
  }

  deleteTipoServico(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/tipos-servico/${id}`);
  }

  // ─── Auth — Recuperação de Senha ────────────────────────────────────────────

  recuperarSenha(email: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/auth/recuperar-senha`, { email });
  }

  validarTokenRecuperacao(token: string): Observable<{ valido: boolean }> {
    const params = new HttpParams().set('token', token);
    return this.http.get<{ valido: boolean }>(`${this.baseUrl}/auth/validar-token-recuperacao`, { params });
  }

  redefinirSenha(token: string, novaSenha: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/auth/redefinir-senha`, { token, novaSenha });
  }

  // ─── Usuários (gestão) ──────────────────────────────────────────────────────

  toggleAtivoUsuario(id: number, ativo: boolean): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/usuarios/${id}/ativo`, { ativo });
  }

  // ─── Manutenções Periódicas ─────────────────────────────────────────────────

  getManutencoesPeriodicas(): Observable<ManutencaoPeriodica[]> {
    return this.http.get<ManutencaoPeriodica[]>(`${this.baseUrl}/manutencoesperiodicas`);
  }

  getManutencaoPeriodica(id: number): Observable<ManutencaoPeriodica> {
    return this.http.get<ManutencaoPeriodica>(`${this.baseUrl}/manutencoesperiodicas/${id}`);
  }

  getManutencoesPorVeiculo(veiculoId: number): Observable<ManutencaoPeriodica[]> {
    return this.http.get<ManutencaoPeriodica[]>(`${this.baseUrl}/manutencoesperiodicas/veiculo/${veiculoId}`);
  }

  getManutencoesVencidas(): Observable<ManutencaoPeriodica[]> {
    return this.http.get<ManutencaoPeriodica[]>(`${this.baseUrl}/manutencoesperiodicas/vencidas`);
  }

  getManutencoesVencendo(dias = 30): Observable<ManutencaoPeriodica[]> {
    const params = new HttpParams().set('dias', dias);
    return this.http.get<ManutencaoPeriodica[]>(`${this.baseUrl}/manutencoesperiodicas/vencendo`, { params });
  }

  getAlertasManutencao(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/manutencoesperiodicas/alertas`);
  }

  createManutencaoPeriodica(m: Partial<ManutencaoPeriodica>): Observable<ManutencaoPeriodica> {
    return this.http.post<ManutencaoPeriodica>(`${this.baseUrl}/manutencoesperiodicas`, m);
  }

  updateManutencaoPeriodica(id: number, m: Partial<ManutencaoPeriodica>): Observable<ManutencaoPeriodica> {
    return this.http.put<ManutencaoPeriodica>(`${this.baseUrl}/manutencoesperiodicas/${id}`, { ...m, id });
  }

  realizarManutencao(id: number, dados: { dataRealizacao: string; quilometragemAtual?: number; servicoId?: number }): Observable<ManutencaoPeriodica> {
    return this.http.put<ManutencaoPeriodica>(`${this.baseUrl}/manutencoesperiodicas/${id}/realizar`, dados);
  }

  recalcularManutencoesPorVeiculo(veiculoId: number): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/manutencoesperiodicas/recalcular-por-veiculo/${veiculoId}`, {});
  }

  deleteManutencaoPeriodica(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/manutencoesperiodicas/${id}`);
  }

  // ─── Empresa ────────────────────────────────────────────────────────────────

  getEmpresaConfiguracao(): Observable<EmpresaConfiguracao> {
    return this.http.get<EmpresaConfiguracao>(`${this.baseUrl}/empresa/configuracao`);
  }

  salvarEmpresaConfiguracao(config: EmpresaConfiguracao): Observable<EmpresaConfiguracao> {
    return this.http.put<EmpresaConfiguracao>(`${this.baseUrl}/empresa/configuracao`, config);
  }
}
