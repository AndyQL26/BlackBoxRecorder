using System;
using System.Drawing;
using System.Windows.Forms;

namespace BlackBoxRecorder
{
    public class MainMenuForm : Form
    {
        private Aircraft aircraft;
        private BlackBox blackBox;
        private RiskAnalyzer analyzer;
        private DatabaseManager databaseManager;
        private Random random;

        private Label statusLabel;
        private Label systemsLabel;
        private TextBox logBox;
        private System.Windows.Forms.Timer flightTimer;

        public MainMenuForm(AircraftType selectedAircraft)
        {
            aircraft = new Aircraft(selectedAircraft);
            blackBox = new BlackBox();
            analyzer = new RiskAnalyzer();
            databaseManager = new DatabaseManager();
            random = new Random();

            Text = "Black Box Recorder Simulator";
            Width = 1050;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 15, 15);

            Panel leftPanel = new Panel();
            leftPanel.Left = 0;
            leftPanel.Top = 0;
            leftPanel.Width = 250;
            leftPanel.Height = ClientSize.Height;
            leftPanel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
            leftPanel.BackColor = Color.FromArgb(25, 25, 25);

            Label titleLabel = new Label();
            titleLabel.Text = "BLACK BOX\nRECORDER";
            titleLabel.Left = 20;
            titleLabel.Top = 25;
            titleLabel.Width = 210;
            titleLabel.Height = 65;
            titleLabel.ForeColor = Color.LimeGreen;
            titleLabel.Font = new Font("Consolas", 16, FontStyle.Bold);

            statusLabel = new Label();
            statusLabel.Left = 20;
            statusLabel.Top = 100;
            statusLabel.Width = 210;
            statusLabel.Height = 100;
            statusLabel.ForeColor = Color.LightGreen;
            statusLabel.Font = new Font("Consolas", 9);

            Button eventButton = CreateButton("Register Event", 20, 220);
            eventButton.Click += RegisterEvent;

            Button altitudeButton = CreateButton("Change Altitude", 20, 270);
            altitudeButton.Click += ChangeAltitude;

            Button speedButton = CreateButton("Change Speed", 20, 320);
            speedButton.Click += ChangeSpeed;

            Button failureButton = CreateButton("Report Failure", 20, 370);
            failureButton.Click += ReportFailure;

            Button emergencyButton = CreateButton("Random Emergency", 20, 420);
            emergencyButton.Click += RandomEmergency;

            Button reportButton = CreateButton("Generate Report", 20, 470);
            reportButton.Click += GenerateReport;

            leftPanel.Controls.Add(titleLabel);
            leftPanel.Controls.Add(statusLabel);
            leftPanel.Controls.Add(eventButton);
            leftPanel.Controls.Add(altitudeButton);
            leftPanel.Controls.Add(speedButton);
            leftPanel.Controls.Add(failureButton);
            leftPanel.Controls.Add(emergencyButton);
            leftPanel.Controls.Add(reportButton);

            Label systemsTitle = new Label();
            systemsTitle.Text = "AIRCRAFT SYSTEMS";
            systemsTitle.Left = 280;
            systemsTitle.Top = 25;
            systemsTitle.Width = 300;
            systemsTitle.Height = 30;
            systemsTitle.ForeColor = Color.LimeGreen;
            systemsTitle.Font = new Font("Consolas", 16, FontStyle.Bold);

            systemsLabel = new Label();
            systemsLabel.Left = 280;
            systemsLabel.Top = 70;
            systemsLabel.Width = 300;
            systemsLabel.Height = 180;
            systemsLabel.ForeColor = Color.LimeGreen;
            systemsLabel.BackColor = Color.Black;
            systemsLabel.Font = new Font("Consolas", 11);
            systemsLabel.BorderStyle = BorderStyle.FixedSingle;

            Label logTitle = new Label();
            logTitle.Text = "EVENT LOG";
            logTitle.Left = 620;
            logTitle.Top = 25;
            logTitle.Width = 300;
            logTitle.Height = 30;
            logTitle.ForeColor = Color.LimeGreen;
            logTitle.Font = new Font("Consolas", 16, FontStyle.Bold);

            logBox = new TextBox();
            logBox.Left = 620;
            logBox.Top = 70;
            logBox.Width = 380;
            logBox.Height = 440;
            logBox.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            logBox.Multiline = true;
            logBox.ScrollBars = ScrollBars.Vertical;
            logBox.ReadOnly = true;
            logBox.BackColor = Color.Black;
            logBox.ForeColor = Color.LimeGreen;
            logBox.Font = new Font("Consolas", 10);

