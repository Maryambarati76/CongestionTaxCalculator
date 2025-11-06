using CongestionTaxCalculator.Models;

namespace CongestionTaxCalculator.Data
{
    public static class SeedData
    {
        public static void Initialize(TaxDbContext context)
        {
            if (context.TaxRules.Any()) return;

            context.CityConfigs.Add(new CityConfig { City = "Gothenburg", MaxDailyTax = 60 });

            context.TaxRules.AddRange(
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("06:00"), EndTime = TimeSpan.Parse("06:29"), Amount = 8 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("06:30"), EndTime = TimeSpan.Parse("06:59"), Amount = 13 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("07:00"), EndTime = TimeSpan.Parse("07:59"), Amount = 18 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("08:00"), EndTime = TimeSpan.Parse("08:29"), Amount = 13 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("08:30"), EndTime = TimeSpan.Parse("14:59"), Amount = 8 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("15:00"), EndTime = TimeSpan.Parse("15:29"), Amount = 13 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("15:30"), EndTime = TimeSpan.Parse("16:59"), Amount = 18 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("17:00"), EndTime = TimeSpan.Parse("17:59"), Amount = 13 },
                new TaxRule { City = "Gothenburg", StartTime = TimeSpan.Parse("18:00"), EndTime = TimeSpan.Parse("18:29"), Amount = 8 }
            );

            context.SaveChanges();
        }
    }
}