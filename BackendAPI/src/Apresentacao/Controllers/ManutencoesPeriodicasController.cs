using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ManutencoesPeriodicasController : ControllerBase
    {
        private readonly IManutencaoPeriodicaRepository _manutencaoRepository;
        private readonly IVeiculoRepository _veiculoRepository;

        public ManutencoesPeriodicasController(
            IManutencaoPeriodicaRepository manutencaoRepository,
            IVeiculoRepository veiculoRepository)
        {
            _manutencaoRepository = manutencaoRepository;
            _veiculoRepository = veiculoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ManutencaoPeriodica>>> GetAll()
        {
            var result = await _manutencaoRepository.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ManutencaoPeriodica>> GetById(int id)
        {
            var result = await _manutencaoRepository.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<ManutencaoPeriodica>>> GetByCliente(int clienteId)
        {
            var result = await _manutencaoRepository.GetByClienteIdAsync(clienteId);
            return Ok(result);
        }

        [HttpGet("veiculo/{veiculoId}")]
        public async Task<ActionResult<IEnumerable<ManutencaoPeriodica>>> GetByVeiculo(int veiculoId)
        {
            var result = await _manutencaoRepository.GetByVeiculoIdAsync(veiculoId);
            return Ok(result);
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<ManutencaoPeriodica>>> GetByStatus(StatusManutencao status)
        {
            var result = await _manutencaoRepository.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("vencendo")]
        public async Task<ActionResult<IEnumerable<ManutencaoPeriodica>>> GetVencendo([FromQuery] int dias = 30)
        {
            var result = await _manutencaoRepository.GetVencendoAsync(dias);
            return Ok(result);
        }

        [HttpGet("vencidas")]
        public async Task<ActionResult<IEnumerable<ManutencaoPeriodica>>> GetVencidas()
        {
            var result = await _manutencaoRepository.GetVencidasAsync();
            return Ok(result);
        }

        [HttpGet("alertas")]
        public async Task<ActionResult<AlertasResponse>> GetAlertas()
        {
            var todas = await _manutencaoRepository.GetAllAsync();
            var agora = DateTime.UtcNow;

            var vencidas = new List<ManutencaoPeriodica>();
            var vencendo = new List<ManutencaoPeriodica>();

            foreach (var m in todas.Where(m => m.Status != StatusManutencao.Realizada && m.Status != StatusManutencao.Cancelada))
            {
                var (status, motivo) = await CalcularStatusAsync(m);
                if (status == StatusManutencao.Vencida)
                    vencidas.Add(m);
                else if (status == StatusManutencao.ProximaVencimento)
                    vencendo.Add(m);
            }

            return Ok(new AlertasResponse
            {
                Vencendo = vencendo.Count,
                Vencidas = vencidas.Count,
                TotalAlertas = vencendo.Count + vencidas.Count,
                ManutencoesVencendo = vencendo,
                ManutencoesVencidas = vencidas
            });
        }

        [HttpPost]
        public async Task<ActionResult<ManutencaoPeriodica>> Create([FromBody] ManutencaoPeriodica manutencao)
        {
            CalcularProximosValores(manutencao);

            var veiculo = await _veiculoRepository.GetByIdAsync(manutencao.VeiculoId);
            var (status, motivo) = CalcularStatus(manutencao, veiculo?.QuilometragemAtual);
            manutencao.Status = status;
            manutencao.MotivoStatus = motivo;
            manutencao.CreatedAt = DateTime.UtcNow;

            var result = await _manutencaoRepository.AddAsync(manutencao);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ManutencaoPeriodica>> Update(int id, [FromBody] ManutencaoPeriodica manutencao)
        {
            if (id != manutencao.Id)
                return BadRequest("ID da URL não coincide com o ID do corpo da requisição");

            CalcularProximosValores(manutencao);

            var veiculo = await _veiculoRepository.GetByIdAsync(manutencao.VeiculoId);
            var (status, motivo) = CalcularStatus(manutencao, veiculo?.QuilometragemAtual);
            manutencao.Status = status;
            manutencao.MotivoStatus = motivo;
            manutencao.UpdatedAt = DateTime.UtcNow;

            var result = await _manutencaoRepository.UpdateAsync(manutencao);
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> AtualizarStatus(int id, [FromBody] AtualizarStatusRequest request)
        {
            try
            {
                await _manutencaoRepository.AtualizarStatusAsync(id, request.Status);
                return Ok(new { message = "Status atualizado com sucesso" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Manutenção não encontrada");
            }
        }

        [HttpPut("{id}/realizar")]
        public async Task<ActionResult<ManutencaoPeriodica>> RealizarManutencao(int id, [FromBody] RealizarManutencaoRequest request)
        {
            var manutencao = await _manutencaoRepository.GetByIdAsync(id);
            if (manutencao == null)
                return NotFound("Manutenção não encontrada");

            manutencao.DataUltimaManutencao = request.DataRealizacao;
            manutencao.QuilometragemUltimaManutencao = request.QuilometragemAtual ?? manutencao.QuilometragemUltimaManutencao;
            manutencao.Status = StatusManutencao.Realizada;
            manutencao.MotivoStatus = "Realizada manualmente";
            manutencao.ServicoId = request.ServicoId;
            manutencao.UpdatedAt = DateTime.UtcNow;

            CalcularProximosValores(manutencao);

            var result = await _manutencaoRepository.UpdateAsync(manutencao);
            return Ok(result);
        }

        [HttpPost("recalcular-por-veiculo/{veiculoId}")]
        public async Task<ActionResult> RecalcularPorVeiculo(int veiculoId)
        {
            var veiculo = await _veiculoRepository.GetByIdAsync(veiculoId);
            if (veiculo == null)
                return NotFound("Veículo não encontrado");

            var manutencoes = await _manutencaoRepository.GetByVeiculoIdAsync(veiculoId);
            var manutencoesPendentes = manutencoes
                .Where(m => m.Status != StatusManutencao.Realizada && m.Status != StatusManutencao.Cancelada)
                .ToList();

            foreach (var m in manutencoesPendentes)
            {
                var (status, motivo) = CalcularStatus(m, veiculo.QuilometragemAtual);
                m.Status = status;
                m.MotivoStatus = motivo;
                m.UpdatedAt = DateTime.UtcNow;
                await _manutencaoRepository.UpdateAsync(m);
            }

            return Ok(new { recalculadas = manutencoesPendentes.Count });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _manutencaoRepository.DeleteAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

        private void CalcularProximosValores(ManutencaoPeriodica m)
        {
            m.DataPrevistaProximaManutencao = m.DataUltimaManutencao.AddDays(m.PeriodicidadeDias > 0 ? m.PeriodicidadeDias : 180);

            if (m.IntervaloKm.HasValue && m.QuilometragemUltimaManutencao.HasValue)
                m.QuilometragemProximaManutencao = m.QuilometragemUltimaManutencao.Value + m.IntervaloKm.Value;
        }

        private (StatusManutencao status, string motivo) CalcularStatus(ManutencaoPeriodica m, int? kmAtualVeiculo)
        {
            var agora = DateTime.UtcNow;
            var avisoKm = m.KmAvisoAntecipado ?? 1000;
            var avisoDias = 30;

            bool vencidaPorData = m.DataPrevistaProximaManutencao < agora;
            bool vencidaPorKm = m.QuilometragemProximaManutencao.HasValue && kmAtualVeiculo.HasValue
                && kmAtualVeiculo.Value >= m.QuilometragemProximaManutencao.Value;

            bool proxPorData = !vencidaPorData && m.DataPrevistaProximaManutencao <= agora.AddDays(avisoDias);
            bool proxPorKm = !vencidaPorKm && m.QuilometragemProximaManutencao.HasValue && kmAtualVeiculo.HasValue
                && (m.QuilometragemProximaManutencao.Value - kmAtualVeiculo.Value) <= avisoKm;

            if (vencidaPorData && vencidaPorKm)
                return (StatusManutencao.Vencida, "Vencida por data e quilometragem");
            if (vencidaPorData)
                return (StatusManutencao.Vencida, "Vencida por data");
            if (vencidaPorKm)
                return (StatusManutencao.Vencida, "Vencida por quilometragem");
            if (proxPorData && proxPorKm)
                return (StatusManutencao.ProximaVencimento, "A vencer por data e quilometragem");
            if (proxPorKm)
                return (StatusManutencao.ProximaVencimento, "A vencer por quilometragem");
            if (proxPorData)
                return (StatusManutencao.ProximaVencimento, "A vencer por data");

            return (StatusManutencao.EmDia, "Em dia");
        }

        private async Task<(StatusManutencao status, string motivo)> CalcularStatusAsync(ManutencaoPeriodica m)
        {
            var veiculo = await _veiculoRepository.GetByIdAsync(m.VeiculoId);
            return CalcularStatus(m, veiculo?.QuilometragemAtual);
        }
    }

    public class AtualizarStatusRequest
    {
        public StatusManutencao Status { get; set; }
    }

    public class RealizarManutencaoRequest
    {
        public DateTime DataRealizacao { get; set; }
        public int? QuilometragemAtual { get; set; }
        public int? ServicoId { get; set; }
        public string? Observacoes { get; set; }
    }

    public class AlertasResponse
    {
        public int Vencendo { get; set; }
        public int Vencidas { get; set; }
        public int TotalAlertas { get; set; }
        public IEnumerable<ManutencaoPeriodica> ManutencoesVencendo { get; set; } = new List<ManutencaoPeriodica>();
        public IEnumerable<ManutencaoPeriodica> ManutencoesVencidas { get; set; } = new List<ManutencaoPeriodica>();
    }
}
