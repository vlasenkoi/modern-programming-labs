namespace CinemaBooking.Domain.Models;

public class Hall
{
    public string Name { get; }
    public int TotalRows { get; }
    public int SeatsPerRow { get; }

    public Hall(string name, int totalRows, int seatsPerRow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalRows, nameof(totalRows));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seatsPerRow, nameof(seatsPerRow));

        Name = name;
        TotalRows = totalRows;
        SeatsPerRow = seatsPerRow;
    }

    public bool IsSeatValid(int row, int seat)
    {
        return row > 0 && row <= TotalRows && seat > 0 && seat <= SeatsPerRow;
    }
}