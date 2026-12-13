using DriverSimulator.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriverSimulator.Dtos
{
    public record DrivingEvent( EventType Type,Severity Severity,double Speed, double Latitude, double Longitude, DateTime Time);
}
