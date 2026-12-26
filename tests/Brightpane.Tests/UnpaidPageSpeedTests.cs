using Microsoft.Extensions.DependencyInjection;

namespace Brightpane.Tests;

public class UnpaidPageSpeedTests : TestApp
{
    private readonly ReadCounter _database = new();

    protected override void Configure(IServiceCollection services) =>
        services.ConfigureDbContext<BrightpaneDb>(options => options.AddInterceptors(_database));

    // Counts rows, not seconds: the result is the same on a fast and on a slow computer.
    [Fact]
    public async Task Old_paid_invoices_do_not_make_the_page_read_more()
    {
        await Save(CustomersWithOneOpenInvoice(paidInvoicesEach: 1));
        var withLittleHistory = await RowsReadByOpeningThePage();

        await EmptyTables();
        await Save(CustomersWithOneOpenInvoice(paidInvoicesEach: 100));
        var withMuchHistory = await RowsReadByOpeningThePage();

        Assert.True(withMuchHistory == withLittleHistory,
            $"10 customers with 1 open invoice each. The page read {withLittleHistory} rows when each had 1 paid invoice, " +
            $"and {withMuchHistory} rows when each had 100.");
    }

    private async Task<int> RowsReadByOpeningThePage()
    {
        _database.Reset();
        Assert.Equal(10, (await OpenUnpaidPage()).Length);
        Assert.True(_database.Rows >= 10, "The counter saw no reads, so this test would prove nothing.");
        return _database.Rows;
    }

    private static Customer[] CustomersWithOneOpenInvoice(int paidInvoicesEach) =>
        Enumerable.Range(1, 10).Select(c => new Customer
        {
            Name = $"Customer {c}",
            Invoices =
            [
                .. Enumerable.Range(1, paidInvoicesEach).Select(_ => Invoice("2025-06-30", 40m, 40m)),
                Invoice("2026-01-31", 40m, 15m)
            ]
        }).ToArray();
}
