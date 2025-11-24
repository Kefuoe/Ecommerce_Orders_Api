using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OrdersApi.Contracts;
using OrdersApi.Data;
using OrdersApi.interfaces;
using OrdersApi.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Persistence: SQL Server ---
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// --- Caching ---
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddScoped<OrdersApi.interfaces.ICache, HybridCache>();

// --- Messaging ---
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("RabbitMq"));
    });
});

// --- Application services ---
builder.Services.AddScoped<IOrderService, OrderService>();

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Orders API", Version = "v1" }));

builder.Services.AddProblemDetails();

//--- API Versioning ---
builder.Services.AddApiVersioning(options =>
{
    // Assume default version if none specified
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);

    // Report versions in response headers
    options.ReportApiVersions = true;
});

var app = builder.Build();

// --- DB migration + seeding ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    await db.Database.MigrateAsync();
    if (!await db.Orders.AnyAsync())
    {
        db.SeedSampleData();
    }
}

// --- Middleware ---
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Orders API v1");
});

var logger = app.Logger;

var v1 = app.MapGroup("/api/v1/orders").WithTags("Orders v1");

// CREATE
v1.MapPost("/", async Task<IResult> (
    CreateOrderRequest req,
    IOrderService service,
    CancellationToken ct) =>
{
    try
    {
        var dto = await service.CreateOrderAsync(req, ct);
        return Results.Created($"/api/v1/orders/{dto.Id}", dto);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// GET by id
v1.MapGet("/{id:int}", async Task<IResult> (
    int id, IOrderService service, CancellationToken ct) =>
{
    var dto = await service.GetOrderAsync(id, ct);
    return dto is null ? Results.NotFound() : Results.Ok(dto);
});

// LIST
v1.MapGet("/", async Task<IResult> (
    IOrderService service, CancellationToken ct) =>
{
    var list = await service.ListOrdersAsync(ct);
    return Results.Ok(list);
});

// UPDATE
v1.MapPut("/{id:int}", async Task<IResult> (
    int id, UpdateOrderRequest req, IOrderService service, CancellationToken ct) =>
{
    try
    {
        var dto = await service.UpdateOrderAsync(id, req, ct);
        return dto is null ? Results.NotFound() : Results.Ok(dto);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// DELETE
v1.MapDelete("/{id:int}", async Task<IResult> (
    int id, IOrderService service, CancellationToken ct) =>
{
    var deleted = await service.DeleteOrderAsync(id, ct);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();

public partial class Program { }
