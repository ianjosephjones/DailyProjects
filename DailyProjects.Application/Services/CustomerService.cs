using DailyProjects.Application.DTOs;
using DailyProjects.Domain.Entities;
using DailyProjects.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace DailyProjects.Application.Services;

public class CustomerService(AppDbContext db) : ICustomerService
{
    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Customers
            .AsNoTracking()
            .Select(c => new CustomerDto(c.Id, c.Name, c.Email, c.IsActive))
            .ToListAsync(ct);
    }

    public async Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var c = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return c is null ? null : new CustomerDto(c.Id, c.Name, c.Email, c.IsActive);
    }

    public async Task<CustomerDto> CreateAsync(CustomerDto dto, CancellationToken ct = default)
    {
        var entity = new Customer { Name = dto.Name, Email = dto.Email, IsActive = dto.IsActive };
        db.Customers.Add(entity);
        await db.SaveChangesAsync(ct);
        return new CustomerDto(entity.Id, entity.Name, entity.Email, entity.IsActive);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await db.Customers.FindAsync([id], ct);
        if (entity is null) return false;
        db.Customers.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
