namespace AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Repositories;

/// <summary>Executes related persistence operations as one atomic unit.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public interface IUnitOfWork
{
    /// <summary>Runs an operation in a database transaction, joining an existing transaction when present.</summary>
    /// <typeparam name="T">The operation result type.</typeparam>
    /// <param name="operation">The persistence operation to execute.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The result produced by the operation.</returns>
    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken);

    /// <summary>Persists all pending changes in the current transaction.</summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
