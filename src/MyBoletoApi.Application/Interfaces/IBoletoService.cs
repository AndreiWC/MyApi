using MyBoletoApi.Application.Dtos;

namespace MyBoletoApi.Application.Interfaces;

public interface IBoletoService
{
    Task AddBoletoAsync(CreateBoletoDto dto);
    Task<BoletoDto?> GetByIdAsync(Guid id);
}
