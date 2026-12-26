using Microsoft.EntityFrameworkCore;

namespace Brightpane;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Invoice> Invoices { get; set; } = [];
}

public class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateOnly DueOn { get; set; }
    public decimal Total { get; set; }
    public List<Payment> Payments { get; set; } = [];
}

public class Payment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public DateOnly ReceivedOn { get; set; }
    public decimal Amount { get; set; }
}

public class BrightpaneDb(DbContextOptions<BrightpaneDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HavePrecision(10, 2);
}
