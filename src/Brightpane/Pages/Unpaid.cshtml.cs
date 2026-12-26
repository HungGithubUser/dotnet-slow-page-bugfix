using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Brightpane.Pages;

public record UnpaidRow(string Customer, int Invoices, decimal Owes, DateOnly OldestDue);

public class UnpaidModel(BrightpaneDb db) : PageModel
{
    public List<UnpaidRow> Rows { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var customers = await db.Customers
            .Include(c => c.Invoices.Where(i => i.Total > i.Payments.Sum(p => p.Amount)))
            .ThenInclude(i => i.Payments)
            .ToListAsync();

        foreach (var customer in customers)
        {
            var unpaid = customer.Invoices.Where(i => i.Total > i.Payments.Sum(p => p.Amount)).ToList();
            if (unpaid.Count == 0) continue;

            Rows.Add(new UnpaidRow(
                customer.Name,
                unpaid.Count,
                unpaid.Sum(i => i.Total - i.Payments.Sum(p => p.Amount)),
                unpaid.Min(i => i.DueOn)));
        }

        Rows = Rows.OrderBy(r => r.OldestDue).ThenBy(r => r.Customer, StringComparer.Ordinal).ToList();
    }
}
