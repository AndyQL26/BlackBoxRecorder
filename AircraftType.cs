public class AircraftType
{
    public string Model { get; set; }
    public int StartingAltitude { get; set; }
    public int StartingSpeed { get; set; }
    public int StartingFuel { get; set; }
    public int StartingTemperature { get; set; }

    public AircraftType(string model, int altitude, int speed, int fuel, int temperature)
    {
        Model = model;
        StartingAltitude = altitude;
        StartingSpeed = speed;
        StartingFuel = fuel;
        StartingTemperature = temperature;
    }

    public override string ToString()
    {
        return Model;
    }
}