namespace CinemaBooking.Domain.Models;

public class Ticket
{
    public string Id { get; }
    public int Row { get; }
    public int Seat { get; }
    public decimal Price { get; }

    public Ticket(string id, int row, int seat, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id, nameof(id));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(row, nameof(row));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seat, nameof(seat));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price, nameof(price));

        Id = id;
        Row = row;
        Seat = seat;
        Price = price;
    }
}