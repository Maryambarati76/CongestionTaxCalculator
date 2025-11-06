using CongestionTaxCalculator.Data;
using CongestionTaxCalculator.Models;

namespace CongestionTaxCalculator.Services
{
    public class EfTaxRuleProvider : ITaxRuleProvider
    {
        private readonly TaxDbContext _context;
        public EfTaxRuleProvider(TaxDbContext context) => _context = context;

        public CityConfig GetCityConfig() => _context.CityConfigs.First(c => c.City == "Gothenburg");

        public List<TaxRule> GetTaxRules() => _context.TaxRules
            .Where(r => r.City == "Gothenburg")
            .ToList();

        public bool IsTollFreeDate(DateTime date)
        {
            if (date.Month == 7) return true;
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                return true;

            var holidays = new List<DateTime>
            {
                new(2013,1,1),
                new(2013,3,29),
                new(2013,4,1),
                new(2013,5,1),
                new(2013,6,6),
                new(2013,12,25),
                new(2013,12,26)
            };

            return holidays.Contains(date.Date);
        }
    }
}