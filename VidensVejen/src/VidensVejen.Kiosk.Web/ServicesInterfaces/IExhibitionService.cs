using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;
using VidensVejen.Kiosk.Web.Models.Exhibitions;

namespace VidensVejen.Kiosk.Web.ServicesInterfaces;

internal interface IExhibitionService
{
    Task<IReadOnlyList<ExhibitionNameResponse>> GetNamesAsync();

    Task<ExhibitionResponse> GetAsync(Guid id);

    Task<ExhibitionDemoModel> GetDemoAsync();
}
