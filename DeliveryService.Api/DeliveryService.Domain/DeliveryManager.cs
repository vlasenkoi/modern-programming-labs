namespace DeliveryService.Domain;

public class DeliveryManager
{
    private readonly List<Delivery> _deliveries = new();

    public List<Delivery> GetAll()
        => _deliveries;

    public Delivery? GetById(Guid id)
        => _deliveries.FirstOrDefault(d => d.Id == id);

    public Delivery Create(string recipient, string address)
    {
        var delivery = new Delivery
        {
            Recipient = recipient,
            Address = address
        };

        _deliveries.Add(delivery);
        return delivery;
    }

    public bool Complete(Guid id)
    {
        var delivery = GetById(id);

        if (delivery == null || delivery.Status == "Completed")
            return false;

        delivery.Status = "Completed";
        return true;
    }
}