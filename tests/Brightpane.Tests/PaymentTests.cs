using System.Net;
using System.Net.Http.Json;

namespace Brightpane.Tests;

public class PaymentTests : TestApp
{
    [Fact]
    public async Task After_the_last_payment_the_customer_leaves_the_list()
    {
        await Save(new Customer { Name = "Corner Bakery", Invoices = [Invoice("2026-01-31", 40m, 10m)] });

        var response = await Browser.PostAsJsonAsync("/invoices/1/payments", new { receivedOn = "2026-02-03", amount = 30m });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await OpenUnpaidPage());
    }

    [Fact]
    public async Task A_payment_of_zero_is_refused()
    {
        await Save(new Customer { Name = "Corner Bakery", Invoices = [Invoice("2026-01-31", 40m)] });

        var response = await Browser.PostAsJsonAsync("/invoices/1/payments", new { receivedOn = "2026-02-03", amount = 0m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task A_payment_for_an_unknown_invoice_is_refused()
    {
        var response = await Browser.PostAsJsonAsync("/invoices/999/payments", new { receivedOn = "2026-02-03", amount = 30m });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