            Controls.Add(leftPanel);
            Controls.Add(systemsTitle);
            Controls.Add(systemsLabel);
            Controls.Add(logTitle);
            Controls.Add(logBox);

            StartSimulationTimer();
            UpdateStatus();
            UpdateSystemsPanel();

            blackBox.AddEvent("SYSTEM", "Automatic flight simulation started");
            RefreshLog();
        }

        private Button CreateButton(string text, int left, int top)
        {
            Button button = new Button();

            button.Text = text;
            button.Left = left;
            button.Top = top;
            button.Width = 200;
            button.Height = 35;
            button.BackColor = Color.Black;
            button.ForeColor = Color.LimeGreen;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.LimeGreen;
            button.Font = new Font("Consolas", 10, FontStyle.Bold);

            return button;
        }

        private void StartSimulationTimer()
        {
            flightTimer = new System.Windows.Forms.Timer();
            flightTimer.Interval = 3000;
            flightTimer.Tick += AutomaticFlightUpdate;
            flightTimer.Start();
        }

        private void AutomaticFlightUpdate(object? sender, EventArgs e)
        {
            aircraft.DecreaseFuel();

            int altitudeChange = random.Next(-150, 151);
            int speedChange = random.Next(-15, 16);
            int temperatureChange = random.Next(-1, 3);

            aircraft.ChangeAltitude(Math.Max(0, aircraft.Altitude + altitudeChange));
            aircraft.ChangeSpeed(Math.Max(0, aircraft.Speed + speedChange));
            aircraft.ChangeTemperature(temperatureChange);

            int turbulenceChance = random.Next(1, 101);

            if (turbulenceChance <= 10)
            {
                aircraft.SetTurbulence("HIGH");
                blackBox.AddEvent("WARNING", "High turbulence detected");
            }
            else if (turbulenceChance <= 35)
            {
                aircraft.SetTurbulence("MEDIUM");
            }
            else
            {
                aircraft.SetTurbulence("LOW");
            }

            if (aircraft.Fuel == 20)
                blackBox.AddEvent("WARNING", "Fuel level below 20%");

            if (aircraft.Temperature > 100)
                blackBox.AddEvent("WARNING", "Engine temperature above safe limit");

            UpdateStatus();
            UpdateSystemsPanel();
            RefreshLog();
        }

        private void RandomEmergency(object? sender, EventArgs e)
        {
            string[] emergencies =
            {
                "Bird strike",
                "Fuel leak",
                "Engine overheating",
                "Navigation signal lost",
                "Cabin pressure loss",
                "Severe turbulence"
            };

            string emergency = emergencies[random.Next(emergencies.Length)];

            switch (emergency)
            {
                case "Bird strike":
                    aircraft.ReportFailure("engine");
                    aircraft.ChangeSpeed(aircraft.Speed - 120);
                    blackBox.AddEvent("EMERGENCY", "Bird strike caused engine damage");
                    break;

                case "Fuel leak":
                    for (int i = 0; i < 10; i++)
                        aircraft.DecreaseFuel();

                    blackBox.AddEvent("EMERGENCY", "Fuel leak detected");
                    break;

                case "Engine overheating":
                    aircraft.ChangeTemperature(40);
                    blackBox.AddEvent("EMERGENCY", "Engine overheating rapidly");
                    break;

                case "Navigation signal lost":
                    aircraft.ReportFailure("navigation");
                    blackBox.AddEvent("EMERGENCY", "Navigation signal lost");
                    break;

                case "Cabin pressure loss":
                    aircraft.ReportFailure("oxygen");
                    blackBox.AddEvent("EMERGENCY", "Cabin pressure loss detected");
                    break;

                case "Severe turbulence":
                    aircraft.SetTurbulence("HIGH");
                    aircraft.ChangeAltitude(aircraft.Altitude - 800);
                    blackBox.AddEvent("EMERGENCY", "Severe turbulence caused sudden altitude drop");
                    break;
            }

            UpdateStatus();
            UpdateSystemsPanel();
            RefreshLog();
        }

        private void RegisterEvent(object? sender, EventArgs e)
        {
            string description = Prompt.Show("Write the flight event:", "Register Event");

            if (!string.IsNullOrWhiteSpace(description))
            {
                blackBox.AddEvent("NORMAL EVENT", description);
                RefreshLog();
            }
        }

