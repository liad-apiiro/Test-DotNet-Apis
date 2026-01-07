using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreApiLegacy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProblematicController : ControllerBase
{
    // Problematic: No route specified, relies on default
    [HttpGet]
    public IActionResult DefaultRoute()
    {
        return Ok(new { message = "Uses default route only" });
    }

    // Problematic: Method name doesn't match HTTP verb
    [HttpGet("get-data")]
    public IActionResult PostData() // Named PostData but uses HttpGet
    {
        return Ok(new { message = "Method name doesn't match HTTP verb" });
    }

    // Problematic: POST method named GetSomething
    [HttpPost("post-data")]
    public IActionResult GetSomething() // Named GetSomething but uses HttpPost
    {
        return Ok(new { message = "POST method named GetSomething" });
    }

    // Problematic: Using HttpGet for state-changing operation
    [HttpGet("delete-item/{id}")]
    public IActionResult DeleteItem(int id) // Should be HttpDelete
    {
        // This looks like it deletes but uses GET - bad practice
        return Ok(new { message = $"Item {id} would be deleted (but uses GET)", id });
    }

    // Problematic: Using POST for read-only operation
    [HttpPost("read-only")]
    public IActionResult ReadOnly() // Should be HttpGet
    {
        return Ok(new { message = "Read-only operation using POST", data = "some data" });
    }

    // Problematic: No authorization attributes on sensitive endpoint
    [HttpGet("admin-data")]
    public IActionResult AdminData()
    {
        // No [Authorize] attribute - security issue
        return Ok(new { 
            message = "Admin data exposed without authorization",
            sensitiveData = "This should be protected"
        });
    }

    // Problematic: Accepts any content type without validation
    [HttpPost("accept-anything")]
    [Consumes("application/json", "text/plain", "application/xml", "*/*")]
    public IActionResult AcceptAnything([FromBody] object data)
    {
        return Ok(new { message = "Accepts any content type", data });
    }

    // Problematic: Returns different types inconsistently
    [HttpGet("inconsistent-type/{id}")]
    public object InconsistentType(int id)
    {
        if (id % 2 == 0)
        {
            return Ok(new { id, type = "even" });
        }
        else
        {
            return new { id, type = "odd", note = "Direct object return" };
        }
    }

    // Problematic: Method with too many parameters
    [HttpPost("too-many-params")]
    public IActionResult TooManyParams(
        [FromQuery] string param1,
        [FromQuery] string param2,
        [FromQuery] string param3,
        [FromQuery] string param4,
        [FromQuery] string param5,
        [FromQuery] string param6,
        [FromQuery] string param7,
        [FromQuery] string param8,
        [FromBody] object data)
    {
        // Too many parameters - should use a model
        return Ok(new { 
            message = "Too many parameters",
            parameters = new { param1, param2, param3, param4, param5, param6, param7, param8 },
            data
        });
    }

    // Problematic: Method that modifies request/response incorrectly
    [HttpGet("modify-request")]
    public IActionResult ModifyRequest()
    {
        // Modifying request after it's been read - bad practice
        Request.Headers.Append("X-Modified", "true");
        Response.Headers.Append("X-Response-Modified", "true");
        return Ok(new { message = "Modified request/response" });
    }

    // Problematic: Using string concatenation for building responses
    [HttpGet("string-concat")]
    public IActionResult StringConcat([FromQuery] int count)
    {
        string result = "";
        for (int i = 0; i < count; i++)
        {
            result += $"Item {i}, "; // String concatenation in loop - bad practice
        }
        return Ok(new { result });
    }

    // Problematic: Synchronous file I/O
    [HttpGet("sync-file")]
    public IActionResult SyncFile()
    {
        try
        {
            var content = System.IO.File.ReadAllText("/tmp/test.txt");
            return Ok(new { content });
        }
        catch
        {
            return Ok(new { message = "File not found or error" });
        }
    }

    // Problematic: Method that always returns the same thing regardless of input
    [HttpPost("always-same")]
    public IActionResult AlwaysSame([FromBody] object data)
    {
        // Ignores input completely
        return Ok(new { message = "Always returns the same response", timestamp = DateTime.UtcNow });
    }

    // Problematic: Using obsolete DateTime.Now instead of UtcNow
    [HttpGet("local-time")]
    public IActionResult LocalTime()
    {
        // Using DateTime.Now instead of DateTime.UtcNow - can cause timezone issues
        return Ok(new { 
            localTime = DateTime.Now,
            message = "Using local time instead of UTC"
        });
    }

    // Problematic: No input validation on numeric parameter
    [HttpGet("no-validation/{id}")]
    public IActionResult NoValidation(int id)
    {
        // No validation - accepts negative, zero, or extremely large numbers
        var result = id * 1000000; // Could overflow
        return Ok(new { id, result });
    }
}

