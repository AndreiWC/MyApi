using Microsoft.EntityFrameworkCore;
using MyBoletoApi.Domain.Entities;
using MyBoletoApi.Domain.Repositories.Interfaces;
using MyBoletoApi.Infrastructure.Data;

namespace MyBoletoApi.Infrastructure.Repositories;

public class BoletoRepository : IBoletoRepository
{
    private readonly AppDbContext _db;
    public BoletoRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Boleto boleto)
    {
        _db.Boletos.Add(boleto);
        await _db.SaveChangesAsync();
    }

    public Task<Boleto?> GetByIdAsync(Guid id) =>
        _db.Boletos.Include(b => b.Banco).FirstOrDefaultAsync(b => b.Id == id);
}
