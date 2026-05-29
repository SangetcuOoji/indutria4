using System.Collections.Generic;
using System.Linq;

















































namespace Dashboard
{
    public class Predictor
    {
        public bool IsRiskIncreasing(List<SensorData> history)
        {
            if (history.Count < 5) return false;
            var last = history.Skip(history.Count - 5).ToList();
            double avg = last.Average(x => x.HotWaterTemp);
            return avg < 55;
        }
    }
}




