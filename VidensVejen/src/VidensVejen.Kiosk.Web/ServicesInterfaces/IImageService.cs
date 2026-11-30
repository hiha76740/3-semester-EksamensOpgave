namespace VidensVejen.Kiosk.Web.ServicesInterfaces;

internal interface IImageService
{
    Task<string> GetUrlAsync(Guid id);
}
