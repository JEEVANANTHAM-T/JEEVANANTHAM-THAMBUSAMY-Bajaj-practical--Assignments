using Asp.Versioning;
using Bajaj.corporate.Events.Application.Models;
using Bajaj.corporate.Events.Application.Service;
using Bajaj.corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.corporate.Events.Api.Controllers.V1;

[ApiController, ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
public class UsersController(
    UsersService service,
    PaginationSortingService<User> paging) : ControllerBase
{
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var users = (await service.GetAllUsersAsync())
            .Select(x => new UserResponse(
                x.UserId,
                x.UserName,
                x.RoleId))
            .ToList();

        if (users.Count > 0)
            return Ok(users);

        return NoContent();
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] PaginationRequest request)
    {
        try
        {
            var result = await paging.GetPagedAsync(request);

            return Ok(new
            {
                result.PageNumber,
                result.PageSize,
                result.TotalRecords,
                result.TotalPages,
                result.HasPreviousPage,
                result.HasNextPage,

                Items = result.Items.Select(x =>
                    new UserResponse(
                        x.UserId,
                        x.UserName,
                        x.RoleId))
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Get(int id)
    {
        var user = await service.GetUserDetailsAsync(id);

        if (user == null)
            return NotFound(new { Message = "User Not Found!" });

        return Ok(new UserResponse(
            user.UserId,
            user.UserName,
            user.RoleId));
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<IActionResult> Post(CreateUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = new User
        {
            UserName = request.UserName,
            Password = request.Password,
            RoleId = request.RoleId
        };

        int result = await service.RegisterUserAsync(user);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = user.UserId },
                new UserResponse(
                    user.UserId,
                    user.UserName,
                    user.RoleId));
        }

        return BadRequest(new { Message = "User Registration Failed!" });
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(
        int id,
        UpdateUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await service.GetUserDetailsAsync(id);

        if (existing == null)
            return NotFound(new { Message = "User Not Found!" });

        existing.UserName = request.UserName;
        existing.RoleId = request.RoleId;

        int result = await service.ModifyUserAsync(existing);

        if (result > 0)
            return NoContent();

        return BadRequest(new { Message = "User Update Failed!" });
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await service.GetUserDetailsAsync(id);

        if (existing == null)
            return NotFound(new { Message = "User Not Found!" });

        try
        {
            await service.DeleteUserAsync(existing);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                Message = "Cannot delete this user because it is linked to an employee or another record."
            });
        }
    }
}