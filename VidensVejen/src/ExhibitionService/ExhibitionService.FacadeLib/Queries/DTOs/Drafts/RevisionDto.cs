namespace ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="RowVersion"></param>
public record RevisionDto(
    Guid Id,
    byte[] RowVersion
    );
