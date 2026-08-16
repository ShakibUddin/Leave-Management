using LeaveManagement.Data;
using LeaveManagement.DTOs;
using LeaveManagement.Repositories;
using LeaveManagement.Services;
using LeaveManagement.Mappings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// SERVICES
// ============================================================

// Add MVC Controllers.
// Controllers handle HTTP requests and return HTTP responses.
builder.Services.AddControllers();

// Enable endpoint metadata for Swagger.
builder.Services.AddEndpointsApiExplorer();

// Add Swagger/OpenAPI documentation.
builder.Services.AddSwaggerGen();

// Register Entity Framework Core and configure SQL Server.
// AppDbContext will be injected wherever it is required.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Register AutoMapper and tell it where our MappingProfile is.
builder.Services.AddAutoMapper(
    cfg => { },
    typeof(MappingProfile)
);

// Register repositories.
// Repositories are responsible for communicating with the database.
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<LeaveRequestRepository>();

// Register services.
// Services contain business logic and use repositories.
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<LeaveRequestService>();


// ============================================================
// BUILD APPLICATION
// ============================================================

var app = builder.Build();


// ============================================================
// MIDDLEWARE PIPELINE
// ============================================================

// Global exception handling.
//
// If an unexpected exception occurs anywhere further down
// the request pipeline, it will be caught here.
//
// Instead of exposing internal exception details to the client,
// we return a safe, consistent API response.
//
// Example:
//
// {
//     "success": false,
//     "message": "An unexpected error occurred.",
//     "data": null
// }
//
// In production, the actual exception should also be logged.
app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        context.Response.ContentType = "application/json";

        var response = new ApiResponse<object>
        {
            Success = false,
            Message = "An unexpected error occurred.",
            Data = null
        };

        await context.Response.WriteAsJsonAsync(response);
    });
});


// Swagger is enabled only in Development.
// This gives us the Swagger UI for testing our API.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();


// Map controller routes.
//
// For example:
//
// [Route("api/[controller]")]
//
// EmployeeController
//      ↓
// /api/Employee
//
// LeaveRequestController
//      ↓
// /api/LeaveRequest
app.MapControllers();


// Start the application.
app.Run();