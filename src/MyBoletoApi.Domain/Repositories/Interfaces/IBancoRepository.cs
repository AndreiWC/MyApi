using MyBoletoApi.Domain.Entities;

namespace MyBoletoApi.Domain.Repositories.Interfaces;

public interface IBancoRepository
{
    Task AddAsync(Banco banco);
    Task<List<Banco>> GetAllAsync();
    Task<Banco?> GetByCodigoAsync(string codigoBanco);
    Task<Banco?> GetByIdAsync(Guid id);
}
