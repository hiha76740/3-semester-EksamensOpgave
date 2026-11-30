using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

namespace VidensVejen.Kiosk.Web.ServicesInterfaces;

internal interface IExhibitionService
{
    Task<IReadOnlyList<ExhibitionNameResponse>> GetNamesAsync();

    Task<ExhibitionResponse> GetAsync(Guid id);
}
