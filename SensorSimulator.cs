using System;

namespace Dashboard
{
    public class SensorSimulator
    {
        private Random rand = new Random();
        public SensorData Generate()
        {
            return new SensorData
            {
               TempSupply = 70 + rand.NextDouble() * 10,
                TempReturn = 50 + rand.NextDouble() * 10,
                HotWaterTemp = 50 + rand.NextDouble() * 10,
                Pressure = 2 + rand.NextDouble(),
                Flow = 10 + rand.NextDouble() * 5,
                Timestamp = DateTime.Now
            };
        }
    }
}