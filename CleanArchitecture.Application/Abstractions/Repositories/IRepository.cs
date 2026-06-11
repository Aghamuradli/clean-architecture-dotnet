using System.Linq.Expressions;
using CleanArchitecture.Domain.Common.Entities;

namespace CleanArchitecture.Application.Abstractions.Repositories;
public interface IRepository<TEntity, in TPrimaryKey>
    where TEntity : BaseEntity<TPrimaryKey>
{
    IQueryable<TEntity> GetAll();

    IQueryable<TEntity> GetAllIncluding(
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<List<TEntity>> GetAllListAsync(
        CancellationToken cancellationToken = default);

    Task<List<TEntity>> GetAllListIncludingAsync(
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<TEntity?> GetFirstAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetFirstIncludingAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<TEntity?> GetFirstAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetFirstIncludingAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<TEntity?> GetSingleAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetSingleAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetSingleIncludingAsync(
        TPrimaryKey id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<TEntity?> GetSingleIncludingAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<bool> AllAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    ValueTask<TEntity?> FindAsync(
        TPrimaryKey id);

    IQueryable<TEntity> FindBy(
        Expression<Func<TEntity, bool>> predicate);

    IQueryable<TEntity> FindByIncluding(
        Expression<Func<TEntity, bool>> predicate,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Delete(TEntity entity);

    Task DeleteWhereAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);
}