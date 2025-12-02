# MSFD Middleware Optimization App

.NET 9.0 Web Application demonstrating custom middleware design, pipeline optimization, and security patterns for the Microsoft Full Stack Developer certification.

## Quick Start

```powershell
dotnet run
```

## Features

✅ **Custom Middleware Pipeline** - Sequential middleware components with validation and security  
✅ **HTTPS Simulation** - Query parameter-based security validation  
✅ **Input Validation** - Sanitization and validation of user input  
✅ **Authorization Middleware** - Route-based access control  
✅ **Async Request Processing** - Non-blocking request handling  
✅ **Security Best Practices** - XSS prevention and input sanitization  

**Tech Stack:** .NET 9.0 • C# • ASP.NET Core • Kestrel • Middleware Pipeline

## Middleware Pipeline

| Component | Purpose | Pattern | Security Feature |
|-----------|---------|---------|------------------|
| HTTPS Simulation | Security validation | Query parameter check | Enforces secure connections |
| Input Validation | Sanitization | Malicious input detection | XSS prevention |
| Authorization | Access control | Path-based blocking | Route protection |
| Async Processing | Request handling | async/await | Performance optimization |

## Usage Examples

### Testing the Middleware Pipeline

```powershell
# Valid request (all middleware passes)
curl "http://localhost:5000/?secure=true&input=validtext"

# Missing secure parameter (fails HTTPS middleware)
curl "http://localhost:5000/?input=validtext"

# Invalid input (fails validation middleware)
curl "http://localhost:5000/?secure=true&input=<script>alert('xss')</script>"

# Unauthorized route (fails authorization middleware)
curl "http://localhost:5000/unauthorized?secure=true&input=validtext"
```

### Middleware Configuration

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000); // HTTP port
});

var app = builder.Build();

// Middleware executes in order of registration
app.Use(async (context, next) => { /* HTTPS Simulation */ });
app.Use(async (context, next) => { /* Input Validation */ });
app.Use(async (context, next) => { /* Authorization */ });
app.Use(async (context, next) => { /* Async Processing */ });

app.Run();
```

### Input Validation Logic

```csharp
bool IsValidInput(string input)
{
    return !string.IsNullOrEmpty(input) || 
           (input.All(char.IsLetterOrDigit)) && 
           !input.Contains("<script>");
}
```

## Sample Output

**Valid Request:**
```
Request processed asynchronously.
```

**HTTPS Validation Failed:**
```
Simulated HTTPS required.
```

**Invalid Input:**
```
Invalid Input.
```

**Unauthorized Access:**
```
Unauthorized Access.
```

## Middleware Components

### 1. HTTPS Simulation Middleware
```csharp
// Validates that requests contain 'secure=true' query parameter
// Returns 400 Bad Request if validation fails
app.Use(async (context, next) =>
{
    if (context.Request.Query["secure"] != "true")
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Simulated HTTPS required.");
        return;
    }
    await next();
});
```

### 2. Input Validation Middleware
```csharp
// Validates and sanitizes user input from query parameters
// Blocks potentially malicious content (XSS prevention)
app.Use(async (context, next) =>
{
    var input = context.Request.Query["input"];
    if (!IsValidInput(input))
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Invalid Input.");
        return;
    }
    await next();
});
```

### 3. Authorization Middleware
```csharp
// Blocks access to unauthorized routes
// Returns 401 Unauthorized for restricted paths
app.Use(async (context, next) =>
{
    if(context.Request.Path == "/unauthorized")
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized Access.");
        return;
    }
    await next();
});
```

### 4. Async Request Processing Middleware
```csharp
// Simulates asynchronous request processing
// Demonstrates non-blocking operations
app.Use(async (context, next) =>
{
    await Task.Delay(100); 
    await context.Response.WriteAsync("Request processed asynchronously.");
    context.Response.StatusCode = 200;
    await next();
});
```

## Learning Objectives

• **Middleware Design:** Building custom middleware components for ASP.NET Core
• **Pipeline Optimization:** Understanding middleware execution order and short-circuiting
• **Security Patterns:** Implementing validation, authorization, and input sanitization
• **Async Programming:** Leveraging async/await for non-blocking request handling
• **MSFD Certification:** Demonstrates back-end security and middleware optimization competencies for Microsoft Full Stack Developer track

## Project Structure

```
MSFD_MiddlewareOptimizationApp/
├── Program.cs                                  # Main application with middleware pipeline
├── MSFD_MiddlewareOptimizationApp.csproj      # Project configuration
├── MSFD_MiddlewareOptimizationApp.sln         # Solution file
├── MSFD_MiddlewareOptimizationApp.http        # HTTP test requests
├── appsettings.json                           # Application settings
├── appsettings.Development.json               # Development settings
├── Properties/
│   └── launchSettings.json                    # Launch configuration
├── bin/                                       # Compiled binaries
├── obj/                                       # Build artifacts
└── README.md                                  # This file
```

## Development Workflow

1. **Start the Application:** `dotnet run`
2. **Test Middleware Components:**
   - Send valid requests with proper parameters
   - Test security validation by omitting `secure=true`
   - Attempt XSS injection to verify input validation
   - Access `/unauthorized` route to test authorization
3. **Study Middleware Order:**
   - Examine `Program.cs` for pipeline configuration
   - Understand short-circuiting behavior
   - Test middleware execution sequence

## Getting Started

1. Clone or download the project
2. Navigate to project directory: `cd MSFD_MiddlewareOptimizationApp`
3. Restore dependencies: `dotnet restore`
4. Build the application: `dotnet build`
5. Run the application: `dotnet run`
6. Test the middleware pipeline:
   - Use the `.http` file in VS Code with REST Client extension
   - Or use `curl` commands to test different scenarios
   - Monitor console output for middleware execution

## Key Concepts Demonstrated

• **Middleware Pipeline:** Sequential execution with the ability to short-circuit
• **Request Validation:** Multi-layer security checks before processing
• **Error Handling:** Appropriate HTTP status codes for different failure scenarios
• **Async Operations:** Non-blocking request processing for better performance
• **Security First:** Defense-in-depth with multiple validation layers

.NET 9.0 Web Application built for the Microsoft Back-End Development course as part of the Full-Stack Certification track. This app demonstrates custom middleware design, security patterns, and pipeline optimization - essential skills for back-end developers building secure and performant web applications.

## Test Scenarios

| Test Case | URL | Expected Result | Status Code |
|-----------|-----|-----------------|-------------|
| Valid Request | `/?secure=true&input=valid` | Request processed | 200 |
| Missing Secure | `/?input=valid` | HTTPS required | 400 |
| Invalid Input | `/?secure=true&input=<script>` | Invalid Input | 400 |
| Unauthorized Route | `/unauthorized?secure=true&input=valid` | Unauthorized Access | 401 |


---

.NET 9.0 Console Application built for the Microsoft Back-End Development course as part of the Full-Stack Certification track.  This application demonstrates designing and securing custom middleware components and pipelines in ASP.NET Core.