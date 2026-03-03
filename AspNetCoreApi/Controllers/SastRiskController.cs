using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreApi.Controllers;

/// <summary>
/// Minimal controller containing intentional SAST-detectable risks for security scanning validation.
/// Do not use this pattern in production.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SastRiskController : ControllerBase
{
    /// <summary>
    /// SAST risk: SQL injection via string concatenation of user input.
    /// </summary>
    [HttpGet("user")]
    public IActionResult GetUser([FromQuery] string id)
    {
        // Intentional vulnerability: user input concatenated into SQL (detectable by SAST)
        var sql = "SELECT * FROM Users WHERE Id = '" + id + "'";
        return Ok(new { message = "Demo only", query = sql });
    }
    
    /// <summary>
    /// SAST risk: SQL injection via string concatenation of user input.
    /// </summary>
    [HttpGet("user2")]
    public IActionResult GetUser2([FromQuery] string id)
    {
        // Intentional vulnerability: user input concatenated into SQL (detectable by SAST)
        var sql = "SELECT * FROM Users WHERE Id = '" + id + "'";
        return Ok(new { message = "Demo only", query = sql });
    }
    
    /// <summary>
    /// SAST risk: SQL injection via string concatenation of user input.
    /// </summary>
    [HttpGet("user3")]
    public IActionResult GetUser3([FromQuery] string id)
    {
        // Intentional vulnerability: user input concatenated into SQL (detectable by SAST)
        var sql = "SELECT * FROM Users WHERE Id = '" + id + "'";
        return Ok(new { message = "Demo only", query = sql });
    }
}
