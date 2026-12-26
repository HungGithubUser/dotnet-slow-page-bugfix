using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Brightpane.Tests;

/// <summary>
/// Not a pass/fail test: opens /unpaid with 1 and with 8 years of invented invoices and writes down what it cost.
/// Run it with "docker compose run --rm --build measure".
/// </summary>
[Trait("Category", "Measure")]
public class Measure : TestApp
{
    private readonly ReadCounter _database = new();

    protected override void Configure(IServiceCollection services) =>
        services.ConfigureDbContext<BrightpaneDb>(options => options.AddInterceptors(_database));

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    public async Task Open_the_page(int years)
    {
        await InDb(db => InventedInvoices(db, years * 26));
        await Browser.GetStringAsync("/unpaid"); // the first request also starts the app; it does not count

        var times = new List<double>();
        var html = "";
        var rows = 0;
        long memory = 0;
        for (var i = 0; i < 11; i++)
        {
            _database.Reset();
            var before = GC.GetTotalAllocatedBytes(precise: true);
            var watch = Stopwatch.StartNew();
            html = await Browser.GetStringAsync("/unpaid");
            times.Add(watch.Elapsed.TotalMilliseconds);
            rows = _database.Rows;
            memory = GC.GetTotalAllocatedBytes(precise: true) - before;
        }
        times.Sort();

        // Five people open the page at the same moment, five times over.
        var busy = new List<double>();
        for (var i = 0; i < 5; i++)
            busy.AddRange(await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Task.Run(async () =>
            {
                var watch = Stopwatch.StartNew();
                await Browser.GetStringAsync("/unpaid");
                return watch.Elapsed.TotalMilliseconds;
            }))));
        busy.Sort();

        var page = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(html)))[..12];
        await File.AppendAllTextAsync("/tmp/measure.txt",
            $"{years} year(s): median {times[5]:0} ms, slowest {times[10]:0} ms, " +
            $"5 people at once: median {busy[12]:0} ms, slowest {busy[24]:0} ms, " +
            $"{rows} rows read, {memory / 1_000_000.0:0.0} MB of memory allocated, page {page}\n");
    }

    /// <summary>
    /// 1,200 customers with an invoice every two weeks. Old invoices are paid, some in two parts, some
    /// with too much; a few were never paid. The newest invoice of every 5th customer is open; every 10th paid a part of it.
    /// </summary>
    private static async Task InventedInvoices(BrightpaneDb db, int count)
    {
        db.Database.SetCommandTimeout(120);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Customers" ("Name") SELECT 'Customer ' || c FROM generate_series(1, 1200) c;

            INSERT INTO "Invoices" ("CustomerId", "DueOn", "Total")
            SELECT c, date '2026-11-30' - 14 * m, 25 + (c % 40) + 0.35 * (m % 3)
            FROM generate_series({count} - 1, 0, -1) m, generate_series(1, 1200) c;

            INSERT INTO "Payments" ("InvoiceId", "ReceivedOn", "Amount")
            SELECT "Id", "DueOn", CASE WHEN "Id" % 7 = 0 THEN 10 WHEN "Id" % 50 = 0 THEN "Total" + 5 ELSE "Total" END
            FROM "Invoices" WHERE ("DueOn" < date '2026-11-30' OR "CustomerId" % 5 <> 0) AND "Id" % 997 <> 0;

            INSERT INTO "Payments" ("InvoiceId", "ReceivedOn", "Amount")
            SELECT "Id", "DueOn" + 9, "Total" - 10
            FROM "Invoices" WHERE "Id" % 7 = 0 AND ("DueOn" < date '2026-11-30' OR "CustomerId" % 5 <> 0);

            INSERT INTO "Payments" ("InvoiceId", "ReceivedOn", "Amount")
            SELECT "Id", "DueOn", 12.50
            FROM "Invoices" WHERE "DueOn" = date '2026-11-30' AND "CustomerId" % 10 = 0;

            ANALYZE;
            """);
    }
}