        private void ChangeAltitude(object? sender, EventArgs e)
        {
            string input = Prompt.Show("Enter new altitude:", "Change Altitude");

            if (int.TryParse(input, out int altitude))
            {
                aircraft.ChangeAltitude(altitude);
                blackBox.AddEvent("ALTITUDE CHANGE", $"Altitude changed to {altitude} ft");
                UpdateStatus();
                UpdateSystemsPanel();
                RefreshLog();
            }
            else
            {
                MessageBox.Show("Invalid altitude.");
            }
        }

        private void ChangeSpeed(object? sender, EventArgs e)
        {
            string input = Prompt.Show("Enter new speed:", "Change Speed");

            if (int.TryParse(input, out int speed))
            {
                aircraft.ChangeSpeed(speed);
                blackBox.AddEvent("SPEED CHANGE", $"Speed changed to {speed} km/h");
                UpdateStatus();
                UpdateSystemsPanel();
                RefreshLog();
            }
            else
            {
                MessageBox.Show("Invalid speed.");
            }
        }

        private void ReportFailure(object? sender, EventArgs e)
        {
            string failure = Prompt.Show("Write failure type: engine, oxygen, or navigation", "Report Failure");

            if (!string.IsNullOrWhiteSpace(failure))
            {
                aircraft.ReportFailure(failure);
                blackBox.AddEvent("FAILURE", $"{failure} failure reported");
                UpdateSystemsPanel();
                RefreshLog();
            }
        }

       private void GenerateReport(object? sender, EventArgs e)
        {
       int risk = analyzer.CalculateRisk(aircraft);
       string riskLevel = analyzer.GetRiskLevel(risk);

        databaseManager.SaveReport(
        aircraft,
        riskLevel,
        blackBox.GetEventCount()
            );

          MessageBox.Show(
        $"Aircraft: {aircraft.Model}\n" +
        $"Altitude: {aircraft.Altitude} ft\n" +
        $"Speed: {aircraft.Speed} km/h\n" +
        $"Fuel: {aircraft.Fuel}%\n" +
        $"Temperature: {aircraft.Temperature}°C\n" +
        $"Turbulence: {aircraft.TurbulenceLevel}\n" +
        $"Events recorded: {blackBox.GetEventCount()}\n" +
        $"Risk Level: {riskLevel}\n\n" +
        $"Report saved to database.",
        "Investigation Report"
          );
        }

        private void UpdateStatus()
        {
            statusLabel.Text =
                $"Aircraft:\n{aircraft.Model}\n\n" +
                $"Altitude: {aircraft.Altitude} ft\n" +
                $"Speed: {aircraft.Speed} km/h";
        }

        private void UpdateSystemsPanel()
        {
            string engine = aircraft.EngineFailure ? "FAILED" : "ONLINE";
            string oxygen = aircraft.OxygenFailure ? "FAILED" : "ONLINE";
            string navigation = aircraft.NavigationFailure ? "FAILED" : "ONLINE";

            systemsLabel.Text =
                $"ENGINE:      {engine}\n" +
                $"OXYGEN:      {oxygen}\n" +
                $"NAVIGATION:  {navigation}\n\n" +
                $"FUEL:        {aircraft.Fuel}%\n" +
                $"TEMP:        {aircraft.Temperature}°C\n" +
                $"TURBULENCE:  {aircraft.TurbulenceLevel}\n\n" +
                $"RISK:        {analyzer.GetRiskLevel(analyzer.CalculateRisk(aircraft))}";
        }

        private void RefreshLog()
        {
            logBox.Clear();

            foreach (FlightEvent flightEvent in blackBox.GetEvents())
            {
                logBox.AppendText(flightEvent + Environment.NewLine);
            }
        }
    }

    public static class Prompt
    {
        public static string Show(string text, string title)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 180,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = Color.Black
            };

            Label label = new Label()
            {
                Left = 20,
                Top = 20,
                Width = 340,
                Text = text,
                ForeColor = Color.LimeGreen,
                BackColor = Color.Black,
                Font = new Font("Consolas", 10)
            };

            TextBox textBox = new TextBox()
            {
                Left = 20,
                Top = 50,
                Width = 340,
                BackColor = Color.Black,
                ForeColor = Color.LimeGreen,
                Font = new Font("Consolas", 10)
            };

            Button okButton = new Button()
            {
                Text = "OK",
                Left = 270,
                Top = 90,
                Width = 90,
                BackColor = Color.Black,
                ForeColor = Color.LimeGreen,
                FlatStyle = FlatStyle.Flat
            };

            okButton.Click += (sender, e) =>
            {
                prompt.Close();
            };

            prompt.Controls.Add(label);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(okButton);
            prompt.AcceptButton = okButton;

            prompt.ShowDialog();

            return textBox.Text;
        }
    }
}