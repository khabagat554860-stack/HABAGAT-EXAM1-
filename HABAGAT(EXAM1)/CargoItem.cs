using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HABAGAT_EXAM1_
{
    public class CargoItem
    {
        public double Weight { get; set; }

        public string TrackingNumber { get; set; }

        public CargoItem(double weight, string trackingNumber)
        {
            Weight = weight;
            TrackingNumber = trackingNumber;
        }
    }
}
