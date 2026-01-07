using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MockApiController : ControllerBase
{
    // Standard GET method
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "Standard GET request", timestamp = DateTime.UtcNow });
    }

    // Standard POST method
    [HttpPost]
    public IActionResult Post([FromBody] object data)
    {
        return Ok(new { message = "Standard POST request", received = data });
    }

    // Standard PUT method
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] object data)
    {
        return Ok(new { message = "Standard PUT request", id, data });
    }

    // Standard DELETE method
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new { message = "Standard DELETE request", id });
    }

    // Standard PATCH method
    [HttpPatch("{id}")]
    public IActionResult Patch(int id, [FromBody] object data)
    {
        return Ok(new { message = "Standard PATCH request", id, data });
    }

    // Uncommon standard method: OPTIONS
    [HttpOptions]
    public IActionResult Options()
    {
        Response.Headers.Append("Allow", "GET, POST, PUT, DELETE, PATCH, OPTIONS, HEAD, TRACE");
        return Ok(new { message = "OPTIONS request", allowedMethods = new[] { "GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS", "HEAD", "TRACE" } });
    }

    // Uncommon standard method: HEAD
    [HttpHead]
    public IActionResult Head()
    {
        Response.Headers.Append("X-Custom-Header", "Head request processed");
        return NoContent();
    }

    // Uncommon standard method: TRACE
    [AcceptVerbs("TRACE")]
    public IActionResult Trace()
    {
        return Ok(new { message = "TRACE request", requestHeaders = Request.Headers });
    }

    // Multiple methods on same endpoint - GET and POST
    [HttpGet("multi")]
    [HttpPost("multi")]
    public IActionResult MultiMethod()
    {
        var method = Request.Method;
        return Ok(new { message = $"Multi-method endpoint called with {method}", method });
    }

    // Multiple methods on same endpoint - PUT and PATCH
    [HttpPut("update")]
    [HttpPatch("update")]
    public IActionResult UpdateMethod([FromBody] object data)
    {
        return Ok(new { message = $"Update endpoint called with {Request.Method}", data });
    }

    // Non-standard method: "FUNKYTOWN"
    [AcceptVerbs("FUNKYTOWN")]
    [Route("funkytown")]
    public IActionResult FunkyTown()
    {
        return Ok(new { message = "Welcome to FunkyTown!", method = "FUNKYTOWN" });
    }

    // Non-standard method: "DANCE"
    [AcceptVerbs("DANCE")]
    [Route("dance")]
    public IActionResult Dance([FromBody] object? data = null)
    {
        return Ok(new { message = "Let's dance!", method = "DANCE", data });
    }

    // Non-standard method: "BOOGIE"
    [AcceptVerbs("BOOGIE")]
    [Route("boogie")]
    public IActionResult Boogie()
    {
        return Ok(new { message = "Boogie woogie!", method = "BOOGIE" });
    }

    // Non-standard method: "PARTY"
    [AcceptVerbs("PARTY")]
    [Route("party")]
    public IActionResult Party()
    {
        return Ok(new { message = "Party time!", method = "PARTY" });
    }

    // Multiple non-standard methods on same endpoint
    [AcceptVerbs("ROCK", "ROLL")]
    [Route("rocknroll")]
    public IActionResult RockNRoll()
    {
        return Ok(new { message = "Rock and Roll!", method = Request.Method });
    }

    // Problematic: Missing HTTP method attribute (will default to GET but bad practice)
    [Route("missing-method")]
    public IActionResult MissingMethod()
    {
        return Ok(new { message = "This endpoint has no explicit HTTP method attribute", warning = "Bad practice!" });
    }

    // Problematic: Multiple conflicting attributes without route
    [HttpGet("conflict")]
    [HttpPost("conflict")]
    [HttpPut("conflict")]
    [HttpDelete("conflict")]
    public IActionResult ConflictingMethods()
    {
        return Ok(new { message = "All HTTP methods accepted", method = Request.Method });
    }

    // Problematic: Empty method body (discouraged)
    [HttpGet("empty")]
    public IActionResult EmptyMethod()
    {
        // Intentionally empty - bad practice
        return Ok();
    }

    // Problematic: No return type specified properly
    [HttpGet("no-return")]
    public object NoReturnType()
    {
        return new { message = "Using object instead of IActionResult" };
    }

    // Problematic: Synchronous I/O (discouraged in async context)
    [HttpGet("sync-io")]
    public IActionResult SynchronousIO()
    {
        var file = System.IO.File.ReadAllText("nonexistent.txt"); // Will throw but demonstrates bad practice
        return Ok(new { content = file });
    }

    // Problematic: No input validation
    [HttpPost("no-validation")]
    public IActionResult NoValidation([FromBody] string data)
    {
        // No validation - accepts anything
        var result = data.ToUpper(); // Could throw if null
        return Ok(new { result });
    }

    // Problematic: Hardcoded credentials (security issue)
    [HttpGet("hardcoded-secret")]
    public IActionResult HardcodedSecret()
    {
        var apiKey = "super-secret-key-12345"; // Bad practice!
        return Ok(new { message = "Secret exposed", key = apiKey });
    }

    // Problematic: SQL injection vulnerability pattern
    [HttpGet("sql-injection")]
    public IActionResult SqlInjection([FromQuery] string userId)
    {
        // Simulated SQL injection vulnerability
        var query = $"SELECT * FROM Users WHERE Id = {userId}"; // Never do this!
        return Ok(new { query, warning = "This is a security vulnerability pattern" });
    }

    // Problematic: Exception handling that swallows errors
    [HttpGet("swallow-exception")]
    public IActionResult SwallowException()
    {
        try
        {
            throw new Exception("Something went wrong");
        }
        catch
        {
            // Swallowing exception - bad practice
            return Ok(new { message = "Everything is fine" });
        }
    }

    // Problematic: Using obsolete/deprecated patterns
    [HttpGet("deprecated")]
    [Obsolete("This endpoint is deprecated")]
    public IActionResult DeprecatedMethod()
    {
        return Ok(new { message = "This method is marked as obsolete" });
    }
}

