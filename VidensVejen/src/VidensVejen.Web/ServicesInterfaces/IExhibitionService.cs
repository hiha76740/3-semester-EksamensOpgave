using System.Net;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

namespace VidensVejen.Web.ServicesInterfaces;

/// <summary>
/// 
/// </summary>
public interface IExhibitionService
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task<IReadOnlyList<ExhibitionNameResponse>> GetAllNamesAsync();

    /// <summary>Deletes the specified published exhibition.</summary>
    Task DeletePublishedAsync(Guid exhibitionId, DeleteExhibitionRequest deleteRequest);

    /// <summary>Publishes an exhibition with its theme image.</summary>
    /// <param name="exhibition">The exhibition and its content.</param>
    /// <returns>The status code returned by ExhibitionService.</returns>
    Task<HttpStatusCode> PublishAsync(PublishExhibitionRequest exhibition);

    /// <summary>Gets the published content used to prefill the editor.</summary>
    Task<ExhibitionResponse> GetPublishedAsync(Guid exhibitionId);

    /// <summary>Publishes the edit draft over the original exhibition.</summary>
    Task PublishRevisionAsync(Guid draftId, PublishExhibitionRequest exhibition);
}
