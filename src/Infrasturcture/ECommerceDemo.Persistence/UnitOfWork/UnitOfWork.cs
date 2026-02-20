using ECommerceDemo.Application.Abstraction.UnitOfWork;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly EcommerceDemoDbContext _context;

    public UnitOfWork(EcommerceDemoDbContext context)
    {
        _context = context;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
