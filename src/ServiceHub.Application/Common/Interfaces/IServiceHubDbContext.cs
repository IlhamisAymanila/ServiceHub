using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Application.Common.Interfaces;

/// <summary>
/// Abstraction over ServiceHubDbContext to allow the Application layer
/// to depend on an interface rather than the Infrastructure implementation.
/// </summary>
public interface IServiceHubDbContext
{
    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}