namespace ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// Represents revision dto.
/// </summary>
/// <param name="Id">
/// The identifier of the associated .
/// </param>
/// <param name="RowVersion">
/// The stored version used for optimistic concurrency, represented as Base64 in JSON.
/// </param>
public record RevisionDto(
    Guid Id,
    byte[] RowVersion
    );
