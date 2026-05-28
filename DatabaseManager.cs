using Microsoft.Data.Sqlite;

public class DatabaseManager
{
    private string connectionString = "Data Source=blackbox_reports.db";

    public DatabaseManager()
    {
        CreateDatabase();
    }

    private void CreateDatabase()
    {
        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        string tableCommand = @"
        CREATE TABLE IF NOT EXISTS Reports (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            AircraftModel TEXT,
            FinalAltitude INTEGER,
            FinalSpeed INTEGER,
            Fuel INTEGER,
            Temperature INTEGER,
            Turbulence TEXT,
            RiskLevel TEXT,
            EventCount INTEGER,
            ReportDate TEXT
        );";

        using SqliteCommand command = new SqliteCommand(tableCommand, connection);
        command.ExecuteNonQuery();
    }

    public void SaveReport(
        Aircraft aircraft,
        string riskLevel,
        int eventCount)
    {
        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        string insertCommand = @"
        INSERT INTO Reports
        (
            AircraftModel,
            FinalAltitude,
            FinalSpeed,
            Fuel,
            Temperature,
            Turbulence,
            RiskLevel,
            EventCount,
            ReportDate
        )
        VALUES
        (
            @AircraftModel,
            @FinalAltitude,
            @FinalSpeed,
            @Fuel,
            @Temperature,
            @Turbulence,
            @RiskLevel,
            @EventCount,
            @ReportDate
        );";

        using SqliteCommand command = new SqliteCommand(insertCommand, connection);

        command.Parameters.AddWithValue("@AircraftModel", aircraft.Model);
        command.Parameters.AddWithValue("@FinalAltitude", aircraft.Altitude);
        command.Parameters.AddWithValue("@FinalSpeed", aircraft.Speed);
        command.Parameters.AddWithValue("@Fuel", aircraft.Fuel);
        command.Parameters.AddWithValue("@Temperature", aircraft.Temperature);
        command.Parameters.AddWithValue("@Turbulence", aircraft.TurbulenceLevel);
        command.Parameters.AddWithValue("@RiskLevel", riskLevel);
        command.Parameters.AddWithValue("@EventCount", eventCount);
        command.Parameters.AddWithValue("@ReportDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        command.ExecuteNonQuery();
    }
}