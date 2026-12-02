namespace ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;

/// <summary>
/// Carries exhibition name data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for exhibition name.
/// </param>
/// <param name="Name">
/// The name in Danish.
/// </param>
/// <param name="RowVersion">
/// The version of the published exhibition.
/// </param>
public record ExhibitionNameDto(Guid Id, string Name, byte[] RowVersion);
