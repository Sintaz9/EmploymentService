using EmploymentService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmploymentService.Data;

public class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public UnitOfWorkFactory(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public IUnitOfWork Create() => new UnitOfWork(_contextFactory.CreateDbContext());
}
