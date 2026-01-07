# Test .NET APIs - Faulty Code Detection Challenge

This repository contains multiple .NET projects with intentionally problematic API implementations designed to challenge code analysis and security scanning tools.

## Projects Overview

### 1. AspNetCoreApi (ASP.NET Core 10.0)
Modern ASP.NET Core Web API project with:
- Controller-based APIs
- Minimal API endpoints
- Various HTTP methods (standard and non-standard)
- Problematic coding patterns

**Controllers:**
- `MockApiController` - Standard and non-standard HTTP methods
- `UnusualMethodsController` - Uncommon method combinations
- `EdgeCasesController` - Edge cases and unusual patterns

**Key Features:**
- Standard methods: GET, POST, PUT, DELETE, PATCH
- Uncommon standard methods: OPTIONS, HEAD, TRACE
- Non-standard methods: FUNKYTOWN, DANCE, BOOGIE, PARTY, ROCK, ROLL
- Multiple methods on same endpoint
- Minimal API endpoints

### 2. AspNetCoreMvcApi (ASP.NET Core 10.0 MVC)
ASP.NET Core MVC project with API controllers:
- `ApiController` - Standard and non-standard methods
- Mix of MVC and API patterns

**Key Features:**
- Standard HTTP methods
- Non-standard methods: JAZZ, BLUES
- Problematic patterns (missing error handling, sensitive data exposure)

### 3. AspNetCoreApiLegacy (ASP.NET Core 9.0)
Legacy framework version with:
- `MockApiController` - Standard and non-standard methods
- `ProblematicController` - Intentionally problematic code patterns

**Key Features:**
- Standard HTTP methods
- Non-standard methods: LEGACY, RETRO, VINTAGE, OLD, NEW, BORROWED, BLUE
- Multiple problematic coding practices

## Problematic Patterns Included

### Security Issues
- Hardcoded credentials and secrets
- SQL injection vulnerability patterns
- Sensitive data exposure
- Missing authorization checks
- TRACE method with sensitive data

### Bad Coding Practices
- Missing HTTP method attributes
- Methods with wrong return types
- No input validation
- Exception swallowing
- Blocking async calls
- Synchronous I/O operations
- Global state mutation
- Magic numbers
- String concatenation in loops
- Inconsistent response types
- Methods that do nothing useful

### Design Issues
- Method names that don't match HTTP verbs
- GET requests for state-changing operations
- POST requests for read-only operations
- Too many parameters
- Inconsistent error handling
- Using DateTime.Now instead of DateTime.UtcNow

### Edge Cases
- Multiple HTTP methods on same endpoint
- Non-standard HTTP methods
- Case-sensitive method handling
- Very long route paths
- Many route parameters
- Optional parameters
- Methods that change behavior based on query parameters

## HTTP Methods Used

### Standard Methods
- GET
- POST
- PUT
- DELETE
- PATCH
- OPTIONS
- HEAD
- TRACE

### Non-Standard Methods (Made Up)
- FUNKYTOWN
- DANCE
- BOOGIE
- PARTY
- ROCK
- ROLL
- JAZZ
- BLUES
- LEGACY
- RETRO
- VINTAGE
- OLD
- NEW
- BORROWED
- BLUE
- CUSTOM
- CUSTOM-METHOD
- CUSTOM-WITH-BODY
- ZAP
- POW
- BAM
- MIXED
- WHATEVER
- PROCESS
- LOWERcase
- UPPERCASE
- MixedCase

## Solution Structure

All projects are included in a solution file `TestDotNetApis.sln` for easy management.

To build all projects:
```bash
dotnet build TestDotNetApis.sln
```

## Running the Projects

### AspNetCoreApi
```bash
cd AspNetCoreApi
dotnet run
```
API will be available at `https://localhost:5001` or `http://localhost:5000`

### AspNetCoreMvcApi
```bash
cd AspNetCoreMvcApi
dotnet run
```

### AspNetCoreApiLegacy
```bash
cd AspNetCoreApiLegacy
dotnet run
```

## Testing the APIs

You can test the APIs using:
- HTTP client tools (Postman, Insomnia, etc.)
- curl commands
- The included `.http` files in each project
- Browser (for GET requests)

### Example Requests

**Standard GET:**
```bash
curl https://localhost:5001/api/mockapi
```

**Non-standard method (requires custom HTTP client):**
```bash
curl -X FUNKYTOWN https://localhost:5001/api/mockapi/funkytown
```

**OPTIONS:**
```bash
curl -X OPTIONS https://localhost:5001/api/mockapi
```

**Multiple methods endpoint:**
```bash
curl https://localhost:5001/api/mockapi/multi
curl -X POST https://localhost:5001/api/mockapi/multi
```

## Purpose

This repository is designed to test and challenge:
- Static code analysis tools
- Security scanning tools
- API documentation generators
- Code quality analyzers
- HTTP method validation tools
- Best practice enforcement tools

**Warning:** This code contains intentional security vulnerabilities and bad practices. Do NOT use this code in production environments.

## Notes

- Some non-standard HTTP methods may not work with standard HTTP clients
- Some endpoints are intentionally broken and may throw exceptions
- Security vulnerabilities are included for testing purposes only
- The code violates many .NET and API design best practices intentionally

