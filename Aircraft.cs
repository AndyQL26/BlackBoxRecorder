public class Aircraft
{
    public string Model { get; private set; }
    public int Altitude { get; private set; }
    public int Speed { get; private set; }

    public int Fuel { get; private set; }
    public int Temperature { get; private set; }
    public string TurbulenceLevel { get; private set; }

    public bool EngineFailure { get; private set; }
    public bool OxygenFailure { get; private set; }
    public bool NavigationFailure { get; private set; }

    public Aircraft(string model, int altitude, int speed)
    {
        Model = model;
        Altitude = altitude;
        Speed = speed;
        Fuel = 100;
        Temperature = 65;
        TurbulenceLevel = "LOW";
    }

    public void ChangeAltitude(int newAltitude)
    {
        Altitude = newAltitude;
    }

    public void ChangeSpeed(int newSpeed)
    {
        Speed = newSpeed;
    }

    public void DecreaseFuel()
    {
        if (Fuel > 0)
            Fuel--;
    }

    public void ChangeTemperature(int amount)
    {
        Temperature += amount;
    }

    public void SetTurbulence(string level)
    {
        TurbulenceLevel = level;
    }

    public void ReportFailure(string failureType)
    {
        switch (failureType.ToLower())
        {
            case "engine":
                EngineFailure = true;
                break;

            case "oxygen":
                OxygenFailure = true;
                break;

            case "navigation":
                NavigationFailure = true;
                break;
        }
    }
    public Aircraft(AircraftType type)
{
    Model = type.Model;
    Altitude = type.StartingAltitude;
    Speed = type.StartingSpeed;
    Fuel = type.StartingFuel;
    Temperature = type.StartingTemperature;
    TurbulenceLevel = "LOW";
}
}