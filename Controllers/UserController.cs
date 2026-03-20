using isaiahwalkthrough.Models;
using isaiahwalkthrough.Service;
using Microsoft.AspNetCore.Mvc;
namespace isaiahwalkthrough.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _service;

    public UserController(UserService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDTO user)
    {
        var success = await _service.Register(user);
        if (!success) return BadRequest("User exists");

        return Ok("User created");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(UserDTO user)
    {
        var token = await _service.Login(user);
        if (token == null) return Unauthorized("Invalid login");

        return Ok(new { token });
    }
}