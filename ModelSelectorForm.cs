using System;
using System.Drawing;
using System.Windows.Forms;

namespace BlackBoxRecorder
{
    public class ModelSelectorForm : Form
    {
        public AircraftType? SelectedAircraft { get; private set; }

        private ListBox modelList;

        public ModelSelectorForm()
        {
            Text = "Select Aircraft Model";
            Width = 450;
            Height = 350;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;

            Label title = new Label();
            title.Text = "SELECT AIRCRAFT MODEL";
            title.Left = 30;
            title.Top = 25;
            title.Width = 350;
            title.Height = 30;
            title.ForeColor = Color.LimeGreen;
            title.Font = new Font("Consolas", 16, FontStyle.Bold);

            modelList = new ListBox();
            modelList.Left = 30;
            modelList.Top = 70;
            modelList.Width = 360;
            modelList.Height = 160;
            modelList.BackColor = Color.Black;
            modelList.ForeColor = Color.LimeGreen;
            modelList.Font = new Font("Consolas", 10);

            modelList.Items.Add(new AircraftType("Falcon-9 Civil Transport", 10000, 750, 100, 65));
            modelList.Items.Add(new AircraftType("Atlas Cargo Carrier", 8000, 620, 120, 70));
            modelList.Items.Add(new AircraftType("Raven Military Jet", 15000, 950, 90, 80));
            modelList.Items.Add(new AircraftType("Orion Passenger Aircraft", 11000, 780, 110, 60));

            Button startButton = new Button();
            startButton.Text = "Start Simulation";
            startButton.Left = 30;
            startButton.Top = 250;
            startButton.Width = 180;
            startButton.Height = 35;
            startButton.BackColor = Color.Black;
            startButton.ForeColor = Color.LimeGreen;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.Click += StartButton_Click;

            Controls.Add(title);
            Controls.Add(modelList);
            Controls.Add(startButton);

            modelList.SelectedIndex = 0;
        }

        private void StartButton_Click(object? sender, EventArgs e)
        {
            SelectedAircraft = (AircraftType)modelList.SelectedItem;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}