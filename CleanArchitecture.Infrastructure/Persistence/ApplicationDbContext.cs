using System.Linq.Expressions;
using CleanArchitecture.Application.Abstractions.Auth;
using CleanArchitecture.Application.Abstractions.Services;
using CleanArchitecture.Domain.Common.Entities;
using CleanArchitecture.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    private readonly IDateTimeService _dateTimeService;
    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDateTimeService dateTimeService,
        ICurrentUserService currentUserService)
        : base(options)
    {
        _dateTimeService = dateTimeService;
        _currentUserService = currentUserService;
    }

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        ApplySoftDeleteQueryFilters(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInformation()
    {
        foreach (var entry in ChangeTracker.Entries<IAudited>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    SetCreationAuditProperties(entry.Entity);
                    break;

                case EntityState.Modified:
                    SetModificationAuditProperties(entry.Entity);
                    break;

                case EntityState.Deleted:
                    ApplySoftDelete(entry);
                    break;
            }
        }
    }

    private void SetCreationAuditProperties(object entity)
    {
        if (entity is IHasCreationTime creationTimeEntity)
            creationTimeEntity.CreatedDate = _dateTimeService.Now;

        if (entity is ICreationAudited creationAuditedEntity)
            creationAuditedEntity.CreatedUserId = _currentUserService.UserId ?? 0;
    }

    private void SetModificationAuditProperties(object entity)
    {
        if (entity is IHasModificationTime modificationTimeEntity)
            modificationTimeEntity.LastModifiedDate = _dateTimeService.Now;

        if (entity is IModificationAudited modificationAuditedEntity)
            modificationAuditedEntity.LastModifiedUserId = _currentUserService.UserId;
    }

    private void ApplySoftDelete(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        if (entry.Entity is not ISoftDelete softDeleteEntity)
            return;

        entry.State = EntityState.Modified;

        softDeleteEntity.IsDeleted = true;

        if (entry.Entity is IHasDeletionTime deletionTimeEntity)
            deletionTimeEntity.DeletedDate = _dateTimeService.Now;

        if (entry.Entity is IDeletionAudited deletionAuditedEntity)
            deletionAuditedEntity.DeletedUserId = _currentUserService.UserId;
    }

    private static void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var property = Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
            var condition = Expression.Equal(property, Expression.Constant(false));
            var lambda = Expression.Lambda(condition, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }
}