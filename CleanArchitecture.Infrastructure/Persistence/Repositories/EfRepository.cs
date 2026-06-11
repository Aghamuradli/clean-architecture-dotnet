using System.Linq.Expressions;
using CleanArchitecture.Application.Abstractions.Repositories;
using CleanArchitecture.Domain.Common.Entities;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories;

public class EfRepository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
    where TEntity : BaseEntity<TPrimaryKey>
{
    private readonly ApplicationDbContext _dbContext;

    private DbSet<TEntity> Table => _dbContext.Set<TEntity>();

    public EfRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IQueryable<TEntity> GetAll()
    {
        return Table.AsQueryable();
    }

    public IQueryable<TEntity> GetAllIncluding(
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return ApplyIncludes(GetAll(), includeProperties);
    }

    public Task<List<TEntity>> GetAllListAsync(
        CancellationToken cancellationToken = default)
    {
        return GetAll().ToListAsync(cancellationToken);
    }

    public Task<List<TEntity>> GetAllListIncludingAsync(
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return GetAllIncluding(includeProperties).ToListAsync(cancellationToken);
    }

    public Task<TEntity?> GetFirstAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default)
    {
        return GetAll()
            .FirstOrDefaultAsync(CreateEqualityExpressionForId(id), cancellationToken);
    }

    public Task<TEntity?> GetFirstIncludingAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return GetAllIncluding(includeProperties)
            .FirstOrDefaultAsync(CreateEqualityExpressionForId(id), cancellationToken);
    }

    public Task<TEntity?> GetFirstAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return GetAll().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public Task<TEntity?> GetFirstIncludingAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return GetAllIncluding(includeProperties)
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public Task<TEntity?> GetSingleAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default)
    {
        return GetAll()
            .SingleOrDefaultAsync(CreateEqualityExpressionForId(id), cancellationToken);
    }

    public Task<TEntity?> GetSingleAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return GetAll().SingleOrDefaultAsync(predicate, cancellationToken);
    }

    public Task<TEntity?> GetSingleIncludingAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return GetAllIncluding(includeProperties)
            .SingleOrDefaultAsync(CreateEqualityExpressionForId(id), cancellationToken);
    }

    public Task<TEntity?> GetSingleIncludingAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return GetAllIncluding(includeProperties)
            .SingleOrDefaultAsync(predicate, cancellationToken);
    }

    public Task<bool> AllAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return Table.AllAsync(predicate, cancellationToken);
    }

    public ValueTask<TEntity?> FindAsync(TPrimaryKey id)
    {
        return Table.FindAsync(id);
    }

    public IQueryable<TEntity> FindBy(
        Expression<Func<TEntity, bool>> predicate)
    {
        return GetAll().Where(predicate);
    }

    public IQueryable<TEntity> FindByIncluding(
        Expression<Func<TEntity, bool>> predicate,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return GetAllIncluding(includeProperties).Where(predicate);
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return Table.AnyAsync(predicate, cancellationToken);
    }

    public Task<int> CountAsync(
        CancellationToken cancellationToken = default)
    {
        return Table.CountAsync(cancellationToken);
    }

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return Table.CountAsync(predicate, cancellationToken);
    }

    public Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        return Table.AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(TEntity entity)
    {
        Table.Update(entity);
    }

    public void Delete(TEntity entity)
    {
        Table.Remove(entity);
    }

    public async Task DeleteWhereAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var entities = await Table
            .Where(predicate)
            .ToListAsync(cancellationToken);

        Table.RemoveRange(entities);
    }

    private static IQueryable<TEntity> ApplyIncludes(
        IQueryable<TEntity> query,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        return includeProperties.Aggregate(
            query,
            (current, includeProperty) => current.Include(includeProperty));
    }

    private static Expression<Func<TEntity, bool>> CreateEqualityExpressionForId(TPrimaryKey id)
    {
        var parameter = Expression.Parameter(typeof(TEntity), "entity");

        var property = Expression.PropertyOrField(parameter, nameof(BaseEntity<TPrimaryKey>.Id));

        var value = Expression.Constant(id, typeof(TPrimaryKey));

        var body = Expression.Equal(property, value);

        return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
    }
}