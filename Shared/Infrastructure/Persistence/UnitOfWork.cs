using AmericanAirlines.FleetManagement.u20221b756.Infrastructure.Persistence;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AmericanAirlines.FleetManagement.u20221b756.Shared.Infrastructure.Persistence;

/// <summary>EF Core unit of work implementation with nested operations joining the current transaction.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class UnitOfWork(FleetManagementDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is not null)
        {
            return await operation(cancellationToken);
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    /// <summary>Persists all pending changes in the current transaction.</summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
