using Asp.Versioning;
using Bajaj.corporate.Events.Domain;
using Bajaj.corporate.Events.Domain.VM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1
{

    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    public class SecurityController(SecurityService _securityService) : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPost]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<AuthenticationResponse>> Post(User user)
        {
            var result = await _securityService.AuthenticateCredentials(user);
            if (result.IsAuthenticated)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }
    }
}