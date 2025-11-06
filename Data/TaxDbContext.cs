using Microsoft.EntityFrameworkCore;
using CongestionTaxCalculator.Models;

namespace CongestionTaxCalculator.Data
{
    public class TaxDbContext : DbContext
    {
        public DbSet<TaxRule> TaxRules => Set<TaxRule>();
        public DbSet<CityConfig> CityConfigs => Set<CityConfig>();

        public TaxDbContext(DbContextOptions<TaxDbContext> options) : base(options) { }
    }
}