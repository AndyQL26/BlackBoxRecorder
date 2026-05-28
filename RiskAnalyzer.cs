public class RiskAnalyzer
{
    public int CalculateRisk(Aircraft aircraft)
    {
        int risk = 0;

        if (aircraft.Altitude < 1000)
            risk += 2;

        if (aircraft.Speed > 900)
            risk += 2;

        if (aircraft.Fuel < 20)
            risk += 2;

        if (aircraft.Temperature > 100)
            risk += 2;

        if (aircraft.TurbulenceLevel == "HIGH")
            risk += 2;

        if (aircraft.EngineFailure)
            risk += 4;

        if (aircraft.OxygenFailure)
            risk += 2;

        if (aircraft.NavigationFailure)
            risk += 2;

        return risk;
    }

    public string GetRiskLevel(int risk)
    {
        if (risk == 0)
            return "Stable";

        if (risk <= 3)
            return "Moderate Risk";

        if (risk <= 6)
            return "High Risk";

        return "Critical Emergency";
    }
}