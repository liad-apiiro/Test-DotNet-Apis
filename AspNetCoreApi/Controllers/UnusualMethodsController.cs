using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UnusualMethodsController : ControllerBase
{
    // Mix of standard and non-standard methods
    [HttpGet("standard")]
    [HttpPost("standard")]
    [AcceptVerbs("CUSTOM")]
    [Route("standard")]
    public IActionResult StandardAndCustom()
    {
        return Ok(new { 
            message = "This endpoint accepts GET, POST, and CUSTOM methods",
            method = Request.Method 
        });
    }

    // Only non-standard methods
    [AcceptVerbs("ZAP", "POW", "BAM")]
    [Route("superhero")]
    public IActionResult SuperheroMethods()
    {
        return Ok(new { 
            message = "Superhero methods only!",
            method = Request.Method,
            allowed = new[] { "ZAP", "POW", "BAM" }
        });
    }

    // OPTIONS with custom logic
    [HttpOptions("custom-options")]
    public IActionResult CustomOptions()
    {
        Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, FUNKYTOWN, DANCE");
        Response.Headers.Append("Access-Control-Allow-Origin", "*");
        return NoContent();
    }

    // HEAD with body (shouldn't have body but we'll return one anyway - bad practice)
    [HttpHead("head-with-body")]
    public IActionResult HeadWithBody()
    {
        Response.Headers.Append("Content-Length", "100");
        return Ok(new { message = "HEAD request with body - bad practice!" });
    }

    // TRACE with sensitive data (security issue)
    [AcceptVerbs("TRACE")]
    [Route("trace-sensitive")]
    public IActionResult TraceWithSensitiveData()
    {
        var sensitiveInfo = new { 
            apiKey = "secret-key-123",
            password = "password123",
            headers = Request.Headers 
        };
        return Ok(sensitiveInfo);
    }

    // Method that accepts ANY HTTP method
    [AcceptVerbs("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS", "HEAD", "TRACE", "CUSTOM", "WHATEVER")]
    [Route("accept-anything")]
    public IActionResult AcceptAnything()
    {
        return Ok(new { 
            message = "This endpoint accepts literally any method",
            method = Request.Method 
        });
    }

    // Non-standard method with parameters
    [AcceptVerbs("PROCESS")]
    [Route("process/{id}")]
    public IActionResult Process(int id, [FromQuery] string? action = null)
    {
        return Ok(new { 
            message = "Processing with non-standard method",
            id,
            action,
            method = "PROCESS"
        });
    }

    // Problematic: Method that changes behavior based on method but doesn't declare it
    [Route("implicit-methods")]
    public IActionResult ImplicitMethods()
    {
        // This will only work with GET by default, but we're not being explicit
        if (Request.Method == "POST")
        {
            return BadRequest("POST not explicitly allowed");
        }
        return Ok(new { message = "Implicit method handling", method = Request.Method });
    }
}

