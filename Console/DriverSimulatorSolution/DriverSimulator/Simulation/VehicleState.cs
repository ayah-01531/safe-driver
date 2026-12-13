using System;
using System.Collections.Generic;
using System.Text;

namespace DriverSimulator.Simulation
{

    public class VehicleState
    {
        private const double TimeScale = 20;
        public double Latitude { get; private set; } = 31.9539;   
        public double Longitude { get; private set; } = 35.9106;
        public double Heading { get; set; }                        
        public double Speed { get; set; } = 40;
        public double DistanceKm { get; private set; }

        public VehicleState(Random rng) => Heading = rng.NextDouble() * 360;

        public void Move(double seconds)
        {
            var km = Speed * seconds* TimeScale / 3600.0;
            var rad = Heading * Math.PI / 180;
            Latitude += km / 111.0 * Math.Cos(rad);
            Longitude += km / (111.0 * Math.Cos(Latitude * Math.PI / 180)) * Math.Sin(rad);
            DistanceKm += km;
        }
    }
}
