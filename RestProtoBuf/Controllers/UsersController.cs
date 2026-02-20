using Microsoft.AspNetCore.Mvc;
using RestProtoBuf.Models; 

namespace RestProtoBuf.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    [HttpPost("context")]
    [Consumes("application/x-protobuf")] // Tells the API to expect binary
    [Produces("application/x-protobuf")] // Tells the API to return binary
    public IActionResult GetUserContext([FromBody] UserRequest request)
    {
        if (string.IsNullOrEmpty(request.SessionId))
        {
            return BadRequest("SessionId is required");
        }

        // Simulating a response
        var response = new UserResponse
        {
            UserId = "user_99",
            Email = "poc@isales.com",
            IsActive = true
        };

        return Ok(response); // The formatter handles binary conversion
    }
}