using MyBoletoApi.Application.Dtos;

namespace MyBoletoApi.Application.Interfaces;

public interface IBancoService
{
    Task AddBancoAsync(CreateBancoDto dto);
    Task<List<BancoDto>> GetAllAsync();
    Task<BancoDto?> GetByCodigoAsync(string codigo);
}
