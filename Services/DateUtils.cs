using CongestionTaxCalculator.Models;

namespace CongestionTaxCalculator.Services
{
    public static class DateUtils
    {
        public static bool IsExemptVehicle(VehicleType vehicleType)
        {
            return vehicleType != VehicleType.Car;
        }
    }
}