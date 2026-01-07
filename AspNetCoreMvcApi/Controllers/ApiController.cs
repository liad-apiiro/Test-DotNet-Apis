using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreMvcApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiController : ControllerBase
{
    // Standard methods
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "MVC API GET", framework = "ASP.NET Core MVC" });
    }

    [HttpPost]
    public IActionResult Post([FromBody] object data)
    {
        return Ok(new { message = "MVC API POST", data });
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] object data)
    {
        return Ok(new { message = "MVC API PUT", id, data });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new { message = "MVC API DELETE", id });
    }

    // Uncommon standard methods
    [HttpOptions]
    public IActionResult Options()
    {
        Response.Headers.Append("Allow", "GET, POST, PUT, DELETE, OPTIONS, HEAD");
        return Ok(new { message = "MVC API OPTIONS" });
    }

    [HttpHead]
    public IActionResult Head()
    {
        return NoContent();
    }

    [AcceptVerbs("TRACE")]
    [Route("trace")]
    public IActionResult Trace()
    {
        return Ok(new { message = "MVC API TRACE", headers = Request.Headers });
    }

    // Non-standard methods
    [AcceptVerbs("JAZZ")]
    [Route("jazz")]
    public IActionResult Jazz()
    {
        return Ok(new { message = "Jazz method in MVC", method = "JAZZ" });
    }

    [AcceptVerbs("BLUES")]
    [Route("blues")]
    public IActionResult Blues()
    {
        return Ok(new { message = "Blues method in MVC", method = "BLUES" });
    }

    // Multiple methods on same route
    [HttpGet("mixed")]
    [HttpPost("mixed")]
    [AcceptVerbs("MIXED")]
    [Route("mixed")]
    public IActionResult Mixed()
    {
        return Ok(new { message = "Mixed methods endpoint", method = Request.Method });
    }

    // Problematic: Missing return statement (compiler error, but shows bad intent)
    [HttpGet("bad-return")]
    public IActionResult BadReturn()
    {
        // Missing return - this would be a compile error, but demonstrates intent
        // return Ok(new { message = "This won't compile" });
        throw new NotImplementedException("Intentionally broken");
    }

    // Problematic: No error handling
    [HttpGet("no-error-handling/{id}")]
    public IActionResult NoErrorHandling(int id)
    {
        var result = 100 / id; // Will throw DivideByZeroException if id is 0
        return Ok(new { result });
    }

    // Problematic: Returning sensitive data
    [HttpGet("sensitive")]
    public IActionResult Sensitive()
    {
        var user = new { 
            username = "admin",
            password = "password123", // Never do this!
            ssn = "123-45-6789",
            creditCard = "1234-5678-9012-3456"
        };
        return Ok(user);
    }
}

