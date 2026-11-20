using System.Text.Json;
using CinemaBooking.Domain.Models;
using CinemaBooking.Domain.Reports;

namespace CinemaBooking.Domain.Services;

public class ReportService
{
    public static ScreeningReport MapToReport(string screeningId, Screening screening)
    {
        ArgumentNullException.ThrowIfNull(screening);

        int ticketsSold = screening.BookedTickets.Count;
        decimal revenue = ticketsSold * screening.TicketPrice;

        return new ScreeningReport(
            screeningId,
            screening.MovieTitle,
            screening.StartTime,
            ticketsSold,
            revenue);
    }

    public static async Task SaveReportsAsync(string filePath, IEnumerable<ScreeningReport> reports, bool writeIndented = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(reports);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = writeIndented
        };

        string json = JsonSerializer.Serialize(reports, options);
        await File.WriteAllTextAsync(filePath, json);
    }

    public static async Task<List<ScreeningReport>> LoadReportsAsync(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл отчёта по пути '{filePath}' не найден.");
        }

        string json = await File.ReadAllTextAsync(filePath);
        var reports = JsonSerializer.Deserialize<List<ScreeningReport>>(json);

        return reports ?? new List<ScreeningReport>();
    }
}