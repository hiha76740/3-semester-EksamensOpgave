namespace ExhibitionService.DomainLib.ValueObjects.ServiceIds;

/// <summary>
/// Represents the strongly typed identifier of an image.
/// </summary>
/// <param name="Value">
/// The underlying value of the image id.
/// </param>
public record ImageId(Guid Value);
