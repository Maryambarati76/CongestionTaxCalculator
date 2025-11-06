using Microsoft.EntityFrameworkCore;
using CongestionTaxCalculator.Data;
using CongestionTaxCalculator.Models;
using CongestionTaxCalculator.Services;

var options = new DbContextOptionsBuilder<TaxDbContext>()
    .UseSqlServer("Server=.\\SQLEXPRESS;Database=CongestionTaxDb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;")
    .Options;


using var context = new TaxDbContext(options);
context.Database.EnsureCreated();
SeedData.Initialize(context);

var provider = new EfTaxRuleProvider(context);
var calculator = new TaxCalculator(provider);

var dates = new List<DateTime>
{
    DateTime.Parse("2013-02-08 06:27:00"),
    DateTime.Parse("2013-02-08 15:47:00"),
    DateTime.Parse("2013-02-08 16:48:00"),
    DateTime.Parse("2013-02-08 17:49:00")
};

int totalTax = calculator.GetTax(VehicleType.Car, dates);
Console.WriteLine($"Total tax: {totalTax} SEK");
