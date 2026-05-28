using System;
using System.Windows.Forms;

namespace BlackBoxRecorder
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            ModelSelectorForm selector = new ModelSelectorForm();

            if (selector.ShowDialog() == DialogResult.OK && selector.SelectedAircraft != null)
            {
                Application.Run(new MainMenuForm(selector.SelectedAircraft));
            }
        }
    }
}