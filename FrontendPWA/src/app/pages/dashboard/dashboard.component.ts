import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { forkJoin, Subject } from 'rxjs';
import { timeout, takeUntil } from 'rxjs/operators';
import { AuthService } from '../../core/services/auth.service';
import { Usuario } from '../../core/models/usuario';
import { environment } from '../../../environments/environment';

interface DashStats {
  totalClientes: number;
  totalVeiculos: number;
  servicosAbertos: number;
  servicosEmAndamento: number;
  servicosFinalizados: number;
  totalEntradas: number;
  totalSaidas: number;
  saldo: number;
  alertasVencidas: number;
  alertasProximas: number;
}

interface ServicoRecente {
  id: number;
  clienteId: number;
  veiculoId: number;
  dataEntrada: string;
  descricaoProblema: string;
  valorTotal: number;
  status: number;
  cliente?: { nome: string };
  veiculo?: { placa: string; modelo: string };
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
  standalone: true,
  imports: [CommonModule, RouterModule, CurrencyPipe]
})
export class DashboardComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();
  private readonly API = environment.apiUrl;

  stats: DashStats = {
    totalClientes: 0, totalVeiculos: 0,
    servicosAbertos: 0, servicosEmAndamento: 0, servicosFinalizados: 0,
    totalEntradas: 0, totalSaidas: 0, saldo: 0,
    alertasVencidas: 0, alertasProximas: 0
  };

  servicosRecentes: ServicoRecente[] = [];
  manutencoesVencidas: any[] = [];
  readonly isLoading = signal(true);
  readonly loadError = signal(false);
  currentUser: Usuario | null = null;
  today = new Date();

  readonly statusLabels: Record<number, string> = {
    1: 'Aberto', 2: 'Em Andamento', 3: 'Ag. Peça', 4: 'Finalizado', 5: 'Cancelado'
  };

  private readonly saudacoes = [
    'Olá', 'Eaí', 'Oi', 'Salve', 'Fala',
    'E aí, chegou o chefe', 'Bom dia, sua excelência',
    'Olha quem apareceu', 'Só podia ser você',
    'Tá on novamente', 'O sistema tá feliz com sua presença',
    'Finalmente você chegou', 'Era só o que faltava — você aqui!',
    'Pode entrar, a casa é sua',
    'Bem-vindo ao seu reino', 'Chegou o patrão',
    'Alguém pediu o profissional?', 'Preparado pra mais um dia épico',
    'A oficina tá te esperando', 'Bora trabalhar, campeão',
    'O chefe chegou, pode começar',
    'Você chegou e o dia já melhorou',
    'Hoje vai ser um dia fabuloso', 'Pronto pra mandar bem',
    'Pode entrar, o café tá quente', 'A equipe tá orgulhosa de você',
    'Você é a razão desse sistema existir',
    'O lendário voltou', 'Apareceu o manda-chuva',
    'Acesso autorizado ao gênio', 'Bip bip — usuário incrível detectado',
    'Sistema feliz da vida com você aqui',
    'Tá on? Bora nessa!', 'Modo produtividade: ATIVADO',
    'Computador ligou, você apareceu, dia salvo',
    'Hora de fazer história', 'É hoje que a oficina domina',
    'Olha a hora que você chegou… brincadeira, boa hora!',
    'Você: online. Concorrência: com medo',
    'Chegou o capitão', 'Alô, alô, base respondendo',
    'Pronto para o show', 'Hoje tem serviço? Claro, é você aqui',
    'A lenda está online', 'Sem você o sistema fica triste',
    'O MVP chegou', 'Dia abençoado com sua presença',
    'Bora fazer acontecer', 'A oficina agradece sua visita',
    'Você faz parte do time dos melhores',
    'Ops, detectei um ser humano incrível', 'Login efetuado com maestria',
    'Olha quem dominou a senha', 'Tá on, meu bom',
    'Café na mão e sistema no ar — você tá pronto',
    'Suspeito de alta produtividade identificado',
    'A máquina precisa de você', 'Sem estresse, o sistema tá aqui',
    'Boas-vindas ao quartel-general', 'Chegou o engenheiro-chefe',
    'Vamos nessa, nada vai te parar hoje',
    'Sistema says: você arraса', 'Olha quem fez login com sucesso',
    'Bora fazer a magia acontecer', 'Que venham os desafios',
    'Você vs. o dia — minha aposta é em você',
    'Missão do dia: arrasar. Status: em andamento',
    'Checklist do dia: aparecer ✅', 'Você veio, viu e vai conquistar',
    'Salve, guerreiro da chave de fenda digital',
    'Mais um dia de glória te aguarda', 'Bora resolver o mundo',
    'Presença confirmada no hall da fama',
    'Saudações, mestre das ordens de serviço',
    'Status: online. Nível: profissional',
    'Detectei potencial ilimitado por aqui',
    'A oficina precisa do seu talento hoje',
    'Sistema ligado e pronto pra te obedecer',
    'Pode mandar ver, o dashboard tá a postos',
    'Boas-vindas de volta ao covil do sucesso',
    'Hoje vai ser o dia, eu sei disso',
    'Carregando genialidade… 100% concluído',
    'Temos um usuário premium por aqui',
    'Entrou com estilo, como sempre',
    'Aqui o patrão manda — e você chegou',
    'Missão: gerenciar a oficina. Agente: você',
    'Acesso liberado para o ser mais organizado da oficina',
    'Bem-vindo ao seu escritório digital',
    'Boa tarde / manhã / noite — de qualquer jeito, bom demais',
    'O sistema bate continência pra você',
    'Você e o dashboard juntos são imbatíveis',
    'Olha quem chegou para salvar o dia',
    'Ei, ei, ei — o responsável tá aqui',
    'A casa já estava te esperando',
    'O sistema suspirou de alívio com seu login',
    'Hoje a meta é: arrasar. Spoiler: você vai',
    'Bem-vindo, lá vem coisa boa por aí'
  ];

  private readonly emojis = [
    '👋', '🤙', '😎', '🚀', '💪', '🔥', '⚡', '🛠️', '🏆', '🎯',
    '😄', '🤝', '👊', '🌟', '💡', '🎉', '🦾', '😂', '🧠', '🏅',
    '🤩', '😏', '👍', '💥', '🤘', '🧰', '🎸', '🦁', '🐐', '🏎️'
  ];

  readonly saudacao = this.saudacoes[Math.floor(Math.random() * this.saudacoes.length)];
  readonly emoji = this.emojis[Math.floor(Math.random() * this.emojis.length)];

  constructor(private http: HttpClient, private authService: AuthService) {}

  ngOnInit(): void {
    this.currentUser = this.authService.getCurrentUser();
    this.loadData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadData(): void {
    const inicio = new Date(this.today.getFullYear(), this.today.getMonth(), 1).toISOString();
    const fim = new Date(this.today.getFullYear(), this.today.getMonth() + 1, 0, 23, 59, 59).toISOString();

    forkJoin({
      clientes: this.http.get<any[]>(`${this.API}/clientes?apenasAtivos=true`),
      veiculos: this.http.get<any[]>(`${this.API}/veiculos?apenasAtivos=true`),
      servicos: this.http.get<ServicoRecente[]>(`${this.API}/servicos`),
      saldo: this.http.get<any>(`${this.API}/movimentacoesfinanceiras/saldo?dataInicio=${inicio}&dataFim=${fim}`),
      alertas: this.http.get<any>(`${this.API}/manutencoesperiodicas/alertas`)
    }).pipe(
      timeout(15000),
      takeUntil(this.destroy$)
    ).subscribe({
      next: ({ clientes, veiculos, servicos, saldo, alertas }) => {
        this.stats.totalClientes = clientes.length;
        this.stats.totalVeiculos = veiculos.length;
        this.stats.servicosAbertos = servicos.filter((s: any) => s.status === 1).length;
        this.stats.servicosEmAndamento = servicos.filter((s: any) => s.status === 2).length;
        this.stats.servicosFinalizados = servicos.filter((s: any) => s.status === 4).length;
        this.stats.totalEntradas = saldo.totalEntradas ?? 0;
        this.stats.totalSaidas = saldo.totalSaidas ?? 0;
        this.stats.saldo = saldo.saldo ?? 0;
        this.stats.alertasVencidas = alertas.vencidas ?? 0;
        this.stats.alertasProximas = alertas.vencendo ?? 0;
        this.manutencoesVencidas = alertas.manutencoesVencidas ?? [];
        this.servicosRecentes = servicos.slice(0, 5);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.loadError.set(true);
      }
    });
  }

  statusLabel(s: number): string { return this.statusLabels[s] ?? ''; }

  statusClass(s: number): string {
    const map: Record<number, string> = { 1: 'aberto', 2: 'andamento', 3: 'peca', 4: 'finalizado', 5: 'cancelado' };
    return map[s] ?? 'cancelado';
  }

  get mesAtual(): string {
    return this.today.toLocaleDateString('pt-BR', { month: 'long', year: 'numeric' });
  }

  abrirWhatsApp(m: any): void {
    const numero = (m.cliente?.whatsApp || m.cliente?.telefone || '').replace(/\D/g, '');
    if (!numero) return;

    const veiculo = m.veiculo
      ? `${m.veiculo.marca} ${m.veiculo.modelo} (${m.veiculo.ano})`
      : `Veículo #${m.veiculoId}`;
    const placa = m.veiculo?.placa ?? '';
    const data = new Date(m.dataPrevistaProximaManutencao).toLocaleDateString('pt-BR');
    const msg =
      `Olá, tudo bem?\n\nIdentificamos que a manutenção periódica do veículo ${veiculo} - placa ${placa} está vencida desde o dia ${data}.\n\nManutenção: ${m.tipoManutencao}\n\nRecomendamos o agendamento para evitar problemas futuros com o veículo.\n\nPodemos verificar um horário para você?`;

    window.open(`https://wa.me/${numero}?text=${encodeURIComponent(msg)}`, '_blank');
  }
}
