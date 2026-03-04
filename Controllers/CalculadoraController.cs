using Microsoft.AspNetCore.Mvc;
using Calculadora.Data;
using Calculadora.Services;

namespace Calculadora.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculadoraController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly CalculoService _service;

    public CalculadoraController(AppDbContext context, CalculoService service)
    {
        _context = context;
        _service = service;
    }

    [HttpPost("simular")]
    public IActionResult Calcular([FromBody] SimulacaoRequest request)
    {
        // Rende a partir do dia seguinte (> DataAplicacao)
        var taxas = _context.Cotacoes
            .Where(c => c.Indexador == "SQI" &&
                        c.Data > request.DataAplicacao &&
                        c.Data <= request.DataFinal)
            .OrderBy(c => c.Data)
            .Select(c => c.Valor)
            .ToList();

        if (!taxas.Any())
            return BadRequest("Sem dados de cotação para o período (lembre-se: a rentabilidade inicia no dia seguinte à aplicação).");

        var resultado = _service.ExecutarCalculo(request.ValorInvestido, taxas);

        return Ok(new
        {
            fatorAcumulado = resultado.fatorAcumulado,
            valorAtualizado = Math.Round(resultado.valorFinal, 2) // Mostra 2 casas no JSON
        });
    }
}

public record SimulacaoRequest(decimal ValorInvestido, DateTime DataAplicacao, DateTime DataFinal);