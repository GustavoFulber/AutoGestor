using Aplicacao.Commands.Agendamentos;
using Aplicacao.Commands.Pix;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/consulta")]
    [AllowAnonymous]
    public class ConsultaPublicaController : ControllerBase
    {
        private readonly IClienteRepository _clienteRepo;
        private readonly IVeiculoRepository _veiculoRepo;
        private readonly IServicoRepository _servicoRepo;
        private readonly IManutencaoPeriodicaRepository _manutencaoRepo;
        private readonly IMediator _mediator;

        public ConsultaPublicaController(
            IClienteRepository clienteRepo,
            IVeiculoRepository veiculoRepo,
            IServicoRepository servicoRepo,
            IManutencaoPeriodicaRepository manutencaoRepo,
            IMediator mediator)
        {
            _clienteRepo = clienteRepo;
            _veiculoRepo = veiculoRepo;
            _servicoRepo = servicoRepo;
            _manutencaoRepo = manutencaoRepo;
            _mediator = mediator;
        }

        // GET /api/consulta/servicos?cpf=12345678901
        [HttpGet("servicos")]
        public async Task<ActionResult<IEnumerable<ServicoPublicoDto>>> ConsultarServicos([FromQuery] string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return BadRequest(new { message = "CPF é obrigatório" });

            var cpfLimpo = LimparNumeros(cpf);
            if (cpfLimpo.Length != 11)
                return BadRequest(new { message = "CPF inválido. Informe 11 dígitos." });

            var cliente = await _clienteRepo.GetByCpfCnpjAsync(cpfLimpo);
            if (cliente == null)
                return Ok(Array.Empty<ServicoPublicoDto>());

            var servicos = await _servicoRepo.GetByClienteIdAsync(cliente.Id);
            var resultado = servicos
                .Where(s => s.Status != StatusServico.Cancelado)
                .OrderByDescending(s => s.DataEntrada)
                .Select(MapServicoPublico)
                .ToList();

            return Ok(resultado);
        }

        // GET /api/consulta/ordens?cpf=12345678901   ou   ?placa=ABC1234
        [HttpGet("ordens")]
        public async Task<ActionResult<IEnumerable<ServicoPublicoDto>>> ConsultarOrdens(
            [FromQuery] string? cpf, [FromQuery] string? placa)
        {
            if (string.IsNullOrWhiteSpace(cpf) && string.IsNullOrWhiteSpace(placa))
                return BadRequest(new { message = "Informe o CPF ou a placa do veículo" });

            IEnumerable<Servico> servicos = [];

            if (!string.IsNullOrWhiteSpace(cpf))
            {
                var cpfLimpo = LimparNumeros(cpf);
                if (cpfLimpo.Length != 11)
                    return BadRequest(new { message = "CPF inválido. Informe 11 dígitos." });

                var cliente = await _clienteRepo.GetByCpfCnpjAsync(cpfLimpo);
                if (cliente != null)
                    servicos = await _servicoRepo.GetByClienteIdAsync(cliente.Id);
            }
            else
            {
                var placaLimpa = NormalizarPlaca(placa!);
                var veiculo = await _veiculoRepo.GetByPlacaAsync(placaLimpa);
                if (veiculo != null)
                    servicos = await _servicoRepo.GetByVeiculoIdAsync(veiculo.Id);
            }

            var resultado = servicos
                .Where(s => s.Status == StatusServico.Aberto
                         || s.Status == StatusServico.EmAndamento
                         || s.Status == StatusServico.AguardandoPeca)
                .OrderByDescending(s => s.DataEntrada)
                .Select(MapServicoPublico)
                .ToList();

            return Ok(resultado);
        }

        // GET /api/consulta/manutencoes?cpf=12345678901   ou   ?placa=ABC1234
        [HttpGet("manutencoes")]
        public async Task<ActionResult<IEnumerable<ManutencaoPublicaDto>>> ConsultarManutencoes(
            [FromQuery] string? cpf, [FromQuery] string? placa)
        {
            if (string.IsNullOrWhiteSpace(cpf) && string.IsNullOrWhiteSpace(placa))
                return BadRequest(new { message = "Informe o CPF ou a placa do veículo" });

            IEnumerable<ManutencaoPeriodica> manutencoes = [];

            if (!string.IsNullOrWhiteSpace(cpf))
            {
                var cpfLimpo = LimparNumeros(cpf);
                if (cpfLimpo.Length != 11)
                    return BadRequest(new { message = "CPF inválido. Informe 11 dígitos." });

                var cliente = await _clienteRepo.GetByCpfCnpjAsync(cpfLimpo);
                if (cliente != null)
                    manutencoes = await _manutencaoRepo.GetByClienteIdAsync(cliente.Id);
            }
            else
            {
                var placaLimpa = NormalizarPlaca(placa!);
                var veiculo = await _veiculoRepo.GetByPlacaAsync(placaLimpa);
                if (veiculo != null)
                    manutencoes = await _manutencaoRepo.GetByVeiculoIdAsync(veiculo.Id);
            }

            var resultado = manutencoes
                .Where(m => m.Status != StatusManutencao.Cancelada)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .Select(MapManutencaoPublica)
                .ToList();

            return Ok(resultado);
        }

        // GET /api/consulta/verificar-cpf/{cpf}
        [HttpGet("verificar-cpf/{cpf}")]
        public async Task<ActionResult<ClientePublicoDto>> VerificarCpf(string cpf)
        {
            var cpfLimpo = LimparNumeros(cpf);
            if (cpfLimpo.Length != 11)
                return BadRequest(new { message = "CPF inválido." });

            var cliente = await _clienteRepo.GetByCpfCnpjAsync(cpfLimpo);
            if (cliente == null)
                return Ok(new { encontrado = false });

            return Ok(new ClientePublicoDto
            {
                Encontrado = true,
                ClienteId = cliente.Id,
                Nome = cliente.Nome,
                Telefone = cliente.Telefone,
                WhatsApp = cliente.WhatsApp
            });
        }

        // GET /api/consulta/verificar-placa/{placa}
        [HttpGet("verificar-placa/{placa}")]
        public async Task<ActionResult<VeiculoPublicoDto>> VerificarPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return BadRequest(new { message = "Placa é obrigatória." });

            var placaLimpa = NormalizarPlaca(placa);
            var veiculo = await _veiculoRepo.GetByPlacaAsync(placaLimpa);
            if (veiculo == null)
                return Ok(new { encontrado = false });

            return Ok(new VeiculoPublicoDto
            {
                Encontrado = true,
                VeiculoId = veiculo.Id,
                Placa = veiculo.Placa,
                Marca = veiculo.Marca,
                Modelo = veiculo.Modelo,
                Ano = veiculo.Ano,
                ClienteId = veiculo.ClienteId
            });
        }

        // POST /api/consulta/pix/gerar
        [HttpPost("pix/gerar")]
        public async Task<ActionResult<GerarPixResponse>> GerarPixPublico([FromBody] ConsultaPixRequest request)
        {
            var servico = await _servicoRepo.GetByIdAsync(request.ServicoId);
            if (servico == null)
                return NotFound(new { message = "Serviço não encontrado." });

            var valorTotal = servico.ValorMaoDeObra + servico.ValorPecas;
            if (valorTotal <= 0)
                return BadRequest(new { message = "Este serviço não possui valor a pagar." });

            try
            {
                var result = await _mediator.Send(new GerarPixCommand
                {
                    Origem = "SERVICO",
                    OrigemId = request.ServicoId,
                    Valor = valorTotal,
                    Descricao = $"Servico {request.ServicoId}"
                });
                return Ok(result);
            }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        // POST /api/consulta/agendamentos/solicitar
        [HttpPost("agendamentos/solicitar")]
        public async Task<ActionResult> SolicitarAgendamento([FromBody] CreateAgendamentoCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return Ok(new { id = result.Id, message = "Agendamento solicitado com sucesso! Entraremos em contato para confirmar." });
            }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // PUT /api/consulta/agendamentos/{id}/complementar
        [HttpPut("agendamentos/{id}/complementar")]
        public async Task<ActionResult> ComplementarAgendamento(int id, [FromBody] ComplementarAgendamentoRequest request)
        {
            try
            {
                var command = new EditarAgendamentoCommand
                {
                    Id = id,
                    Nome = request.Nome,
                    Cpf = request.Cpf,
                    Telefone = request.Telefone,
                    WhatsApp = !string.IsNullOrWhiteSpace(request.WhatsApp) ? request.WhatsApp : request.Telefone,
                    Placa = request.Placa,
                    Marca = request.Marca,
                    Modelo = request.Modelo,
                    TipoServico = request.TipoServico,
                    DescricaoProblema = request.DescricaoProblema,
                    DataDesejada = request.DataDesejada,
                    HorarioDesejado = request.HorarioDesejado,
                    Observacoes = request.Observacoes
                };
                var result = await _mediator.Send(command);
                return Ok(new { id = result.Id, message = "Agendamento complementado com sucesso." });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // GET /api/consulta/historico/{placa}
        [HttpGet("historico/{placa}")]
        public async Task<ActionResult<IEnumerable<ManutencaoPublicaDto>>> ConsultarHistorico(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return BadRequest(new { message = "Placa é obrigatória" });

            var placaLimpa = NormalizarPlaca(placa);
            var veiculo = await _veiculoRepo.GetByPlacaAsync(placaLimpa);
            if (veiculo == null)
                return Ok(Array.Empty<ManutencaoPublicaDto>());

            var manutencoes = await _manutencaoRepo.GetByVeiculoIdAsync(veiculo.Id);
            var resultado = manutencoes
                .Where(m => m.Status == StatusManutencao.Realizada)
                .OrderByDescending(m => m.DataUltimaManutencao)
                .Select(MapManutencaoPublica)
                .ToList();

            return Ok(resultado);
        }

        // ─── helpers privados ────────────────────────────────────────────────

        private static string LimparNumeros(string valor) =>
            new string(valor.Where(char.IsDigit).ToArray());

        private static string NormalizarPlaca(string placa) =>
            placa.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        private static string LabelStatus(StatusServico s) => s switch
        {
            StatusServico.Aberto        => "Aberto",
            StatusServico.EmAndamento   => "Em Andamento",
            StatusServico.AguardandoPeca => "Aguardando Peça",
            StatusServico.Finalizado    => "Finalizado",
            StatusServico.Cancelado     => "Cancelado",
            _ => s.ToString()
        };

        private static string LabelStatusManutencao(StatusManutencao s) => s switch
        {
            StatusManutencao.EmDia             => "Em Dia",
            StatusManutencao.ProximaVencimento => "Próxima do Vencimento",
            StatusManutencao.Vencida           => "Vencida",
            StatusManutencao.Realizada         => "Realizada",
            StatusManutencao.Cancelada         => "Cancelada",
            _ => s.ToString()
        };

        private static ServicoPublicoDto MapServicoPublico(Servico s) => new()
        {
            Id                = s.Id,
            DataEntrada       = s.DataEntrada.ToString("dd/MM/yyyy"),
            DataConclusao     = s.DataConclusao?.ToString("dd/MM/yyyy"),
            DescricaoProblema = s.DescricaoProblema,
            ServicosRealizados = s.ServicosRealizados,
            PecasUtilizadas   = s.PecasUtilizadas,
            ValorTotal        = s.ValorMaoDeObra + s.ValorPecas,
            Status            = LabelStatus(s.Status),
            StatusId          = (int)s.Status,
            Observacoes       = s.Observacoes,
            Placa             = s.Veiculo?.Placa ?? "",
            Veiculo           = s.Veiculo != null
                                    ? $"{s.Veiculo.Marca} {s.Veiculo.Modelo} ({s.Veiculo.Ano})"
                                    : ""
        };

        private static ManutencaoPublicaDto MapManutencaoPublica(ManutencaoPeriodica m) => new()
        {
            Id                           = m.Id,
            TipoManutencao               = m.TipoManutencao,
            DataUltimaManutencao         = m.DataUltimaManutencao.ToString("dd/MM/yyyy"),
            DataPrevistaProximaManutencao = m.DataPrevistaProximaManutencao.ToString("dd/MM/yyyy"),
            QuilometragemProximaManutencao = m.QuilometragemProximaManutencao,
            Status                       = LabelStatusManutencao(m.Status),
            StatusId                     = (int)m.Status,
            Observacoes                  = m.Observacoes,
            Placa                        = m.Veiculo?.Placa ?? "",
            Veiculo                      = m.Veiculo != null
                                               ? $"{m.Veiculo.Marca} {m.Veiculo.Modelo} ({m.Veiculo.Ano})"
                                               : ""
        };
    }

    public class ServicoPublicoDto
    {
        public int Id { get; set; }
        public string DataEntrada { get; set; } = "";
        public string? DataConclusao { get; set; }
        public string DescricaoProblema { get; set; } = "";
        public string ServicosRealizados { get; set; } = "";
        public string PecasUtilizadas { get; set; } = "";
        public decimal ValorTotal { get; set; }
        public string Status { get; set; } = "";
        public int StatusId { get; set; }
        public string Observacoes { get; set; } = "";
        public string Placa { get; set; } = "";
        public string Veiculo { get; set; } = "";
    }

    public class ManutencaoPublicaDto
    {
        public int Id { get; set; }
        public string TipoManutencao { get; set; } = "";
        public string DataUltimaManutencao { get; set; } = "";
        public string DataPrevistaProximaManutencao { get; set; } = "";
        public int? QuilometragemProximaManutencao { get; set; }
        public string Status { get; set; } = "";
        public int StatusId { get; set; }
        public string Observacoes { get; set; } = "";
        public string Placa { get; set; } = "";
        public string Veiculo { get; set; } = "";
    }

    public class ClientePublicoDto
    {
        public bool Encontrado { get; set; }
        public int? ClienteId { get; set; }
        public string Nome { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string WhatsApp { get; set; } = "";
    }

    public class VeiculoPublicoDto
    {
        public bool Encontrado { get; set; }
        public int? VeiculoId { get; set; }
        public int? ClienteId { get; set; }
        public string Placa { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int Ano { get; set; }
    }

    public class ConsultaPixRequest
    {
        public int ServicoId { get; set; }
    }

    public class ComplementarAgendamentoRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string TipoServico { get; set; } = string.Empty;
        public string DescricaoProblema { get; set; } = string.Empty;
        public DateTime DataDesejada { get; set; }
        public string HorarioDesejado { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
    }
}
