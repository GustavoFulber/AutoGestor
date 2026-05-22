using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MovimentacoesFinanceirasController : ControllerBase
    {
        private readonly IMovimentacaoFinanceiraRepository _movimentacaoRepository;

        public MovimentacoesFinanceirasController(IMovimentacaoFinanceiraRepository movimentacaoRepository)
        {
            _movimentacaoRepository = movimentacaoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimentacaoFinanceira>>> GetAll(
            [FromQuery] DateTime? dataInicial = null,
            [FromQuery] DateTime? dataFinal = null,
            [FromQuery] int? categoria = null,
            [FromQuery] int? tipo = null)
        {
            var result = await _movimentacaoRepository.GetAllAsync();

            if (dataInicial.HasValue)
                result = result.Where(m => m.Data.Date >= dataInicial.Value.Date);

            if (dataFinal.HasValue)
                result = result.Where(m => m.Data.Date <= dataFinal.Value.Date);

            if (categoria.HasValue)
                result = result.Where(m => (int)m.Categoria == categoria.Value);

            if (tipo.HasValue)
                result = result.Where(m => (int)m.Tipo == tipo.Value);

            return Ok(result.OrderByDescending(m => m.Data));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovimentacaoFinanceira>> GetById(int id)
        {
            var result = await _movimentacaoRepository.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("periodo")]
        public async Task<ActionResult<IEnumerable<MovimentacaoFinanceira>>> GetByPeriodo(
            [FromQuery] DateTime dataInicio,
            [FromQuery] DateTime dataFim)
        {
            var result = await _movimentacaoRepository.GetByPeriodoAsync(dataInicio, dataFim);
            return Ok(result);
        }

        [HttpGet("tipo/{tipoFiltro}")]
        public async Task<ActionResult<IEnumerable<MovimentacaoFinanceira>>> GetByTipo(TipoMovimentacao tipoFiltro)
        {
            var result = await _movimentacaoRepository.GetByTipoAsync(tipoFiltro);
            return Ok(result);
        }

        [HttpGet("categoria/{categoriaFiltro}")]
        public async Task<ActionResult<IEnumerable<MovimentacaoFinanceira>>> GetByCategoria(CategoriaMovimentacao categoriaFiltro)
        {
            var result = await _movimentacaoRepository.GetByCategoriaAsync(categoriaFiltro);
            return Ok(result);
        }

        [HttpGet("saldo")]
        public async Task<ActionResult<SaldoResponse>> GetSaldo(
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            var dataInicioFilter = dataInicio ?? DateTime.MinValue;
            var dataFimFilter = dataFim ?? DateTime.MaxValue;

            var entradas = await _movimentacaoRepository.GetTotalEntradasAsync(dataInicioFilter, dataFimFilter);
            var saidas = await _movimentacaoRepository.GetTotalSaidasAsync(dataInicioFilter, dataFimFilter);

            return Ok(new SaldoResponse
            {
                TotalEntradas = entradas,
                TotalSaidas = saidas,
                Saldo = entradas - saidas,
                PeriodoInicio = dataInicioFilter,
                PeriodoFim = dataFimFilter
            });
        }

        [HttpGet("resumo-mensal")]
        public async Task<ActionResult<IEnumerable<ResumoMensalResponse>>> GetResumoMensal(
            [FromQuery] int ano = 0)
        {
            var anoFilter = ano > 0 ? ano : DateTime.Now.Year;
            var result = await _movimentacaoRepository.GetResumoMensalAsync(anoFilter);

            var response = result.Select(r => new ResumoMensalResponse
            {
                Mes = r.Mes,
                Ano = r.Ano,
                TotalEntradas = r.TotalEntradas,
                TotalSaidas = r.TotalSaidas,
                Saldo = r.Saldo
            });

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<MovimentacaoFinanceira>> Create([FromBody] MovimentacaoFinanceira movimentacao)
        {
            movimentacao.Data = movimentacao.Data == default ? DateTime.UtcNow : movimentacao.Data;
            movimentacao.CreatedAt = DateTime.UtcNow;
            var result = await _movimentacaoRepository.AddAsync(movimentacao);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MovimentacaoFinanceira>> Update(int id, [FromBody] MovimentacaoFinanceira movimentacao)
        {
            if (id != movimentacao.Id)
                return BadRequest("ID da URL não coincide com o ID do corpo da requisição");

            movimentacao.UpdatedAt = DateTime.UtcNow;
            var result = await _movimentacaoRepository.UpdateAsync(movimentacao);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _movimentacaoRepository.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }

    public class SaldoResponse
    {
        public decimal TotalEntradas { get; set; }
        public decimal TotalSaidas { get; set; }
        public decimal Saldo { get; set; }
        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFim { get; set; }
    }

    public class ResumoMensalResponse
    {
        public int Mes { get; set; }
        public int Ano { get; set; }
        public decimal TotalEntradas { get; set; }
        public decimal TotalSaidas { get; set; }
        public decimal Saldo { get; set; }
    }
}
