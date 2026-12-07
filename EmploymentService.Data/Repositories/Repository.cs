using System.Linq.Expressions;
using EmploymentService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmploymentService.Data.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> Set;

    public Repository(AppDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public ValueTask<T?> GetByIdAsync(object id) => Set.FindAsync(id);

    public async Task<IReadOnlyList<T>> GetAllAsync() => await Set.ToListAsync();

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        await Set.Where(predicate).ToListAsync();

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => Set.AnyAsync(predicate);

    public Task<int> CountAsync(Expression<Func<T, bool>> predicate) => Set.CountAsync(predicate);

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);
}
