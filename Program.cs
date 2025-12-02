// LESSON: Designing and Securing Custom Middleware Components and Pipelines in ASP.NET Core
// Configures and runs the ASP.NET Core web application with custom middleware pipeline.

// The application includes the following middleware in order:
// 1. HTTPS simulation middleware - Validates the 'secure' query parameter
// 2. Input validation middleware - Validates user input from query parameters
// 3. Authorization middleware - Blocks access to unauthorized routes
// 4. Request processing middleware - Simulates asynchronous processing with delay


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000); // HTTP port
});

var app = builder.Build();


// Middleware 1: HTTPS Simulation Middleware
// Validates that the request contains a 'secure=true' query parameter to simulate HTTPS requirement.
// Returns 400 Bad Request if the secure parameter is not set to 'true'.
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

// Middleware 2: Input Validation Middleware
// Validates the 'input' query parameter to ensure it meets security requirements.
// Returns 400 Bad Request if the input is invalid or potentially malicious.
// Short-circuits the pipeline if validation fails.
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

// Middleware 3: Authorization Middleware
// Blocks access to the '/unauthorized' path.
// Returns 401 Unauthorized for requests to this specific route.
// Short-circuits the pipeline for unauthorized requests.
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

// Middleware 4: Async Request Processing Middleware
// Simulates asynchronous request processing with a 100ms delay.
// Writes a success message and sets the response status to 200 OK.
app.Use(async (context, next) =>
{
    await Task.Delay(100); 
    await context.Response.WriteAsync("Request processed asynchronously.");
    context.Response.StatusCode = 200;
    await next();
});

app.Run();
bool IsValidInput(string input)
{
    return !string.IsNullOrEmpty(input) || (input.All(char.IsLetterOrDigit)) && !input.Contains("<script>");
}


