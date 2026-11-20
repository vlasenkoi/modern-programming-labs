namespace CinemaBooking.Domain.Reports;

/// <summary>
/// DTO-модель для экспорта отчёта о сеансе кинотеатра (Вариант 4).
/// </summary>
public sealed record ScreeningReport(
    string ScreeningId,
    string MovieTitle,
    DateTime StartsAt,
    int TicketsSold,
    decimal Revenue);