using Asp.Versioning;
using Bajaj.corporate.Events.Application.Models;
using Bajaj.corporate.Events.Application.Service;
using Bajaj.corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.corporate.Events.Api.Controllers.V1;

[ApiController, ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
public class EventSessionsController(
    EventSessionsService service,
    PaginationSortingService<EventSession> paging) : ControllerBase
{
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = (await service.GetAllEventSessionsAsync()).ToList();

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
        var item = await service.GetEventSessionDetailsAsync(id);

        if (item != null)
            return Ok(item);

        return NotFound(new { Message = "Event Session Not Found!" });
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<IActionResult> Post(EventSession entity)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (entity.EndTime <= entity.StartTime)
            return BadRequest(new { Message = "EndTime must be later than StartTime." });

        int result = await service.RegisterEventSessionAsync(entity);

        if (result > 0)
            return CreatedAtAction(nameof(Get),
                new { id = entity.Id }, entity);

        return BadRequest(new { Message = "Event Session Registration Failed!" });
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, EventSession entity)
    {
        if (id != entity.Id)
            return BadRequest(new { Message = "Route ID and entity ID do not match!" });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await service.GetEventSessionDetailsAsync(id);

        if (existing == null)
            return NotFound(new { Message = "Event Session Not Found!" });

        if (entity.EndTime <= entity.StartTime)
            return BadRequest(new { Message = "EndTime must be later than StartTime." });

        int result = await service.ModifyEventSessionAsync(entity);

        if (result > 0)
            return NoContent();

        return BadRequest(new { Message = "Event Session Update Failed!" });
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await service.GetEventSessionDetailsAsync(id);

        if (existing == null)
            return NotFound(new { Message = "Event Session Not Found!" });

        int result = await service.DeleteEventSessionAsync(existing);

        if (result > 0)
            return NoContent();

        return BadRequest(new { Message = "Event Session Delete Failed!" });
    }
}