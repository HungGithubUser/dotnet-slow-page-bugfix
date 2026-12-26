namespace Brightpane.Tests;

public class UnpaidPageTests : TestApp
{
    [Fact]
    public async Task Without_customers_the_list_is_empty() =>
        Assert.Empty(await OpenUnpaidPage());

    [Fact]
    public async Task A_customer_who_paid_everything_is_not_listed()
    {
        await Save(new Customer { Name = "Corner Bakery", Invoices = [Invoice("2026-01-31", 40m, 40m)] });

        Assert.Empty(await OpenUnpaidPage());
    }

    [Fact]
    public async Task A_part_payment_leaves_the_rest_on_the_list()
    {
        await Save(new Customer { Name = "Corner Bakery", Invoices = [Invoice("2026-01-31", 40m, 10m, 5.55m)] });

        Assert.Equal(["Corner Bakery | 1 | 24.45 | 2026-01-31"], await OpenUnpaidPage());
    }

    [Fact]
    public async Task Several_unpaid_invoices_are_added_up_and_the_oldest_date_is_shown()
    {
        await Save(new Customer
        {
            Name = "Corner Bakery",
            Invoices = [Invoice("2026-03-31", 40m), Invoice("2026-01-31", 42.50m), Invoice("2026-02-28", 40m, 40m)]
        });

        Assert.Equal(["Corner Bakery | 2 | 82.50 | 2026-01-31"], await OpenUnpaidPage());
    }

    [Fact]
    public async Task Too_much_paid_on_one_invoice_does_not_pay_another()
    {
        await Save(new Customer
        {
            Name = "Corner Bakery",
            Invoices = [Invoice("2026-01-31", 40m, 50m), Invoice("2026-02-28", 40m)]
        });

        Assert.Equal(["Corner Bakery | 1 | 40.00 | 2026-02-28"], await OpenUnpaidPage());
    }

    [Fact]
    public async Task The_oldest_debt_comes_first_then_the_name()
    {
        await Save(
            new Customer { Name = "Oak Dental", Invoices = [Invoice("2026-02-28", 60m)] },
            new Customer { Name = "Corner Bakery", Invoices = [Invoice("2026-02-28", 40m)] },
            new Customer { Name = "Villa Rosa", Invoices = [Invoice("2026-01-31", 25m)] });

        Assert.Equal(
            ["Villa Rosa | 1 | 25.00 | 2026-01-31", "Corner Bakery | 1 | 40.00 | 2026-02-28", "Oak Dental | 1 | 60.00 | 2026-02-28"],
            await OpenUnpaidPage());
    }
}
