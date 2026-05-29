namespace Dashboard
{
    public class AnalysisResult
    {
        public bool Warning { get; set; }
        public bool Critical { get; set; }
        public string Message { get; set; }
    }

    public class Analyzer
    {
        public AnalysisResult Analyze(SensorData d)
        {
            var result = new AnalysisResult
            {
                Warning = false,
                Critical = false,
                Message = "Норма"
            };

            if (d.HotWaterTemp < 55)
            {
                result.Warning = true;
                result.Message = "Низкая температура ГВС";
            }

            if (d.Pressure < 2.5)
            {
                result.Critical = true;
                result.Message = "КРИТИЧЕСКОЕ ДАВЛЕНИЕ";
            }

            return result;
        }
    }
}