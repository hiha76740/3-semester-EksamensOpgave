using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ExhibitionService.Api.Mappers;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using ExhibitionService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;
using VidensVejen.SharedKernelLib.Exceptions;


namespace ExhibitionService.Api.Controllers;

/// <summary>
/// Exposes the HTTP endpoints for exhibition draft in ExhibitionService.
/// </summary>
[Route("v1/exhibitions-drafts")]
[ApiController]
public class ExhibitionDraftController(
    ICreateExhibitionDraftHandler create,
    IUpdateExhibitionDraftHandler update,
    IDeleteExhibitionDraftHandler delete,
    IExhibitionDraftQueries queries
    ) : ControllerBase
{

    /// <summary>
    /// Retrieves the requested exhibition drafts.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Exhibitions.Access")]
    [EndpointSummary("Get exhibition drafts")]
    [EndpointDescription("Gets all exhibition drafts")]
    [ProducesResponseType<IReadOnlyList<ExhibitionDraftResponse>>(StatusCodes.Status200OK, "Application/json", Description = "Returns all exhibition drafts")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get all exhibition drafts")]
    public async Task<ActionResult<IReadOnlyList<ExhibitionDraftResponse>>> GetExhibitionDrafts()
    {
        var list = await queries.GetAllExhibitionDrafts();

        var response = new List<ExhibitionDraftResponse>();

        foreach (var dto in list)
        {
            response.Add(dto.AsResponse());
        }

        return Ok(response);
    }

    /// <summary>
    /// Retrieves the requested exhibition draft.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "Exhibitions.Editor")]
    [EndpointSummary("Get a single instance of an exhibition draft")]
    [EndpointDescription("Gets the details of an exhibition draft")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Returns a single exhibition draft")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get the requested exhibition draft")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Exhibition draft was not found")]
    public async Task<ActionResult<ExhibitionDraftResponse>> GetExhibitionDraft(Guid id)
    {
        try
        {
            var dto = await queries.GetExhibitionDraftByIdAsync(id);

            if (dto == null)
                return NotFound("Exhibition draft was not found");

            return Ok(dto.AsResponse());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Creates an empty exhibition draft and returns its identifier.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Exhibition.Edit")]
    [EndpointSummary("Create an exhibition draft")]
    [EndpointDescription("Creates a new instance of ExhibitionDraft")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Exhibition draft created successfully")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to create exhibition draft")]
    public async Task<ActionResult<Guid>> CreateExhibitionDraft()
    {
        try
        {
            var id = await create.HandleAsync();

            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Creates a draft linked to an existing published exhibition.
    /// </summary>
    [HttpPost("from-exhibition/{exhibitionId:guid}")]
    [Authorize(Policy = "Exhibition.Edit")]
    [EndpointSummary("Create an edit draft for a published exhibition")]
    [ProducesResponseType<CreatedExhibitionRevisionResponse>(StatusCodes.Status200OK, Description = "Returns the revision draft identifier and row version")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to create edit draft")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Original exhibition not found")]
    public async Task<ActionResult<CreatedExhibitionRevisionResponse>> CreateRevision(
        [Required][Description("A unique identifier for a exhibition")] Guid exhibitionId,
        [Required][Description("Object used to create a revision for a  exhibition")] UpdateExhibitionDraftRequest request)
    {
        try
        {
            var dto = await create.CreateRevisionAsync(request.AsUpdateDraftCommand(exhibitionId));

            var response = new CreatedExhibitionRevisionResponse(dto.Id, dto.RowVersion);

            return Ok(response);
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
    /// Updates the exhibition draft.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "Exhibition.Edit")]
    [EndpointSummary("Update exhibition draft")]
    [EndpointDescription("Saves the exhibition draft. Every field may be empty until the draft is published")]
    [ProducesResponseType<ActionResult<UpdateExhibitionDraftResponse>>(StatusCodes.Status200OK, "application/json", Description = "Returns the saved draft row version")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to save the Exhibition draft")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Exhibition draft not found")]
    public async Task<ActionResult> UpdateExhibitionDraft(
    [Required][Description("A unique identifier for an exhibition draft")] Guid id,
    [Required][Description("Object used to save as exhibition draft")] UpdateExhibitionDraftRequest request)
    {
        try
        {
            var rowVersion = await update.HandleAsync(request.AsUpdateDraftCommand(id));

            var response = new UpdateExhibitionDraftResponse(rowVersion);

            return Ok(response);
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
    /// Deletes the exhibition draft.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Exhibition.Edit")]
    [EndpointSummary("Delete an exhibition draft")]
    [EndpointDescription("Delete a single exhibition draft")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Exhibition draft was successfully deleted")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to delete the exhibition draft")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Exhibition draft was not found")]
    public async Task<ActionResult> DeleteExhibitionDraft(
    [Required][Description("A unique identifier for an exhibition draft")] Guid id, DeleteExhibitionDraftRequest request)
    {
        try
        {
            await delete.HandleAsync(request.AsDeleteDraftCommand(id));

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


}
