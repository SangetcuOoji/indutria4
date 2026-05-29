using System;

namespace Dashboard
{
    public class SensorData
    {
        public double TempSupply { get; set; }
        public double TempReturn { get; set; }
        public double HotWaterTemp { get; set; }
        public double Pressure { get; set; }
        public double Flow { get; set; }
        public DateTime Timestamp { get; set; }
    }
}