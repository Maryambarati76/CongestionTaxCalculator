using System.ComponentModel.DataAnnotations;

namespace CongestionTaxCalculator.Models
{
    public class TaxRule
    {
        [Key]
        public int Id { get; set; }
        public string City { get; set; } = "";
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int Amount { get; set; }
    }
}