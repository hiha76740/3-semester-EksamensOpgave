using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ExhibitionService.Api.Mappers;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using ExhibitionService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.Api.Controllers;

/// <summary>
/// Exposes the HTTP endpoints for exhibitions in ExhibitionService.
/// </summary>
[Route("v1/exhibitions")]
[ApiController]
public class ExhibitionsController(
    IPublishExhibitionHandler publish,
    IDeleteExhibitionHandler delete,
    IExhibitionQueries queries
    ) : ControllerBase
{
    /// <summary>
    /// Retrieves the requested exhibition.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [EndpointSummary("Get a single instance of a exhibition")]
    [EndpointDescription("Gets the details of a exhibition")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Returns a single exhibition")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get the requested exhibition")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Exhibition was not found")]
    public async Task<ActionResult<ExhibitionResponse>> GetExhibition(Guid id)
    {
        try
        {
            var dto = await queries.GetExhibitionByIdAsync(id);

            if (dto == null)
                return NotFound("Exhibition was not found");

            return Ok(dto.AsResponse());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes the exhibition.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a exhibition")]
    [Authorize(Policy = "Exhibition.Delete")]
    [EndpointDescription("Deletes a single instance of the requested exhibition")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Deletion of requested exhibition completed successfully")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to delete the requested exhibition")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Exhibition was not found")]
    public async Task<ActionResult> DeleteExhibition(
        [Required][Description("A unique identifier for a exhibition")] Guid id, DeleteExhibitionRequest request)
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
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Publishes the submitted exhibition content.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Exhibition.Publish")]
    [EndpointSummary("Publish a exhibition")]
    [EndpointDescription("Publishes a instance of exhibition draft")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Exhibition published successfully")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to publish exhibition")]
    public async Task<ActionResult> PublishExhibition(
         [Required][Description("Object used to publish a exhibition")] PublishExhibitionRequest request)
    {
        try
        {
            await publish.HandleAsync(request.AsPublishCommand());

            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Retrieves all exhibition names for the request.
    /// </summary>
    [HttpGet("names")]
    [AllowAnonymous]
    [EndpointSummary("Get all names of exhibitions")]
    [EndpointDescription("Gets the name of all exhibitions")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Returns a list of exhibition names")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get all exhibition names")]
    public async Task<ActionResult<IReadOnlyList<ExhibitionNameResponse>>> GetAllExhibitionNames()
    {
        try
        {
            var list = await queries.GetAllExhibitionNamesAsync();

            var response = new List<ExhibitionNameResponse>();

            foreach (var exhibitionName in list)
            {
                response.Add(exhibitionName.AsNameResponse());
            }

            return response;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Publishes the revision.
    /// </summary>
    [HttpPost("publish-revision/{id:guid}")]
    [Authorize(Policy = "Exhibition.Publish")]
    [EndpointSummary("Publish a revision of an existing exhibition")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Revision published successfully")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to publish the revision")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Revision draft not found")]
    public async Task<ActionResult> PublishRevision(
        [Required][Description("A unique identifier for an exhibition draft")] Guid id,
        [Required][Description("Object used to publish a exhibition")] PublishExhibitionRequest request)
    {
        try
        {
            await publish.PublishRevisionAsync(id, request.AsPublishCommand());
            return Ok();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    /// <summary>
    /// Checks whether the image is referenced by an exhibition.
    /// </summary>
    [HttpGet("image/inuse")]
    [AllowAnonymous]
    [EndpointSummary("Check if image is in use")]
    [EndpointDescription("Checks if the requested image is in use by any exhibition ")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK, "application/json", Description = "Returns true if image is in use")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while checking requested image")]
    public async Task<ActionResult<bool>> CheckIfImageInUse(
        [Required][Description("Unique identifier for a image")] Guid id)
    {
        try
        {
            var inUse = await queries.CheckIfImageInUseAsync(id);

            return Ok(inUse);
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Checks whether the quiz is referenced by an exhibition.
    /// </summary>
    [HttpGet("quiz/inuse")]
    [AllowAnonymous]
    [EndpointSummary("Check if quiz is in use")]
    [EndpointDescription("Checks if the requested quiz is in use by any exhibition ")]
    [ProducesResponseType<bool>(StatusCodes.Status200OK, "application/json", Description = "Returns true if quiz is in use")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while checking requested quiz")]
    public async Task<ActionResult<bool>> CheckIfQuizInUse(
        [Required][Description("Unique identifier for a quiz")] Guid id)
    {
        try
        {
            var inUse = await queries.CheckIfQuizInUseAsync(id);

            return Ok(inUse);
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }
}
