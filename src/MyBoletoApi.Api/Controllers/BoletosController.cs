using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBoletoApi.Application.Dtos;
using MyBoletoApi.Application.Interfaces;

namespace MyBoletoApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] //  Exige token JWT
public class BoletosController : ControllerBase
{
    private readonly IBoletoService _service;

    public BoletosController(IBoletoService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBoletoDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _service.AddBoletoAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, null);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var boleto = await _service.GetByIdAsync(id);
        if (boleto == null) return NotFound();
        return Ok(boleto);
    }
}
