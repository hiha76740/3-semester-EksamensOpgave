using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;

namespace ExhibitionService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for exhibition.
/// </summary>
public interface IExhibitionRepository
{
    /// <summary>
    /// Adds the exhibition to the store.
    /// </summary>
    /// <param name="exhibition">
    /// The exhibition used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(Exhibition exhibition);

    /// <summary>
    /// Retrieves the requested exhibition by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get exhibition by id.
    /// </param>
    /// <returns>
    /// The resulting exhibition, or null if no result is available.
    /// </returns>
    Task<Exhibition?> GetExhibitionById(ExhibitionId id);

    /// <summary>
    /// Removes the exhibition from the store.
    /// </summary>
    /// <param name="exhibition">
    /// The exhibition used by the operation.
    /// </param>
    void Delete(Exhibition exhibition);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();

    /// <summary>
    /// Sets the expected version used to detect concurrent updates.
    /// </summary>
    /// <param name="exhibition">
    /// The exhibition used by the operation.
    /// </param>
    /// <param name="originalRowVersion">
    /// The version originally read by the caller, used for the concurrency check.
    /// </param>
    void SetOriginalRowVersion(Exhibition exhibition, byte[] originalRowVersion);


}
