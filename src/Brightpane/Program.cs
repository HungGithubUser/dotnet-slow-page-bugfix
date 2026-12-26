using Brightpane;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<BrightpaneDb>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Brightpane")));

var app = builder.Build();
app.MapRazorPages();

app.MapPost("/invoices/{id:int}/payments", async (int id, NewPayment payment, BrightpaneDb db) =>
{
    if (payment.Amount <= 0) return Results.BadRequest("The amount must be more than zero.");
    if (!await db.Invoices.AnyAsync(i => i.Id == id)) return Results.NotFound();

    db.Payments.Add(new Payment { InvoiceId = id, ReceivedOn = payment.ReceivedOn, Amount = payment.Amount });
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public record NewPayment(DateOnly ReceivedOn, decimal Amount);
public partial class Program;
