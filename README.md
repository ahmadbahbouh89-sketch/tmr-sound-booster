# TMR Sound Booster

A free Windows 11 app that boosts your system volume from 100% up to 500%.

> **Warning:** High boost levels can distort the sound and can damage your speakers or your hearing. Start at 100% and raise the level slowly, especially with headphones.

## Features

- A slider from 100% to 500%, with buttons for 100, 200, 300, 400 and 500%
- Boosts everything that plays through the output devices you select
- Keeps running in the tray, near the clock, when you close the window
- One `.exe` file: the audio engine it needs is included

## Requirements

- Windows 11, 64-bit (x64)
- Administrator rights
- One restart, after the audio engine is installed

## Install

1. Download `TMR-Sound-Booster.exe` from the [Releases page](https://github.com/ahmadbahbouh89-sketch/tmr-sound-booster/releases).
2. Open it. The app is not code-signed, so Windows SmartScreen may warn you. If you trust the download, choose **More info**, then **Run anyway**.
3. On the first run, the app offers to install its audio engine, [Equalizer APO](https://sourceforge.net/projects/equalizerapo/). Choose **Yes**.
4. When the setup asks which devices to use, tick your speakers or headphones.
5. Restart the PC, then open TMR Sound Booster again.

## Use

- Move the slider or press a button to set the boost. It applies straight away.
- Closing the window hides the app in the tray. Double-click the tray icon, or right-click it and choose **Open**, to bring it back.
- To quit, right-click the tray icon and choose **Exit**.

**The boost stays on after you exit.** To go back to normal volume, choose **100%** before you exit.

## Troubleshooting

**The slider moves but the volume does not change.** Check that you restarted the PC after the setup. Then open **Equalizer APO Device Selector** from the Equalizer APO folder in the Start menu, make sure the device you are listening to is ticked, and restart again.

**The sound is distorted.** Lower the boost. Sound that is already loud has little room left before it distorts.

**It says "Already running".** The app is in the tray. Look for its icon near the clock, or behind the small arrow there.

## Uninstall

1. Choose **100%** in the app, then exit it from the tray.
2. Uninstall **Equalizer APO** in Windows Settings, under **Apps > Installed apps**, and restart the PC.
3. Delete `TMR-Sound-Booster.exe`.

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

The app is written in C# (WinForms) and is built on Linux with Mono. On Ubuntu or Debian:

```sh
sudo apt install mono-mcs binutils-mingw-w64-x86-64 curl
./build.sh
```

The script downloads the Equalizer APO 1.4.2 installer from SourceForge, checks its SHA-256 checksum, and creates `TMR Sound Booster.exe`.

## License

TMR Sound Booster is free software under the [GNU General Public License, version 2](LICENSE).

The `.exe` includes the unmodified installer of **Equalizer APO 1.4.2**, a separate program by Jonas Dahlinger, which is also licensed under the GPL, version 2. Its source code is attached to each release as `EqualizerAPO-1.4.2-source.zip`, and is also available from the [Equalizer APO project](https://sourceforge.net/p/equalizerapo/code/ci/1.4.2/tree/). This project is not affiliated with Equalizer APO.
