using System;
using System.Drawing;
using System.Windows.Forms;

namespace WingetHello;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    public MainForm()
    {
        Text = "WingetHello";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(420, 220);
        BackColor = Color.White;

        var label = new Label
        {
            Text = "Hello from GitHub + WinGet!",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(24, 31, 42)
        };

        Controls.Add(label);
    }
}
