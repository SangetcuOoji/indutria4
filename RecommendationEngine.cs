using System.Collections.Generic;

namespace Dashboard
{
    public class RecommendationEngine
    {
        public List<string> GetRecommendations(AnalysisResult result, bool risk)
        {
            var list = new List<string>();
            if (result.Critical)
                list.Add("СРОЧНО: проверить давление");
            if (result.Warning)
                list.Add("Проверить теплообменник");
            if (risk)
                list.Add("Профилактический осмотр");
            if (list.Count == 0)
                list.Add("Система работает нормально");
            return list;
        }
    }
}