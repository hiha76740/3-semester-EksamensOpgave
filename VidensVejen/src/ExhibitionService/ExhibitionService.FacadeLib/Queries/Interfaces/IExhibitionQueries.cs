using ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;

namespace ExhibitionService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for exhibition.
/// </summary>
public interface IExhibitionQueries
{
    /// <summary>
    /// Retrieves the requested exhibition by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get exhibition by id.
    /// </param>
    /// <returns>
    /// The resulting exhibition, or null if no result is available.
    /// </returns>
    Task<ExhibitionDto?> GetExhibitionByIdAsync(Guid id);

    /// <summary>
    /// Retrieves all exhibition names for the request.
    /// </summary>
    /// <returns>
    /// The matching exhibition name entries.
    /// </returns>
    Task<IReadOnlyList<ExhibitionNameDto>> GetAllExhibitionNamesAsync();

    /// <summary>
    /// Checks whether the image is referenced by an exhibition.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for check if image in use.
    /// </param>
    /// <returns>
    /// True if the image is referenced by an exhibition; otherwise, false.
    /// </returns>
    Task<bool> CheckIfImageInUseAsync(Guid id);

    /// <summary>
    /// Checks whether the quiz is referenced by an exhibition.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for check if quiz in use.
    /// </param>
    /// <returns>
    /// True if the quiz is referenced by an exhibition; otherwise, false.
    /// </returns>
    Task<bool> CheckIfQuizInUseAsync(Guid id);
}
