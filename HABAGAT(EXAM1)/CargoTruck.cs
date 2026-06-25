using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HABAGAT_EXAM1_
{
    public class CargoTruck : Vehicle
    {
        public double MaxPayloadCapacity { get; set; }

        public CargoTruck(
            string id,
            string model,
            int horsepower,
            string fuelType,
            double maxPayloadCapacity)
            : base(id, model, horsepower, fuelType)
        {
            MaxPayloadCapacity = maxPayloadCapacity;
        }

        public override string ExecuteOperationalRoutine()
        {
            return $"Cargo Truck {VehicleID}: " +
                   $"Payload Verified. " +
                   $"Max Capacity = {MaxPayloadCapacity} kg";
        }
    }
}
