using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ImageService.Api.Mappers;
using ImageService.FacadeLib.Commands.DTOs;
using ImageService.FacadeLib.Commands.Interfaces;
using ImageService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VidensVejen.ContractsLib.Requests.ImageService;
using VidensVejen.ContractsLib.Responses.ImageService;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ImageService.Api.Controllers;

/// <summary>
/// Exposes the HTTP endpoints for images in ImageService.
/// </summary>
[Route("/v1/images")]
[ApiController]
public class ImagesController(
    IUploadImageHandler upload,
    IDeleteImageHandler delete,
    IImageQueries queries,
    IConfiguration appsettings
    ) : ControllerBase
{
    /// <summary>
    /// Returns the public URL for the requested image.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [EndpointSummary("Get url for image")]
    [EndpointDescription("Gets the url for the requested image")]
    [ProducesResponseType<ImageUrlResponse>(StatusCodes.Status200OK, "Application/json", Description = "Returns the url for the requested image")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get the url for requested image")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Image was not found")]
    public async Task<ActionResult<ImageUrlResponse>> GetImageUrl(
        [Required][Description("The id of the image you want to get url for")] Guid id)
    {
        try
        {
            var dto = await queries.GetImageUrlComponentsById(id);

            if (dto == null)
                return NotFound($"Image with id {id} was not found");

            var baseUrl = appsettings["ImageBaseUrl"];

            var url = baseUrl == null ? $"/images/themes/{dto.StorageKey}{dto.Extension}" : $"{baseUrl}/images/themes/{dto.StorageKey}{dto.Extension}";

            var response = new ImageUrlResponse(url);

            return Ok(response);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes the image.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Image.Delete")]
    [EndpointSummary("Delete a image")]
    [EndpointDescription("Deletes the requested image")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Deletion of requested image completed successfully")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to delete the requested image")]
    [ProducesResponseType(StatusCodes.Status409Conflict, Description = "The image changed after it was loaded")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Image was not found")]
    public async Task<ActionResult> DeleteImage(
        [Required][Description("The id of the image you want to get url for")] Guid id,
        [Required][Description("The object used to delete a image")] DeleteImageRequest request)
    {
        try
        {
            await delete.HandleAsync(request.AsDeleteCommand(id));

            return NoContent();

        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ConcurrencyConflictException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Stores the uploaded image and returns its identifier.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Exhibition.Edit")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [EndpointSummary("Upload and save a image")]
    [EndpointDescription("Uploads and saves a single image")]
    [ProducesResponseType<ImageIdResponse>(StatusCodes.Status200OK, "Application/json", Description = "Returns the id of the image")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to upload and save the image")]
    public async Task<ActionResult<ImageIdResponse>> UploadImage(
        [Required][FromForm][Description("The image you want to upload and save")] IFormFile imageFile,
        CancellationToken cancellationToken)
    {
        try
        {
            const long MaxFileSize = 5 * 1024 * 1024;

            if (imageFile.Length == 0)
                return BadRequest("Please choose a image file");

            if (imageFile.Length > MaxFileSize)
                return BadRequest($"Size limit of image is 5 MB.");

            var extension = Path.GetExtension(imageFile.FileName)
                .ToLowerInvariant();

            using var stream = imageFile.OpenReadStream();

            var uploadImageCommand = new UploadImageCommand(stream, extension);

            var id = await upload.HandleAsync(uploadImageCommand, cancellationToken);

            var response = new ImageIdResponse(id);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Checks whether the quiz is referenced by an exhibition.
    /// </summary>
    [HttpGet("exists")]
    [AllowAnonymous]
    [EndpointSummary("Check image exists")]
    [EndpointDescription("Checks if the requested image exists")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK, "application/json", Description = "Returns true if image exists")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while checking requested image")]
    public async Task<ActionResult<bool>> CheckIfExists(
        [Required][Description("Unique identifier for the image")] Guid id)
    {
        try
        {
            var exists = await queries.CheckIfExistsAsync(id);

            return Ok(exists);
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Retrieves the requested images.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Images.Access")]
    [EndpointSummary("Get all images")]
    [EndpointDescription("Gets all instances of a image")]
    [ProducesResponseType<IReadOnlyList<ImageResponse>>(StatusCodes.Status200OK, "Application/json", Description = "Returns a list of all images")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get all images")]
    public async Task<ActionResult<IReadOnlyList<ImageResponse>>> GetAll()
    {
        try
        {
            var list = await queries.GetAllAsync();

            var repsonse = new List<ImageResponse>();

            foreach (var dto in list)
            {
                var baseUrl = appsettings["ImageBaseUrl"];

                var url = baseUrl == null ? $"/images/themes/{dto.StorageKey}{dto.Extension}" : $"{baseUrl}/images/themes/{dto.StorageKey}{dto.Extension}";

                repsonse.Add(dto.AsResponse(url));
            }

            return Ok(repsonse);
        }
        catch (Exception)
        {

            throw;
        }
    }


}
