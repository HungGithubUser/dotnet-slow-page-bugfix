using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Brightpane.Tests;

[CollectionDefinition("app", DisableParallelization = true)]
public class AppCollection;

/// <summary>The real app against the real PostgreSQL, with empty tables before each test.</summary>
[Collection("app")]
public abstract class TestApp : IAsyncLifetime
{
    protected WebApplicationFactory<Program> App = null!;
    protected HttpClient Browser = null!;

    public async Task InitializeAsync()
    {
        App = new WebApplicationFactory<Program>().WithWebHostBuilder(host => host.ConfigureServices(Configure));
        Browser = App.CreateClient();
        await InDb(db => db.Database.EnsureCreatedAsync());
        await EmptyTables();
    }

    protected Task EmptyTables() => InDb(db => db.Database.ExecuteSqlRawAsync(
        """TRUNCATE "Customers", "Invoices", "Payments" RESTART IDENTITY"""));

    public async Task DisposeAsync() => await App.DisposeAsync();

    protected virtual void Configure(IServiceCollection services) { }

    protected async Task InDb(Func<BrightpaneDb, Task> work)
    {
        await using var scope = App.Services.CreateAsyncScope();
        await work(scope.ServiceProvider.GetRequiredService<BrightpaneDb>());
    }

    protected Task Save(params Customer[] customers) => InDb(async db =>
    {
        db.AddRange(customers);
        await db.SaveChangesAsync();
    });

    protected static Invoice Invoice(string dueOn, decimal total, params decimal[] payments) => new()
    {
        DueOn = DateOnly.Parse(dueOn),
        Total = total,
        Payments = payments.Select(a => new Payment { ReceivedOn = DateOnly.Parse(dueOn), Amount = a }).ToList()
    };

    /// <summary>Opens /unpaid and returns each table row as "customer | invoices | owes | oldest due".</summary>
    protected async Task<string[]> OpenUnpaidPage()
    {
        var html = await Browser.GetStringAsync("/unpaid");
        return Regex.Matches(html, "<tr><td>(.*?)</td></tr>")
            .Select(m => WebUtility.HtmlDecode(m.Groups[1].Value.Replace("</td><td>", " | ")))
            .ToArray();
    }
}
