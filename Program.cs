using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using UTS_IF133_1003240046.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Konfigurasi Entity Framework Core + SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=inventory.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Konfigurasi Controllers, ProblemDetails, & Swagger/OpenAPI
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Centralized / Global Error Handling
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        logger.LogError(exception, "Unhandled exception occurred for {Method} {Path}",
            context.Request.Method, context.Request.Path);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        await Results.Problem(
            title: "Internal Server Error",
            detail: "Terjadi kesalahan internal pada server. Silakan hubungi administrator.",
            statusCode: StatusCodes.Status500InternalServerError,
            instance: context.Request.Path)
            .ExecuteAsync(context);
    });
});

// 4. Swagger UI untuk dokumentasi & pengujian API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
