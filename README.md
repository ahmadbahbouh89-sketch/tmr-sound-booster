# TMR Sound Booster

A free Windows 11 app that boosts your system volume from 100% up to 500%.

> **Warning:** High boost levels can distort the sound and can damage your speakers or your hearing. Start at 100% and raise the level slowly, especially with headphones.

## Download

**[Download TMR-Sound-Booster-Setup.exe](https://github.com/ahmadbahbouh89-sketch/tmr-sound-booster/raw/main/downloads/TMR-Sound-Booster-Setup.exe)** (12 MB), or [the same setup as a zip](https://github.com/ahmadbahbouh89-sketch/tmr-sound-booster/raw/main/downloads/TMR-Sound-Booster-Setup.zip).

> **Note:** this version has not been tested on a Windows 11 PC yet. Please report problems under [Issues](https://github.com/ahmadbahbouh89-sketch/tmr-sound-booster/issues).

## Features

- A slider from 100% to 500%, with buttons for 100, 200, 300, 400 and 500%
- Boosts everything that plays through the output devices you select
- Remembers your last boost level
- Runs quietly in the tray, near the clock, and can start with Windows
- One setup file: the audio engine it needs is included

## Requirements

- Windows 11, 64-bit (x64)
- Administrator rights for the setup, but not for using the app
- One restart, after the setup

## Install

1. Download [`TMR-Sound-Booster-Setup.exe`](https://github.com/ahmadbahbouh89-sketch/tmr-sound-booster/raw/main/downloads/TMR-Sound-Booster-Setup.exe).
2. Open it. The setup is not code-signed, so Windows SmartScreen may warn you. If you trust the download, choose **More info**, then **Run anyway**.
3. Choose **Install**. This installs the app and its audio engine, [Equalizer APO](https://sourceforge.net/projects/equalizerapo/).
4. When a window lists your audio devices, tick the speakers or headphones you use and choose **OK**. A second window then tests them.
5. Restart the PC when the setup asks, then open TMR Sound Booster from the desktop or the Start menu.

If Equalizer APO is already installed, the setup keeps it and skips steps 4 and 5.

## Use

- Move the slider or press a button to set the boost. It applies straight away.
- Minimizing or closing the window hides the app in the tray. Double-click the tray icon, or right-click it and choose **Open**, to bring it back.
- To quit, right-click the tray icon and choose **Exit**.

**The boost stays on after you exit.** To go back to normal volume, choose **100%** before you exit, or turn on **Reset the boost to 100% on exit** in the settings.

### Settings

Press **Settings** in the window, or right-click the tray icon and choose **Settings**.

| Setting | At first |
|---------|----------|
| Start with Windows, hidden in the tray | Off |
| Minimize to the tray | On |
| Close to the tray instead of exiting | On |
| Show the splash screen on startup | On |
| Reset the boost to 100% on exit | Off |

## Troubleshooting

**The slider moves but the volume does not change.** Check that you restarted the PC after the setup. Then open **Equalizer APO Device Selector** from the Equalizer APO folder in the Start menu, make sure the device you are listening to is ticked, and restart again.

**The sound is distorted.** Lower the boost. Sound that is already loud has little room left before it distorts.

**It says "Already running".** The app is in the tray. Look for its icon near the clock, or behind the small arrow there.

## Uninstall

Uninstall **TMR Sound Booster** in Windows Settings, under **Apps > Installed apps**. This also puts the volume back to normal.

If the setup installed Equalizer APO for you, the uninstaller asks whether to remove it too. Choose **No** if you use it for anything else.

## How it works

The app does not process sound itself. Equalizer APO does that, and the app controls it by writing the boost, in decibels, to a file called `soundbooster.txt` in Equalizer APO's config folder:

| Boost | Gain |
|------:|-----:|
| 100% | 0 dB |
| 200% | +6.02 dB |
| 300% | +9.54 dB |
| 400% | +12.04 dB |
| 500% | +13.98 dB |

**If you already use Equalizer APO:** the app replaces your `config.txt`, so your own equalizer settings stop applying. The original is saved beside it as `config.backup.txt`. If that file already exists, the new copy gets the date and time in its name. To restore your settings, exit the app and copy the backup over `config.txt`.

## Build from source

The app is written in C# (WinForms) and is built on Linux with Mono. The setup is made with NSIS. On Ubuntu or Debian:

```sh
sudo apt install mono-mcs binutils-mingw-w64-x86-64 nsis curl
./build.sh
```

The script downloads the Equalizer APO 1.4.2 installer from SourceForge, checks its SHA-256 checksum, and creates `TMR-Sound-Booster-Setup.exe`.

## License

TMR Sound Booster is free software under the [GNU General Public License, version 2](LICENSE).

The setup includes the unmodified installer of **Equalizer APO 1.4.2**, a separate program by Jonas Dahlinger, which is also licensed under the GPL, version 2. Its source code is in this repository as [`EqualizerAPO-1.4.2-source.zip`](https://github.com/ahmadbahbouh89-sketch/tmr-sound-booster/raw/main/downloads/EqualizerAPO-1.4.2-source.zip), and is also available from the [Equalizer APO project](https://sourceforge.net/p/equalizerapo/code/ci/1.4.2/tree/). This project is not affiliated with Equalizer APO.
