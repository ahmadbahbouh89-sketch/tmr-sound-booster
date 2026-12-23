using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

class SoundBooster : Form
{
    readonly Label status = new Label();
    readonly TrackBar slider = new TrackBar();
    readonly string boostFile;

    readonly NotifyIcon tray = new NotifyIcon();
    bool exiting;

    void ShowWindow()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!exiting && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        tray.Dispose();
        base.OnFormClosed(e);
    }

    SoundBooster(string dir)
    {
        boostFile = Path.Combine(dir, "soundbooster.txt");
        Text = "TMR Sound Booster";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(430, 190);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        status.SetBounds(15, 15, 400, 35);
        status.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        slider.SetBounds(8, 60, 414, 45);
        slider.Minimum = 100;
        slider.Maximum = 500;
        slider.TickFrequency = 100;
        slider.SmallChange = 5;
        slider.LargeChange = 25;
        slider.Value = SavedPercent();
        slider.ValueChanged += delegate { Apply(); };
        Controls.Add(status);
        Controls.Add(slider);

        for (int i = 0; i < 5; i++)
        {
            int percent = (i + 1) * 100;
            Button b = new Button();
            b.Text = percent + "%";
            b.SetBounds(15 + i * 82, 125, 72, 45);
            b.Click += delegate { slider.Value = percent; };
            Controls.Add(b);
        }
        tray.Icon = Icon;
        tray.Text = "TMR Sound Booster";
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("Open", null, delegate { ShowWindow(); });
        menu.Items.Add("Exit", null, delegate { exiting = true; Close(); });
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += delegate { ShowWindow(); };
        tray.Visible = true;
        Apply();
    }

    // The boost stays active after Exit, so reopening must show it instead of resetting it.
    int SavedPercent()
    {
        try
        {
            string text = File.ReadAllText(boostFile).Replace("Preamp:", "").Replace("dB", "").Trim();
            double percent = 100 * Math.Pow(10, double.Parse(text, CultureInfo.InvariantCulture) / 20);
            return (int)Math.Round(Math.Max(slider.Minimum, Math.Min(slider.Maximum, percent)));
        }
        catch (Exception) { return slider.Minimum; }
    }

    void Apply()
    {
        double db = 20 * Math.Log10(slider.Value / 100.0);
        try
        {
            File.WriteAllText(boostFile, "Preamp: " + db.ToString("0.00", CultureInfo.InvariantCulture) + " dB\r\n");
            status.Text = "Volume boost: " + slider.Value + "%";
        }
        catch (Exception) { status.Text = "Could not save. Move the slider again."; }
    }

    static void InstallAudioEngine()
    {
        if (MessageBox.Show("First run: TMR Sound Booster needs to install its audio engine (Equalizer APO).\n\nDuring setup, tick your speakers or headphones. Restart the PC afterwards.\n\nInstall now?",
            "TMR Sound Booster", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        string setup = Path.Combine(Path.GetTempPath(), "SoundBooster-" + Guid.NewGuid().ToString("N") + ".exe");
        try
        {
            using (Stream input = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("apo"))
            using (FileStream output = File.Create(setup))
                input.CopyTo(output);
            using (Process p = Process.Start(setup)) p.WaitForExit();
            MessageBox.Show("When setup has finished, restart the PC and open TMR Sound Booster again.", "TMR Sound Booster");
        }
        catch (Exception e) { MessageBox.Show(e.Message, "TMR Sound Booster"); }
        finally { try { File.Delete(setup); } catch (Exception) { } }
    }

    // Returns the engine's config folder, or null if the engine is not installed.
    // Uninstalling can leave the config folder behind, so its existence alone proves nothing.
    static string FindConfigFolder()
    {
        using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
        using (RegistryKey key = hklm.OpenSubKey(@"SOFTWARE\EqualizerAPO"))
        {
            string dir = key == null ? null : key.GetValue("ConfigPath") as string;
            return dir != null && Directory.Exists(dir) ? dir : null;
        }
    }

    static void UseBoostConfig(string dir)
    {
        string main = Path.Combine(dir, "config.txt");
        string line = "Include: soundbooster.txt";
        if (File.Exists(main))
        {
            if (File.ReadAllText(main).Trim() == line) return;
            string backup = Path.Combine(dir, "config.backup.txt");
            if (File.Exists(backup))
                backup = Path.Combine(dir, "config.backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".txt");
            File.Copy(main, backup);
        }
        File.WriteAllText(main, line + "\r\n");
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        bool first;
        using (new System.Threading.Mutex(true, "TMRSoundBooster", out first))
        {
            if (!first)
            {
                MessageBox.Show("Already running. Look for its icon near the clock.", "TMR Sound Booster");
                return;
            }
            try
            {
                string dir = FindConfigFolder();
                if (dir == null)
                {
                    InstallAudioEngine();
                    return;
                }
                UseBoostConfig(dir);
                Application.Run(new SoundBooster(dir));
            }
            catch (Exception e) { MessageBox.Show(e.Message, "TMR Sound Booster"); }
        }
    }
}
