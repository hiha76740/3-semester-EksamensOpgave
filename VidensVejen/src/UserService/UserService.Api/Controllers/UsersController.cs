using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Mappers;
using UserService.FacadeLib.Commands.Interfaces;
using UserService.FacadeLib.Queries.Interfaces;
using VidensVejen.BuildingBlocksLib.Helpers;
using VidensVejen.ContractsLib.Requests.UserService;
using VidensVejen.ContractsLib.Responses.UserService;
using VidensVejen.SharedKernelLib.Exceptions;

namespace UserService.Api.Controllers;

/// <summary>
/// Exposes the HTTP endpoints for users in UserService.
/// </summary>
[Route("/v1/users")]
[ApiController]
public class UsersController(
    IUpdateUserHandler updateUser,
    IUserQueries queries

    ) : ControllerBase
{
    /// <summary>
    /// Retrieves all users for the request.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Users.List")]
    [EndpointSummary("Get all users")]
    [EndpointDescription("Gets the details of all instances of user")]
    [ProducesResponseType<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK, "Application/json", Description = "Returns a list of all users")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get all users")]
    public async Task<ActionResult<UserResponse>> GetAllUser()
    {
        try
        {
            var list = await queries.GetAllUsersAsync();

            var response = new List<UserResponse>();

            foreach (var item in list)
            {
                response.Add(item.AsResponse());
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    /// <summary>
    /// Retrieves the requested user.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [EndpointSummary("Get a user")]
    [EndpointDescription("Gets the details of a single instance of a user")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK, "Application/json", Description = "Returns a single user")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to get the requested user")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "User needs to be logged in")]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User do not have correct permissions")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "User was not found")]
    public async Task<ActionResult<UserResponse>> GetUser(
        [Required][Description("A unique identifier for a user")] Guid id)
    {
        try
        {
            var user = HttpContext.User;
            var userId = UserHelper.GetCurrentUserId(user);

            if (userId == null)
            {
                return Unauthorized();
            }

            if (userId.Value != id &&
                UserHelper.IsValidPermission(user, "User.Read") == false &&
                UserHelper.IsValidPermission(user, "User.Edit") == false)
            {
                return Forbid();
            }

            var dto = await queries.GetUserByIdAsync(id);

            if (dto == null)
                return NotFound("User not found");

            return Ok(dto.AsResponse());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates the user profile.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    [EndpointSummary("Update a user")]
    [EndpointDescription("Updates the details of a single instance of a user")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK, "Application/json", Description = "Returns the updated user")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Error while trying to update the requested user")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "User needs to be logged in")]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User do not have correct permissions")]

    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "User was not found")]
    public async Task<ActionResult<UserResponse>> UpdateUser(
        [Required][Description("A unique identifier for a user")] Guid id,
        [Required][Description("Object used to update a user")] UpdateUserRequest request)
    {
        try
        {
            var userId = UserHelper.GetCurrentUserId(HttpContext.User);

            if (userId == null)
                return Unauthorized("Incorrect permission");

            if (userId != id &&
                UserHelper.IsValidPermission(HttpContext.User, "User.Edit") == false)
            {
                return Forbid();
            }

            var dto = await updateUser.HandleAsync(request.AsUpdateCommand(id));

            return Ok(dto.AsResponse());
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
