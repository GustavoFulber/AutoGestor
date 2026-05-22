import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { ApiService } from '../../core/api';
import { Agendamento, StatusAgendamento, STATUS_AGENDAMENTO_LABELS, STATUS_AGENDAMENTO_CLASS, FiltrosAgendamento } from '../../core/models/agendamento';
import { AgendamentoFormComponent } from './agendamento-form/agendamento-form.component';
import { AgendamentoDetalheComponent } from './agendamento-detalhe/agendamento-detalhe.component';

export interface CalendarDay {
  date: Date;
  dateStr: string;
  dayNumber: number;
  isCurrentMonth: boolean;
  isToday: boolean;
  agendamentos: Agendamento[];
}

type ViewMode = 'month' | 'week' | 'day';

@Component({
  selector: 'app-agenda',
  templateUrl: './agenda.component.html',
  styleUrls: [
    './agenda.component.scss',
    './agenda-calendario.component.scss',
    './agenda-listas.component.scss'
  ],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, AgendamentoFormComponent, AgendamentoDetalheComponent]
})
export class AgendaComponent implements OnInit {
  agendamentos: Agendamento[] = [];
  agendamentosMap = new Map<string, Agendamento[]>();
  isLoading = false;
  erroCarregamento = '';

  viewMode: ViewMode = 'month';
  currentDate = new Date();
  diaSelecionado: Date | null = null;

  filtroStatus = '';
  filtroDataInicio = '';
  filtroDataFim = '';
  filtroBusca = '';
  filtrosAbertos = false;

  modalDetalhe: Agendamento | null = null;
  modalForm: { aberto: boolean; agendamento: Agendamento | null; dataSelecionada: string | null } = {
    aberto: false, agendamento: null, dataSelecionada: null
  };

  readonly StatusAgendamento = StatusAgendamento;
  readonly statusLabels = STATUS_AGENDAMENTO_LABELS;
  readonly statusClass = STATUS_AGENDAMENTO_CLASS;
  readonly diasSemana = ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb'];
  readonly meses = ['Janeiro','Fevereiro','Março','Abril','Maio','Junho','Julho','Agosto','Setembro','Outubro','Novembro','Dezembro'];

  private todayStr = this.toDateStr(new Date());

  constructor(private api: ApiService, private cdr: ChangeDetectorRef, private router: Router) {}

  ngOnInit(): void {
    this.carregarMes();
  }

  // ─── Navegação ──────────────────────────────────────────────────────────────

  get calendarTitle(): string {
    if (this.viewMode === 'month')
      return `${this.meses[this.currentDate.getMonth()]} ${this.currentDate.getFullYear()}`;
    if (this.viewMode === 'week') {
      const days = this.weekDays;
      const start = days[0].date;
      const end = days[6].date;
      if (start.getMonth() === end.getMonth())
        return `${start.getDate()} – ${end.getDate()} de ${this.meses[start.getMonth()]} ${start.getFullYear()}`;
      return `${start.getDate()}/${start.getMonth()+1} – ${end.getDate()}/${end.getMonth()+1}/${end.getFullYear()}`;
    }
    if (this.viewMode === 'day' && this.diaSelecionado) {
      const d = this.diaSelecionado;
      return `${this.diasSemana[d.getDay()]}, ${d.getDate()} de ${this.meses[d.getMonth()]} de ${d.getFullYear()}`;
    }
    return '';
  }

  prevPeriod(): void {
    if (this.viewMode === 'month') {
      this.currentDate = new Date(this.currentDate.getFullYear(), this.currentDate.getMonth() - 1, 1);
    } else if (this.viewMode === 'week') {
      this.currentDate = new Date(this.currentDate.getTime() - 7 * 86400000);
    } else {
      this.diaSelecionado = new Date((this.diaSelecionado ?? this.currentDate).getTime() - 86400000);
    }
    this.carregarPeriodo();
  }

  nextPeriod(): void {
    if (this.viewMode === 'month') {
      this.currentDate = new Date(this.currentDate.getFullYear(), this.currentDate.getMonth() + 1, 1);
    } else if (this.viewMode === 'week') {
      this.currentDate = new Date(this.currentDate.getTime() + 7 * 86400000);
    } else {
      this.diaSelecionado = new Date((this.diaSelecionado ?? this.currentDate).getTime() + 86400000);
    }
    this.carregarPeriodo();
  }

