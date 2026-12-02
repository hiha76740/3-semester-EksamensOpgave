using ExhibitionService.ApplicationLib.Helpers;
using ExhibitionService.ApplicationLib.Repositories;
using ExhibitionService.DomainLib.ValueObjects.Drafts;
using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.ApplicationLib.Handlers;

/// <summary>
/// Updates the exhibition draft.
/// </summary>
/// <param name="exhibitionDraftRepo">
/// The repository used to retrieve and persist exhibition draft data.
/// </param>
/// <param name="logger">
/// The logger used to record activity and failures.
/// </param>
public class UpdateExhibitionDraftHandler(
    IExhibitionDraftRepository exhibitionDraftRepo,
    ILogger<UpdateExhibitionDraftHandler> logger) : IUpdateExhibitionDraftHandler
{
    async Task<byte[]> IUpdateExhibitionDraftHandler.HandleAsync(UpdateExhibitionDraftCommand command)
    {
        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Beginning to update exhibition draft {Id}", command.Id);

            var id = new ExhibitionDraftId(command.Id);

            var exhibitionDraft = await exhibitionDraftRepo.GetExhibitionDraftByIdAsync(id)
                ?? throw new NotFoundException("Exhibition draft not found");

            HandlerHelper.Apply(exhibitionDraft, command);

            exhibitionDraftRepo.SetOriginalRowVersion(exhibitionDraft, command.RowVersion);

            await exhibitionDraftRepo.SaveAsync();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Exhibition draft {Id} successfully updated ", exhibitionDraft.Id.Value);
            return exhibitionDraft.RowVersion;
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError("Error {ErrorMessage}", ex.Message);

                if (ex.InnerException != null)
                    logger.LogError("InnerException Error {Error}", ex.InnerException.Message);
            }

            throw;
        }
    }
}
