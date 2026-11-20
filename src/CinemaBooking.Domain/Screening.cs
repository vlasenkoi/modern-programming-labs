using CinemaBooking.Domain.Exceptions;

namespace CinemaBooking.Domain.Models;

public class Screening
{
    private readonly List<Ticket> _bookedTickets = new();

    public string MovieTitle { get; }
    public Hall Hall { get; }
    public DateTime StartTime { get; }
    public decimal TicketPrice { get; }

    public IReadOnlyCollection<Ticket> BookedTickets => _bookedTickets.AsReadOnly();

    public event EventHandler<Ticket>? TicketPurchased;

    public Screening(string movieTitle, Hall hall, DateTime startTime, decimal ticketPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(movieTitle, nameof(movieTitle));
        ArgumentNullException.ThrowIfNull(hall, nameof(hall));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ticketPrice, nameof(ticketPrice));

        MovieTitle = movieTitle;
        Hall = hall;
        StartTime = startTime;
        TicketPrice = ticketPrice;
    }

    public Ticket BookSeat(int row, int seat)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(row, nameof(row));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seat, nameof(seat));

        if (!Hall.IsSeatValid(row, seat))
        {
            throw new ArgumentOutOfRangeException(
                nameof(seat),
                $"Место (Ряд: {row}, Место: {seat}) отсутствует в зале {Hall.Name}.");
        }

        if (DateTime.Now >= StartTime)
        {
            throw new InvalidOperationException("Невозможно забронировать билет: сеанс уже начался.");
        }

        if (_bookedTickets.Any(t => t.Row == row && t.Seat == seat))
        {
            throw new DomainRuleViolationException($"Место (Ряд: {row}, Место: {seat}) уже занято!");
        }

        var ticket = new Ticket(Guid.NewGuid().ToString()[..8], row, seat, TicketPrice);
        _bookedTickets.Add(ticket);

        TicketPurchased?.Invoke(this, ticket);

        return ticket;
    }
}