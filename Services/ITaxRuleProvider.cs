using CongestionTaxCalculator.Models;

namespace CongestionTaxCalculator.Services
{
    public interface ITaxRuleProvider
    {
        CityConfig GetCityConfig();
        List<TaxRule> GetTaxRules();
        bool IsTollFreeDate(DateTime date);
    }
}