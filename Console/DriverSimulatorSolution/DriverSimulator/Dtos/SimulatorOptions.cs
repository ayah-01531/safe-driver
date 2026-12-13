using System;
using System.Collections.Generic;
using System.Text;

namespace DriverSimulator.Dtos
{
    public record SimulatorOptions(
     string BaseUrl,
    string Email,
    string Password,
    int VehicleId,
    string Profile,          
    int IntervalSeconds,
    int DurationSeconds,     
    string TripId,           
    string Token,            
    bool DryRun);

}
    
