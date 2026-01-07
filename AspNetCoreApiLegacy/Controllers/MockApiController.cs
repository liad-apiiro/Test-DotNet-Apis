using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreApiLegacy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MockApiController : ControllerBase
{
    // Standard HTTP methods
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "Legacy API GET", framework = "ASP.NET Core 9.0" });
    }

    [HttpPost]
    public IActionResult Post([FromBody] object data)
    {
        return Ok(new { message = "Legacy API POST", data });
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] object data)
    {
        return Ok(new { message = "Legacy API PUT", id, data });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new { message = "Legacy API DELETE", id });
    }

    [HttpPatch("{id}")]
    public IActionResult Patch(int id, [FromBody] object data)
    {
        return Ok(new { message = "Legacy API PATCH", id, data });
    }

    // Uncommon standard methods
    [HttpOptions]
    public IActionResult Options()
    {
        Response.Headers.Append("Allow", "GET, POST, PUT, DELETE, PATCH, OPTIONS, HEAD, TRACE, LEGACY");
        return Ok(new { message = "Legacy API OPTIONS" });
    }

    [HttpHead]
    public IActionResult Head()
    {
        Response.Headers.Append("X-Legacy-Header", "true");
        return NoContent();
    }

    [AcceptVerbs("TRACE")]
    public IActionResult Trace()
    {
        return Ok(new { 
            message = "Legacy API TRACE",
            method = Request.Method,
            path = Request.Path,
            headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString())
        });
    }

    // Non-standard methods
    [AcceptVerbs("LEGACY")]
    [Route("legacy")]
    public IActionResult Legacy()
    {
        return Ok(new { message = "LEGACY method", method = "LEGACY" });
    }

    [AcceptVerbs("RETRO")]
    [Route("retro")]
    public IActionResult Retro()
    {
        return Ok(new { message = "RETRO method", method = "RETRO" });
    }

    [AcceptVerbs("VINTAGE")]
    [Route("vintage")]
    public IActionResult Vintage()
    {
        return Ok(new { message = "VINTAGE method", method = "VINTAGE" });
    }

    // Multiple non-standard methods
    [AcceptVerbs("OLD", "NEW", "BORROWED", "BLUE")]
    [Route("multiple-custom")]
    public IActionResult MultipleCustom()
    {
        return Ok(new { 
            message = "Multiple custom methods",
            method = Request.Method,
            allowed = new[] { "OLD", "NEW", "BORROWED", "BLUE" }
        });
    }

    // Multiple standard methods on same route
    [HttpGet("all-standard")]
    [HttpPost("all-standard")]
    [HttpPut("all-standard")]
    [HttpDelete("all-standard")]
    [HttpPatch("all-standard")]
    public IActionResult AllStandard()
    {
        return Ok(new { 
            message = "All standard methods accepted",
            method = Request.Method
        });
    }

    // Problematic: Method with wrong return type
    [HttpGet("wrong-return")]
    public string WrongReturn()
    {
        return "This returns string instead of IActionResult - bad practice";
    }

    // Problematic: Async method without await
    [HttpGet("fake-async")]
    public async Task<IActionResult> FakeAsync()
    {
        // Marked async but no await - bad practice
        return Ok(new { message = "Fake async method" });
    }

    // Problematic: Blocking async call
    [HttpGet("blocking-async")]
    public IActionResult BlockingAsync()
    {
        // Blocking on async - bad practice
        var task = Task.Delay(100);
        task.Wait(); // Blocking!
        return Ok(new { message = "Blocking async call" });
    }

    // Problematic: No null checks
    [HttpPost("no-null-check")]
    public IActionResult NoNullCheck([FromBody] string data)
    {
        var length = data.Length; // Will throw if data is null
        return Ok(new { length });
    }

    // Problematic: Using magic numbers
    [HttpGet("magic-numbers")]
    public IActionResult MagicNumbers([FromQuery] int value)
    {
        if (value > 42) // Magic number - bad practice
        {
            return BadRequest("Value too high");
        }
        if (value < 7) // Another magic number
        {
            return BadRequest("Value too low");
        }
        return Ok(new { value, message = "Value is acceptable" });
    }

    // Problematic: Global state mutation
    private static int _globalCounter = 0;

    [HttpGet("global-state")]
    public IActionResult GlobalState()
    {
        _globalCounter++; // Mutating global state - bad practice
        return Ok(new { counter = _globalCounter });
    }

    // Problematic: Catching and ignoring all exceptions
    [HttpGet("catch-all")]
    public IActionResult CatchAll()
    {
        try
        {
            throw new InvalidOperationException("Something bad happened");
        }
        catch (Exception ex)
        {
            // Logging but not rethrowing or handling properly
            // In real code, this would be logged but we're just swallowing it
            return Ok(new { message = "Everything is fine", actualError = ex.Message });
        }
    }

    // Problematic: Inconsistent response types
    [HttpGet("inconsistent/{id}")]
    public IActionResult Inconsistent(int id)
    {
        if (id < 0)
        {
            return BadRequest("Negative ID");
        }
        if (id == 0)
        {
            return NotFound();
        }
        if (id > 100)
        {
            return StatusCode(500, "ID too large");
        }
        return Ok(new { id });
    }

    // Problematic: Method that does nothing useful
    [HttpGet("useless")]
    public IActionResult Useless()
    {
        var x = 1;
        var y = 2;
        var z = x + y; // Calculated but never used
        return Ok(new { message = "This method does nothing useful" });
    }
}

