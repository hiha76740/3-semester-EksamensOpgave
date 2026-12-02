using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using GameService.Api.Mappers.Quizzes;
using GameService.FacadeLib.Commands.Interfaces;
using GameService.FacadeLib.Queries.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.Api.Controllers;

/// <summary>
/// Exposes the HTTP endpoints for quizzes in GameService.
/// </summary>
[Route("/v1/games/quizzes")]
[ApiController]
public class QuizzesController(
    IPublishQuizHandler publish,
    IDeleteQuizHandler delete,
    IQuizQueries queries
    ) : ControllerBase
{
    /// <summary>
    /// Publishes the quiz from the submitted draft content.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Game.Publish")]
    [EndpointSummary("Publish a quiz.")]
    [EndpointDescription("Publish a quiz from the request and deletes the quiz draft in the same transaction.")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Quiz published successfully.")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to publish the quiz")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Quiz draft was not found.")]
    public async Task<ActionResult> PublishQuiz(
        [Required][FromQuery][Description("A unique identifier for the quiz draft")] Guid quizDraftId,
        [Required][Description("Object used to publish a quiz")] PublishQuizRequest request)
    {
        try
        {
            var id = await publish.HandleAsync(request.AsPublishCommand(quizDraftId));

            var response = new QuizIdResponse(id);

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
    /// Retrieves the requested quiz.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [EndpointSummary("Get a quiz")]
    [EndpointDescription("Gets a single instance of quiz")]
    [ProducesResponseType<QuizResponse>(StatusCodes.Status200OK, "Application/json", Description = "Returns a single instance of the requested quiz")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get the requested quiz")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Quiz was not found")]
    public async Task<ActionResult<QuizResponse>> GetQuiz(
        [Required][Description("A unique identifier for a quiz")] Guid id)
    {
        try
        {
            var dto = await queries.GetQuizByIdAsync(id);

            if (dto == null)
                return NotFound("Quiz was not found");

            return Ok(dto.AsResponse());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Retrieves the requested quizzes.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [EndpointSummary("Get quizzes for an exhibition")]
    [EndpointDescription("Gets all quizzes for an exhibition. Every quiz can be played, drafts are not included")]
    [ProducesResponseType<List<QuizResponse>>(StatusCodes.Status200OK, "Application/json", Description = "Returns the quizzes for the exhibition")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get the quizzes")]
    public async Task<ActionResult<List<QuizResponse>>> GetQuizzes(
        [Required][Description("A unique identifier for the exhibition")] Guid exhibitionId)
    {
        try
        {
            var list = await queries.GetQuizzesByExhibitionAsync(exhibitionId);

            var response = new List<QuizResponse>();

            foreach (var dto in list)
            {
                response.Add(dto.AsResponse());
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Retrieves all published quizzes for the request.
    /// </summary>
    [HttpGet("admin")]
    [Authorize(Policy = "Games.Access")]
    [EndpointSummary("Get quizzes")]
    [EndpointDescription("Gets all instances of published quizzes.")]
    [ProducesResponseType<List<QuizResponse>>(StatusCodes.Status200OK, "Application/json", Description = "Returns all published quizzes")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get all quizzes")]
    public async Task<ActionResult<List<QuizResponse>>> GetAllPublishedQuizzes()
    {
        try
        {
            var list = await queries.GetAllPublishedQuizzes();

            var response = new List<QuizResponse>();

            foreach (var dto in list)
            {
                response.Add(dto.AsResponse());
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes the quiz.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Game.Delete")]
    [EndpointSummary("Delete a quiz")]
    [EndpointDescription("Deletes a single instance of a quiz")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Quiz was deleted successfully")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to delete the requested quiz")]
    public async Task<ActionResult> DeleteQuiz(
        [Required][Description("A unique identifier for a quiz")] Guid id,
        [Required][Description("The object used to delete a quiz draft")] DeleteQuizRequest request)
    {
        try
        {
            await delete.HandleAsync(request.AsDeleteCommand(id));

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
