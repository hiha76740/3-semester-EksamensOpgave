using System.Data;

namespace VidensVejen.BuildingBlocksLib.UnitOfWork;

/// <summary>
/// Defines the transaction and save operations used by application handlers.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    void Commit();
    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    void Rollback();
    /// <summary>
    /// Starts a transaction for the current unit of work.
    /// </summary>
    /// <param name="isolationLevel">
    /// The isolation level used by the operation.
    /// </param>
    void BeginTransaction(IsolationLevel isolationLevel);

    /// <summary>
    /// Persists pending changes tracked by the database context.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveChangesAsync();
}
