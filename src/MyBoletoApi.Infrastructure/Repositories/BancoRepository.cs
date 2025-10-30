using Microsoft.EntityFrameworkCore;
using MyBoletoApi.Domain.Entities;
using MyBoletoApi.Domain.Repositories.Interfaces;
using MyBoletoApi.Infrastructure.Data;

namespace MyBoletoApi.Infrastructure.Repositories;

public class BancoRepository : IBancoRepository
{
    private readonly AppDbContext _db;
    public BancoRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Banco banco)
    {
        _db.Bancos.Add(banco);
        await _db.SaveChangesAsync();
    }

    public Task<List<Banco>> GetAllAsync() => _db.Bancos.AsNoTracking().ToListAsync();

    public Task<Banco?> GetByCodigoAsync(string codigoBanco) =>
        _db.Bancos.AsNoTracking().FirstOrDefaultAsync(b => b.CodigoBanco == codigoBanco);

    public Task<Banco?> GetByIdAsync(Guid id) =>
        _db.Bancos.FirstOrDefaultAsync(b => b.Id == id);
}
