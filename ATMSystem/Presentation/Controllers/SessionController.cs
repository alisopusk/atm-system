using System.Threading.Tasks;
using Application.Abstractions;
using Application.ResultType;
using Microsoft.AspNetCore.Mvc;
using Presentation.Dto;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public async Task<IActionResult> CreateUserSession([FromBody] UserSessionDto sessionDto)
    {
        SessionServiceResult result = await _sessionService.CreateUserSession(sessionDto.AccountNumber, sessionDto.PinCode);
        if (result is SessionServiceResult.Success success)
        {
            return Ok(success.SessionId);
        }

        return Unauthorized();
    }

    [HttpPost("admin")]
    public async Task<IActionResult> GetAdminSession([FromBody] AdminSessionDto sessionDto)
    {
        SessionServiceResult result = await _sessionService.CreateAdminSession(sessionDto.Password);

        if (result is SessionServiceResult.Success success)
        {
            return Ok(success.SessionId);
        }

        return Unauthorized();
    }
}