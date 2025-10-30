using Microsoft.AspNetCore.Mvc;
using MyBoletoApi.Application.Dtos;
using MyBoletoApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace MyBoletoApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] //  Exige token JWT
public class BancosController : ControllerBase
{
    private readonly IBancoService _service;

    public BancosController(IBancoService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBancoDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _service.AddBancoAsync(dto);
        return CreatedAtAction(nameof(GetByCodigo), new { codigo = dto.CodigoBanco }, null);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetAllAsync();
        return Ok(list);
    }

    [HttpGet("{codigo}")]
    public async Task<IActionResult> GetByCodigo(string codigo)
    {
        var banco = await _service.GetByCodigoAsync(codigo);
        if (banco == null) return NotFound();
        return Ok(banco);
    }
}
