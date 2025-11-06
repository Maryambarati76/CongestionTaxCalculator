using CongestionTaxCalculator.Models;

namespace CongestionTaxCalculator.Services
{
    public class TaxCalculator
    {
        private readonly ITaxRuleProvider _ruleProvider;

        public TaxCalculator(ITaxRuleProvider ruleProvider)
        {
            _ruleProvider = ruleProvider;
        }

        public int GetTax(VehicleType vehicleType, List<DateTime> dates)
        {
            if (DateUtils.IsExemptVehicle(vehicleType)) return 0;

            dates = dates.OrderBy(d => d).ToList();
            int totalTax = 0;
            DateTime intervalStart = dates.First();
            int tempTax = GetTaxForTime(intervalStart);

            foreach (var date in dates.Skip(1))
            {
                double minutesDiff = (date - intervalStart).TotalMinutes;
                int currentTax = GetTaxForTime(date);

                if (minutesDiff <= 60)
                {
                    if (currentTax > tempTax)
                        tempTax = currentTax;
                }
                else
                {
                    totalTax += tempTax;
                    intervalStart = date;
                    tempTax = currentTax;
                }
            }

            totalTax += tempTax;
            int dailyMax = _ruleProvider.GetCityConfig().MaxDailyTax;
            return Math.Min(totalTax, dailyMax);
        }

        private int GetTaxForTime(DateTime date)
        {
            if (_ruleProvider.IsTollFreeDate(date)) return 0;

            var rules = _ruleProvider.GetTaxRules();
            var rule = rules.FirstOrDefault(r => date.TimeOfDay >= r.StartTime && date.TimeOfDay <= r.EndTime);
            return rule?.Amount ?? 0;
        }
    }
}