namespace DeliveryService.Api.Data;

public class DeliveryRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public string Status { get; set; } = "Created";
    public List<ParcelRow> Parcels { get; set; } = new();
}