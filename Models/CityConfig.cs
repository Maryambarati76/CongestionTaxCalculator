using System.ComponentModel.DataAnnotations;

namespace CongestionTaxCalculator.Models
{
    public class CityConfig
    {
        [Key]
        public int Id { get; set; }
        public string City { get; set; } = "";
        public int MaxDailyTax { get; set; }
    }
}