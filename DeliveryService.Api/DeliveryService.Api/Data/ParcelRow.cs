namespace DeliveryService.Api.Data;

public class ParcelRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DeliveryRowId { get; set; }
    public decimal Weight { get; set; }

    public DeliveryRow? Delivery { get; set; }
}