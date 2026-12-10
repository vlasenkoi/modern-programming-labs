
using DeliveryService.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DeliveryManager>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// GET Ч список доставок
app.MapGet("/deliveries", (DeliveryManager manager) =>
{
    return Results.Ok(manager.GetAll());
});

// GET Ч доставка за ID
app.MapGet("/deliveries/{id:guid}", (Guid id, DeliveryManager manager) =>
{
    var delivery = manager.GetById(id);

    return delivery == null
        ? Results.NotFound()
        : Results.Ok(delivery);
});

// POST Ч створенн€ доставки
app.MapPost("/deliveries", (CreateDeliveryRequest request,
    DeliveryManager manager) =>
{
    if (string.IsNullOrWhiteSpace(request.Recipient) ||
        string.IsNullOrWhiteSpace(request.Address))
    {
        return Results.BadRequest();
    }

    var delivery = manager.Create(
        request.Recipient,
        request.Address);

    return Results.Created(
        $"/deliveries/{delivery.Id}", delivery);
});

// POST Ч завершенн€ доставки
app.MapPost("/deliveries/{id:guid}/complete",
    (Guid id, DeliveryManager manager) =>
    {
        var delivery = manager.GetById(id);

        if (delivery == null)
            return Results.NotFound();

        if (delivery.Status == "Completed")
            return Results.Conflict();

        manager.Complete(id);

        return Results.Ok(delivery);
    });

app.Run();

public record CreateDeliveryRequest(
    string Recipient,
    string Address);
