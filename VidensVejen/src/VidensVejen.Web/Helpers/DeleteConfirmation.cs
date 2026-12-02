using Radzen;

namespace VidensVejen.Web.Helpers;

/// <summary>
/// Represents the delete confirmation.
/// </summary>
internal static class DeleteConfirmation
{
    /// <summary>
    /// Performs the confirm operation.
    /// </summary>
    internal static async Task<bool> ConfirmAsync(DialogService dialog, string message, string title)
    {
        return await dialog.Confirm(message, title,
            new ConfirmOptions { OkButtonText = "Slet", CancelButtonText = "Annullér" }) == true;
    }
}
