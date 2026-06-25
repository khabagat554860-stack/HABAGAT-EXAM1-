using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HABAGAT_EXAM1_
{
    public class DeliveryVan : Vehicle
    {
        public bool HasRefrigeration { get; set; }

        public DeliveryVan(
            string id,
            string model,
            int horsepower,
            string fuelType,
            bool hasRefrigeration)
            : base(id, model, horsepower, fuelType)
        {
            HasRefrigeration = hasRefrigeration;
        }

        public override string ExecuteOperationalRoutine()
        {
            if (HasRefrigeration)
            {
                return $"Delivery Van {VehicleID}: Refrigeration Active. Climate Monitoring Running.";
            }
            else
            {
                return $"Delivery Van {VehicleID}: Standard Delivery Mode Active.";
            }
        }
    }
}
