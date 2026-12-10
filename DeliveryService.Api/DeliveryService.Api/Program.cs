
using DeliveryService.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DeliveryDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// GET Ч список доставок ≥з посилками
app.MapGet("/deliveries", async (DeliveryDbContext db) =>
{
    var deliveries = await db.Deliveries
        .Include(d => d.Parcels)
        .ToListAsync();

    return Results.Ok(deliveries);
});

// GET Ч доставка за ID
app.MapGet("/deliveries/{id:guid}", async (Guid id, DeliveryDbContext db) =>
{
    var delivery = await db.Deliveries
        .Include(d => d.Parcels)
        .FirstOrDefaultAsync(d => d.Id == id);

    return delivery == null
        ? Results.NotFound()
        : Results.Ok(delivery);
});

// POST Ч створенн€ доставки
app.MapPost("/deliveries", async (
    CreateDeliveryRequest request,
    DeliveryDbContext db) =>
{
    if (request.CustomerId == Guid.Empty ||
        request.Parcels == null ||
        request.Parcels.Count == 0 ||
        request.Parcels.Any(p => p.Weight <= 0))
    {
        return Results.BadRequest();
    }

    var delivery = new DeliveryRow
    {
        CustomerId = request.CustomerId,
        Status = "Created",
        Parcels = request.Parcels.Select(p => new ParcelRow
        {
            Weight = p.Weight
        }).ToList()
    };

    db.Deliveries.Add(delivery);
    await db.SaveChangesAsync();

    return Results.Created($"/deliveries/{delivery.Id}", delivery);
});

// POST Ч завершенн€ доставки
app.MapPost("/deliveries/{id:guid}/complete",
    async (Guid id, DeliveryDbContext db) =>
    {
        var delivery = await db.Deliveries.FindAsync(id);

        if (delivery == null)
            return Results.NotFound();

        if (delivery.Status == "Completed")
            return Results.Conflict();

        delivery.Status = "Completed";
        await db.SaveChangesAsync();

        return Results.Ok(delivery);
    });

app.Run();

public record CreateDeliveryRequest(
    Guid CustomerId,
    List<CreateParcelRequest> Parcels);

public record CreateParcelRequest(decimal Weight);
