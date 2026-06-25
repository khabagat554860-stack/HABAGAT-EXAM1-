using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HABAGAT_EXAM1_
{
    public abstract class Vehicle
    {
        private string vehicleID;
        private bool isEngineActive;
        protected string modelName;

        public string VehicleID
        {
            get { return vehicleID; }
            set { vehicleID = value; }
        }

        public bool IsEngineActive
        {
            get { return isEngineActive; }
            set { isEngineActive = value; }
        }

        public string ModelName
        {
            get { return modelName; }
            set { modelName = value; }
        }
        private Engine engine;

        public Engine Engine
        {
            get { return engine; }
        }
        public List<CargoItem> CargoItems { get; set; }
        protected Vehicle(
    string id,
    string model,
    int horsepower,
    string fuelType)
        {
            vehicleID = id;
            modelName = model;

            engine = new Engine(horsepower, fuelType);

            CargoItems = new List<CargoItem>();
        }

        public abstract string ExecuteOperationalRoutine();
    }
}