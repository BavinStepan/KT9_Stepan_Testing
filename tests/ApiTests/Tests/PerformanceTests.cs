using System.Diagnostics;
using System.Globalization;
using System.Text;
using ApiTests.Infrastructure;
using Xunit.Abstractions;

namespace ApiTests.Tests;

public sealed class PerformanceTests
{
    private const int Iterations = 10;

    private readonly ITestOutputHelper _output;

    public PerformanceTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public async Task MeasureResponseTime_ForLoginAndNotesList()
    {
        using var client = new NotesApiClient();
        var loginTimes = new List<double>();
        var notesTimes = new List<double>();
        var token = string.Empty;

        for (var i = 0; i < Iterations; i++)
        {
            loginTimes.Add(await MeasureAsync(async () =>
            {
                var response = await client.LoginAsync(TestUserFactory.DefaultEmail, TestUserFactory.DefaultPassword);
                token = response.Data?.Data?.Token ?? string.Empty;
            }));

            client.Authorize(token);

            notesTimes.Add(await MeasureAsync(async () => await client.GetNotesAsync()));
        }

        WriteReport("login", loginTimes);
        WriteReport("notes-list", notesTimes);
    }

    private static async Task<double> MeasureAsync(Func<Task> action)
    {
        var stopwatch = Stopwatch.StartNew();
        await action();
        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private void WriteReport(string operation, List<double> samples)
    {
        var ordered = samples.OrderBy(value => value).ToList();
        var average = Math.Round(ordered.Average(), 1);
        var median = Math.Round(ordered[ordered.Count / 2], 1);
        var p95 = Math.Round(ordered[(int)Math.Ceiling(ordered.Count * 0.95) - 1], 1);
        var min = Math.Round(ordered.First(), 1);
        var max = Math.Round(ordered.Last(), 1);

        _output.WriteLine($"{operation}: avg={average}ms median={median}ms p95={p95}ms min={min}ms max={max}ms");

        var directory = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "api");
        Directory.CreateDirectory(directory);

        var file = Path.Combine(directory, "metrics-api.csv");
        var builder = new StringBuilder();

        if (!File.Exists(file))
        {
            builder.AppendLine("timestamp;operation;avg_ms;median_ms;p95_ms;min_ms;max_ms;samples");
        }

        var line = string.Join(';',
            DateTime.UtcNow.ToString("s", CultureInfo.InvariantCulture),
            operation,
            average.ToString(CultureInfo.InvariantCulture),
            median.ToString(CultureInfo.InvariantCulture),
            p95.ToString(CultureInfo.InvariantCulture),
            min.ToString(CultureInfo.InvariantCulture),
            max.ToString(CultureInfo.InvariantCulture),
            string.Join('|', ordered.Select(value => Math.Round(value, 1).ToString(CultureInfo.InvariantCulture))));

        builder.AppendLine(line);
        File.AppendAllText(file, builder.ToString());
    }
}
