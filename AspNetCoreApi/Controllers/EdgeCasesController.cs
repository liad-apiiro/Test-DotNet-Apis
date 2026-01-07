using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EdgeCasesController : ControllerBase
{
    // Edge case: Method with all possible HTTP methods
    [AcceptVerbs("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS", "HEAD", "TRACE")]
    [Route("all-methods")]
    public IActionResult AllMethods()
    {
        return Ok(new { 
            message = "Accepts all standard HTTP methods",
            method = Request.Method 
        });
    }

    // Edge case: Case-insensitive non-standard method
    [AcceptVerbs("lowercase", "UPPERCASE", "MixedCase")]
    [Route("case-sensitive")]
    public IActionResult CaseSensitive()
    {
        return Ok(new { 
            message = "Case-sensitive method handling",
            method = Request.Method 
        });
    }

    // Edge case: Method with special characters in route
    [HttpGet("special-chars/{*path}")]
    public IActionResult SpecialChars(string path)
    {
        return Ok(new { 
            message = "Special characters in path",
            path 
        });
    }

    // Edge case: Very long route
    [HttpGet("this/is/a/very/long/route/path/that/goes/on/and/on/and/on")]
    public IActionResult VeryLongRoute()
    {
        return Ok(new { message = "Very long route path" });
    }

    // Edge case: Route with many parameters
    [HttpGet("{param1}/{param2}/{param3}/{param4}/{param5}")]
    public IActionResult ManyParams(string param1, string param2, string param3, string param4, string param5)
    {
        return Ok(new { 
            message = "Many route parameters",
            parameters = new { param1, param2, param3, param4, param5 }
        });
    }

    // Edge case: Method that returns different status codes based on method
    [HttpGet("status-by-method")]
    [HttpPost("status-by-method")]
    [HttpPut("status-by-method")]
    [HttpDelete("status-by-method")]
    public IActionResult StatusByMethod()
    {
        return Request.Method switch
        {
            "GET" => Ok(new { message = "GET returns 200" }),
            "POST" => Created("/api/edgecases/status-by-method", new { message = "POST returns 201" }),
            "PUT" => Accepted(new { message = "PUT returns 202" }),
            "DELETE" => NoContent(),
            _ => StatusCode(418, new { message = "I'm a teapot" })
        };
    }

    // Edge case: Non-standard method with body
    [AcceptVerbs("CUSTOM-WITH-BODY")]
    [Route("custom-body")]
    public IActionResult CustomWithBody([FromBody] object data)
    {
        return Ok(new { 
            message = "Custom method with body",
            method = "CUSTOM-WITH-BODY",
            data 
        });
    }

    // Edge case: Method that changes based on query parameters
    [HttpGet("query-based")]
    public IActionResult QueryBased([FromQuery] string? action)
    {
        return action?.ToUpper() switch
        {
            "CREATE" => Created("/api/edgecases/query-based", new { action = "create" }),
            "UPDATE" => Ok(new { action = "update" }),
            "DELETE" => NoContent(),
            _ => Ok(new { action = "unknown", message = "Default response" })
        };
    }

    // Edge case: Method with constraints
    [HttpGet("constrained/{id:int}")]
    public IActionResult Constrained(int id)
    {
        return Ok(new { 
            message = "Route with constraint",
            id 
        });
    }

    // Edge case: Optional parameters everywhere
    [HttpGet("optional")]
    public IActionResult Optional(
        [FromQuery] string? param1 = null,
        [FromQuery] int? param2 = null,
        [FromQuery] bool? param3 = null)
    {
        return Ok(new { 
            message = "All optional parameters",
            param1,
            param2,
            param3
        });
    }

    // Problematic: Method that uses reflection to call other methods
    [HttpGet("reflection")]
    public IActionResult Reflection()
    {
        var method = this.GetType().GetMethod("Reflection");
        return Ok(new { 
            message = "Using reflection",
            methodName = method?.Name 
        });
    }

    // Problematic: Method that creates threads
    [HttpGet("threading")]
    public IActionResult Threading()
    {
        var thread = new Thread(() => 
        {
            Thread.Sleep(1000);
        });
        thread.Start();
        return Ok(new { 
            message = "Created thread - bad practice in API",
            threadId = thread.ManagedThreadId 
        });
    }

    // Problematic: Method with infinite loop potential
    [HttpGet("infinite-potential")]
    public IActionResult InfinitePotential([FromQuery] int count = 10)
    {
        // If count is negative, this could be problematic
        var list = new List<int>();
        for (int i = 0; i < count; i++)
        {
            list.Add(i);
        }
        return Ok(new { 
            message = "Potential infinite loop if count is very large",
            count,
            items = list 
        });
    }
}

