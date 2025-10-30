using MyBoletoApi.Domain.Entities;

namespace MyBoletoApi.Domain.Repositories.Interfaces;

public interface IBoletoRepository
{
    Task AddAsync(Boleto boleto);
    Task<Boleto?> GetByIdAsync(Guid id);
}
