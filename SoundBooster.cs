using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyVersion("1.0.0.0")]

// The user's choices, kept in HKEY_CURRENT_USER.
static class Settings
{
    const string AppKey = @"HKEY_CURRENT_USER\Software\TMR Sound Booster";
    const string RunKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run";
    const string RunName = "TMR Sound Booster";

    public static bool MinimizeToTray { get { return Get("MinimizeToTray", true); } set { Set("MinimizeToTray", value); } }
    public static bool CloseToTray { get { return Get("CloseToTray", true); } set { Set("CloseToTray", value); } }
    public static bool ShowSplash { get { return Get("ShowSplash", true); } set { Set("ShowSplash", value); } }
    public static bool ResetOnExit { get { return Get("ResetOnExit", false); } set { Set("ResetOnExit", value); } }

    public static bool StartWithWindows
    {
        get { return Registry.GetValue(RunKey, RunName, null) != null; }
        set
        {
            if (value)
            {
                Registry.SetValue(RunKey, RunName, "\"" + Application.ExecutablePath + "\" --tray");
                return;
            }
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                if (key != null) key.DeleteValue(RunName, false);
        }
    }

    static bool Get(string name, bool fallback)
    {
        object value = Registry.GetValue(AppKey, name, null);
        return value is int ? (int)value != 0 : fallback;
    }

    static void Set(string name, bool value) { Registry.SetValue(AppKey, name, value ? 1 : 0); }
}

class SettingsWindow : Form
{
    int nextTop = 15;

    public SettingsWindow(Icon icon)
    {
        Text = "Settings";
        Icon = icon;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        AddOption("Start with Windows, hidden in the tray", Settings.StartWithWindows, delegate(bool on) { Settings.StartWithWindows = on; });
        AddOption("Minimize to the tray", Settings.MinimizeToTray, delegate(bool on) { Settings.MinimizeToTray = on; });
        AddOption("Close to the tray instead of exiting", Settings.CloseToTray, delegate(bool on) { Settings.CloseToTray = on; });
        AddOption("Show the splash screen on startup", Settings.ShowSplash, delegate(bool on) { Settings.ShowSplash = on; });
        AddOption("Reset the boost to 100% on exit", Settings.ResetOnExit, delegate(bool on) { Settings.ResetOnExit = on; });

        Label version = new Label();
        version.Text = "Version " + Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
        version.ForeColor = Color.DimGray;
        version.SetBounds(15, nextTop + 14, 180, 25);
        Button ok = new Button();
        ok.Text = "OK";
        ok.SetBounds(245, nextTop + 8, 80, 32);
        ok.DialogResult = DialogResult.OK;
        AcceptButton = CancelButton = ok;
        Controls.Add(version);
        Controls.Add(ok);
        ClientSize = new Size(340, nextTop + 52);
    }

    void AddOption(string text, bool on, Action<bool> save)
    {
        CheckBox box = new CheckBox();
        box.Text = text;
        box.Checked = on;
        box.SetBounds(15, nextTop, 315, 28);
        box.CheckedChanged += delegate { save(box.Checked); };
        Controls.Add(box);
        nextTop += 32;
    }
}

class SplashScreen : Form
{
    readonly Image logo;
    readonly Timer timer = new Timer();

    public SplashScreen()
    {
        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo"))
        using (Image image = Image.FromStream(stream))
            logo = new Bitmap(image, 112, 112);
        Text = "TMR Sound Booster";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = Color.White;
        ClientSize = new Size(380, 230);
        timer.Interval = 1500;
        timer.Tick += delegate { Close(); };
        Click += delegate { Close(); };
        Shown += delegate { timer.Start(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.DrawImage(logo, (ClientSize.Width - logo.Width) / 2, 28);
        using (Font font = new Font("Segoe UI", 18, FontStyle.Bold))
        using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center })
            e.Graphics.DrawString(Text, font, Brushes.Black, new RectangleF(0, 158, ClientSize.Width, 45), center);
        using (Pen border = new Pen(Color.Silver))
            e.Graphics.DrawRectangle(border, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
            logo.Dispose();
        }
        base.Dispose(disposing);
    }
}

class SoundBooster : Form
{
    readonly Label status = new Label();
    readonly TrackBar slider = new TrackBar();
    readonly string boostFile;

    readonly NotifyIcon tray = new NotifyIcon();
    bool exiting;
    bool startHidden;
    SettingsWindow settingsWindow;

    // Application.Run shows the main window; this keeps it hidden when Windows started the app.
    protected override void SetVisibleCore(bool value)
    {
        if (startHidden)
        {
            startHidden = false;
            value = false;
            if (!IsHandleCreated) CreateHandle();
        }
        base.SetVisibleCore(value);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (WindowState == FormWindowState.Minimized && Settings.MinimizeToTray) Hide();
    }

    void ShowSettings()
    {
        if (settingsWindow != null)
        {
            settingsWindow.Activate();
            return;
        }
        using (settingsWindow = new SettingsWindow(Icon)) settingsWindow.ShowDialog();
        settingsWindow = null;
    }

    void ShowWindow()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!exiting && e.CloseReason == CloseReason.UserClosing && Settings.CloseToTray)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (Settings.ResetOnExit) slider.Value = slider.Minimum;
        tray.Dispose();
        base.OnFormClosed(e);
    }

    SoundBooster(string dir, bool hidden)
    {
        startHidden = hidden;
        boostFile = Path.Combine(dir, "soundbooster.txt");
        Text = "TMR Sound Booster";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(430, 190);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        status.SetBounds(15, 15, 305, 35);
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
        Button settings = new Button();
        settings.Text = "Settings";
        settings.SetBounds(325, 15, 90, 32);
        settings.Click += delegate { ShowSettings(); };
        Controls.Add(settings);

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
        menu.Items.Add("Settings", null, delegate { ShowSettings(); });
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
    static void Main(string[] args)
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
                    MessageBox.Show("The audio engine (Equalizer APO) is not installed. Run TMR Sound Booster Setup again to install it.", "TMR Sound Booster");
                    return;
                }
                UseBoostConfig(dir);
                bool hidden = Array.IndexOf(args, "--tray") >= 0;
                if (!hidden && Settings.ShowSplash)
                    using (SplashScreen splash = new SplashScreen()) splash.ShowDialog();
                Application.Run(new SoundBooster(dir, hidden));
            }
            catch (Exception e) { MessageBox.Show(e.Message, "TMR Sound Booster"); }
        }
    }
}
