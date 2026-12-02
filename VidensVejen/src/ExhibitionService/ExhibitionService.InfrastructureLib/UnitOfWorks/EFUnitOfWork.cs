using System.Data;
using ExhibitionService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using VidensVejen.BuildingBlocksLib.UnitOfWork;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.InfrastructureLib.UnitOfWorks;

/// <summary>
/// Coordinates transactions and saves changes through Entity Framework Core.
/// </summary>
/// <param name="db">
/// The database context used to query and persist entities.
/// </param>
public class EFUnitOfWork(ExhibitionDbContext db) : IUnitOfWork
{
    private IDbContextTransaction _transaction = null!;

    void IUnitOfWork.BeginTransaction(IsolationLevel isolationLevel)
    {
        if (db.Database.CurrentTransaction != null)
            throw new InvalidOperationException("Transaction could not start");

        _transaction = db.Database.BeginTransaction(isolationLevel);
    }

    void IUnitOfWork.Commit()
    {
        _transaction.Commit();
        _transaction.Dispose();
    }

    void IUnitOfWork.Rollback()
    {
        _transaction.Rollback();
        _transaction.Dispose();
    }

    async Task IUnitOfWork.SaveChangesAsync()
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException("The data was changed or deleted by another request", ex);
        }
    }
}
