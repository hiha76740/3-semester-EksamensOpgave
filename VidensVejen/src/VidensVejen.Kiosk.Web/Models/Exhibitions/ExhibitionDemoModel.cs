using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace VidensVejen.Kiosk.Web.Models.Exhibitions;

internal sealed record ExhibitionDemoModel(ExhibitionResponse Exhibition, QuizResponse Quiz);