  goToToday(): void {
    this.currentDate = new Date();
    this.diaSelecionado = new Date();
    this.carregarPeriodo();
  }

  setViewMode(mode: ViewMode): void {
    this.viewMode = mode;
    if (mode === 'day' && !this.diaSelecionado) this.diaSelecionado = new Date();
    this.carregarPeriodo();
  }

  // ─── Carregamento ────────────────────────────────────────────────────────────

  carregarMes(): void {
    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth();
    const dataInicio = `${year}-${String(month + 1).padStart(2, '0')}-01`;
    const lastDay = new Date(year, month + 1, 0).getDate();
    const dataFim = `${year}-${String(month + 1).padStart(2, '0')}-${lastDay}`;
    this.carregar({ dataInicio, dataFim });
  }

  carregarPeriodo(): void {
    if (this.viewMode === 'month') {
      this.carregarMes();
    } else if (this.viewMode === 'week') {
      const days = this.weekDays;
      this.carregar({ dataInicio: days[0].dateStr, dataFim: days[6].dateStr });
    } else {
      const d = this.diaSelecionado ?? this.currentDate;
      const ds = this.toDateStr(d);
      this.carregar({ dataInicio: ds, dataFim: ds });
    }
  }

  carregar(filtrosExtras?: Partial<FiltrosAgendamento>): void {
    this.isLoading = true;
    this.erroCarregamento = '';

    const filtros: FiltrosAgendamento = {
      ...filtrosExtras,
      status: this.filtroStatus ? Number(this.filtroStatus) as StatusAgendamento : undefined,
      clienteNome: this.filtroBusca || undefined,
      placa: this.filtroBusca || undefined
    };

    if (this.filtroDataInicio) filtros.dataInicio = this.filtroDataInicio;
    if (this.filtroDataFim) filtros.dataFim = this.filtroDataFim;

    this.api.getAgendamentos(filtros).subscribe({
      next: (lista) => {
        this.agendamentos = lista;
        this.buildMap(lista);
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.erroCarregamento = 'Não foi possível carregar a agenda.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  aplicarFiltros(): void {
    this.carregarPeriodo();
    this.filtrosAbertos = false;
  }

  limparFiltros(): void {
    this.filtroStatus = '';
    this.filtroDataInicio = '';
    this.filtroDataFim = '';
    this.filtroBusca = '';
    this.carregarPeriodo();
    this.filtrosAbertos = false;
  }

  private buildMap(lista: Agendamento[]): void {
    this.agendamentosMap.clear();
    for (const a of lista) {
      const key = a.dataDesejada?.substring(0, 10);
      if (!key) continue;
      if (!this.agendamentosMap.has(key)) this.agendamentosMap.set(key, []);
      this.agendamentosMap.get(key)!.push(a);
    }
    for (const list of this.agendamentosMap.values()) {
      list.sort((a, b) => (a.horarioDesejado ?? '').localeCompare(b.horarioDesejado ?? ''));
    }
  }

  getAgendamentosDia(dateStr: string): Agendamento[] {
    return this.agendamentosMap.get(dateStr) ?? [];
  }

  // ─── Calendário Mês ──────────────────────────────────────────────────────────

  get calendarWeeks(): CalendarDay[][] {
    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth();
    const firstDay = new Date(year, month, 1);
    const startDow = firstDay.getDay();
    const startDate = new Date(year, month, 1 - startDow);
    const weeks: CalendarDay[][] = [];
    const cur = new Date(startDate);

    for (let w = 0; w < 6; w++) {
      const week: CalendarDay[] = [];
      for (let d = 0; d < 7; d++) {
        const ds = this.toDateStr(cur);
        week.push({
          date: new Date(cur),
          dateStr: ds,
          dayNumber: cur.getDate(),
          isCurrentMonth: cur.getMonth() === month,
          isToday: ds === this.todayStr,
          agendamentos: this.agendamentosMap.get(ds) ?? []
        });
        cur.setDate(cur.getDate() + 1);
      }
      weeks.push(week);
      if (cur.getMonth() !== month && cur.getDay() === 0) break;
    }
    return weeks;
  }

  // ─── Calendário Semana ───────────────────────────────────────────────────────

  get weekDays(): CalendarDay[] {
    const d = new Date(this.currentDate);
    d.setDate(d.getDate() - d.getDay());
    return Array.from({ length: 7 }, (_, i) => {
      const day = new Date(d);
      day.setDate(d.getDate() + i);
      const ds = this.toDateStr(day);
      return {
        date: day,
        dateStr: ds,
        dayNumber: day.getDate(),
        isCurrentMonth: true,
        isToday: ds === this.todayStr,
        agendamentos: this.agendamentosMap.get(ds) ?? []
      };
    });
  }

  // ─── Calendário Dia ──────────────────────────────────────────────────────────

  get agendamentosDiaSelecionado(): Agendamento[] {
    const d = this.diaSelecionado ?? this.currentDate;
    return this.agendamentosMap.get(this.toDateStr(d)) ?? [];
  }

  // ─── Próximos Agendamentos ───────────────────────────────────────────────────

  get proximosAgendamentos(): Agendamento[] {
    const today = this.todayStr;
    return this.agendamentos
      .filter(a => {
        const ds = a.dataDesejada?.substring(0, 10) ?? '';
        return ds >= today && a.status !== StatusAgendamento.Cancelado;
      })
      .sort((a, b) => {
        const da = (a.dataDesejada ?? '') + (a.horarioDesejado ?? '');
        const db = (b.dataDesejada ?? '') + (b.horarioDesejado ?? '');
        return da.localeCompare(db);
      })
      .slice(0, 10);
  }

  // ─── Ações ───────────────────────────────────────────────────────────────────

  abrirNovoAgendamento(dataSelecionada?: string): void {
    this.modalForm = { aberto: true, agendamento: null, dataSelecionada: dataSelecionada ?? null };
  }

  abrirEdicao(a: Agendamento): void {
    this.modalDetalhe = null;
    this.modalForm = { aberto: true, agendamento: a, dataSelecionada: null };
  }

  abrirDetalhe(a: Agendamento, event?: Event): void {
    if (event) event.stopPropagation();
    this.modalDetalhe = a;
  }

  fecharDetalhe(): void {
    this.modalDetalhe = null;
    this.cdr.detectChanges();
  }

  fecharForm(): void {
    this.modalForm = { aberto: false, agendamento: null, dataSelecionada: null };
    this.cdr.detectChanges();
  }

  aoSalvar(a: Agendamento): void {
    this.fecharForm();
    this.substituir(a);
    this.buildMap(this.agendamentos);
    this.cdr.detectChanges();
  }

  aoAtualizar(a: Agendamento): void {
    this.substituir(a);
    this.buildMap(this.agendamentos);
    this.cdr.detectChanges();
  }

  aoOsCriada(servico: any): void {
    this.fecharDetalhe();
    this.carregarPeriodo();
    this.router.navigate(['/servicos', servico.id]);
  }

  clicarDia(day: CalendarDay): void {
    this.diaSelecionado = day.date;
    this.setViewMode('day');
  }

  private substituir(atualizado: Agendamento): void {
    const idx = this.agendamentos.findIndex(a => a.id === atualizado.id);
    if (idx >= 0) {
      this.agendamentos = [...this.agendamentos];
      this.agendamentos[idx] = atualizado;
    } else {
      this.agendamentos = [atualizado, ...this.agendamentos];
    }
  }

  // ─── Utilitários ─────────────────────────────────────────────────────────────

  private toDateStr(date: Date): string {
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }

  formatarData(iso: string): string {
    if (!iso) return '—';
    const d = new Date(iso);
    return d.toLocaleDateString('pt-BR');
  }

  formatarDataCurta(date: Date): string {
    return `${date.getDate()}/${date.getMonth() + 1}`;
  }

  labelDia(date: Date): string {
    return `${this.diasSemana[date.getDay()]} ${date.getDate()}`;
  }

  statusClass2(status: number): string {
    return STATUS_AGENDAMENTO_CLASS[status] ?? '';
  }

  chipTitle(a: Agendamento): string {
    const h = a.horarioDesejado ? `${a.horarioDesejado} ` : '';
    return `${h}${a.nome} / ${a.placa} — ${a.tipoServico}`;
  }

  get temFiltrosAtivos(): boolean {
    return !!(this.filtroStatus || this.filtroDataInicio || this.filtroDataFim || this.filtroBusca);
  }
}
