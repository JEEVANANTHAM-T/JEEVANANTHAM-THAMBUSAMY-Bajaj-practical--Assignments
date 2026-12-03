using Asp.Versioning;
using Bajaj.corporate.Events.Application.Models;
using Bajaj.corporate.Events.Application.Service;
using Bajaj.corporate.Events.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.corporate.Events.Api.Controllers.V1;

[ApiController, ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
//[Authorize("admin")]
//[EnableCors(policyName:"BajajPolicy")]


public class RolesController(
    RolesService service,
    PaginationSortingService<Role> paging) : ControllerBase
{
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = (await service.GetAllRolesAsync()).ToList();

        if (items.Count > 0)
            return Ok(items);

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
            return Ok(await paging.GetPagedAsync(request));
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
        var item = await service.GetRoleDetailsAsync(id);

        if (item != null)
            return Ok(item);

        return NotFound(new { Message = "Role Not Found!" });
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<IActionResult> Post(Role role)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result = await service.RegisterRoleAsync(role);

        if (result > 0)
            return CreatedAtAction(nameof(Get),
                new { id = role.RoleId }, role);

        return BadRequest(new { Message = "Role Registration Failed!" });
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Role role)
    {
        if (id != role.RoleId)
            return BadRequest(new { Message = "Route ID and entity ID do not match!" });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await service.GetRoleDetailsAsync(id);

        if (existing == null)
            return NotFound(new { Message = "Role Not Found!" });

        int result = await service.ModifyRoleAsync(role);

        if (result > 0)
            return NoContent();

        return BadRequest(new { Message = "Role Update Failed!" });
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await service.GetRoleDetailsAsync(id);

        if (existing == null)
            return NotFound(new { Message = "Role Not Found!" });

        int result = await service.DeleteRoleAsync(existing);

        if (result > 0)
            return NoContent();

        return BadRequest(new { Message = "Role Delete Failed!" });
    }
}