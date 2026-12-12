<div align="center">

<img src="docs/brand/voice.svg" width="58" alt="" />

# AutoVoice

**Automatic push-to-talk for League of Legends**

Free · Open source · Offline voice detection

[![Release](https://img.shields.io/github/v/release/KissCallMe/AutoVoice?color=8054db&label=release)](https://github.com/KissCallMe/AutoVoice/releases/latest)
[![MIT](https://img.shields.io/badge/license-MIT-239865)](LICENSE)
![Windows x64](https://img.shields.io/badge/Windows-x64-2773be)
[![Downloads](https://img.shields.io/github/downloads/KissCallMe/AutoVoice/total?color=8054db)](https://github.com/KissCallMe/AutoVoice/releases)
[![Build](https://github.com/KissCallMe/AutoVoice/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/KissCallMe/AutoVoice/actions/workflows/build.yml)

<a href="https://github.com/KissCallMe/AutoVoice/releases/latest"><img src="docs/brand/download-en.svg" width="475" alt="Download AutoVoice for free" /></a>

[Português (BR)](README.md) · [English (US)](README.en.md) · [YouTube](https://youtu.be/3XtlnLSC_ss) · [Pix & PayPal](docs/SUPPORT.md)

</div>

---

Talk to your team without holding a key. AutoVoice detects speech on your PC, holds your push-to-talk key while you speak and releases it when you pause.

<div align="center">

<img src="docs/screenshots/autovoice.gif" width="325" alt="AutoVoice detects speech, holds F24 and releases the key after a pause" />

<sub>Local test with a speech sample. The green labels show voice detection and the held key in Portuguese.</sub>

</div>

## Official video

[▶ Watch the official AutoVoice video on YouTube](https://youtu.be/3XtlnLSC_ss)

## Install

1. Open the [latest release](https://github.com/KissCallMe/AutoVoice/releases/latest) and find **Assets**.
2. Download **AutoVoice-Setup-…-x64.exe**. Quit any running copy of AutoVoice.
3. Run setup. Leave **Create a desktop shortcut** checked if you want one. Start AutoVoice from the shortcut or the Start menu.

For portable use, download **AutoVoice-…-win-x64.zip**, extract the entire archive to a writable folder and open `AutoVoice.exe`. Keep the files together. The **Source code** archives are for developers.

**Tested environment** · Windows 11 Pro x64 with microphone access. Windows 10 is untested. The .NET runtime is included.

> [!IMPORTANT]
> The installer has no digital publisher signature. Windows may show an unknown publisher warning. Download from the [official release](https://github.com/KissCallMe/AutoVoice/releases/latest) and check the hash before running setup. Keep Windows protections enabled.

<details>
<summary>How to check SHA-256 in PowerShell</summary>

Also download the file ending in `-SHA256.txt`. Open PowerShell in your download folder and adjust the filename for your version.

```powershell
Get-FileHash -Algorithm SHA256 .\AutoVoice-Setup-1.3.1-x64.exe
```

Compare all 64 characters with the line for the same file in the checksum document. Stop if they differ. A match checks integrity against the release and does not authenticate the publisher.

</details>

## Set up LoL voice chat

1. Click the purple key and press the key you want. It defaults to **X**.
2. In League of Legends, go to **Options → Hotkeys → Voice**. Bind **the same key** to **Push to Talk (Team)** and save.
3. Click **Test**. Focus the receiver, speak and check for DOWN and UP events. Close the receiver.
4. Where simulated input is allowed, click **Enable**. AutoVoice detects the game and lobby executables. If you see **Waiting for focus**, switch to the allowed window.

<img src="docs/screenshots/en-US-guide.png" width="740" alt="Portuguese LoL screenshot with Hotkeys marked 1 and the team binding marked 2" />

**Use Disable or Ctrl + Alt + F10 to stop.** Disable before typing in chat. The focus filter cannot distinguish text boxes within a window.

<details>
<summary>View the home screen and settings</summary>

<img src="docs/screenshots/en-US-home.png" width="335" alt="Push-to-talk key" /> <img src="docs/screenshots/en-US-options.png" width="335" alt="AutoVoice settings" />

</details>

## Microphone settings

| Mode | Behavior |
| --- | --- |
| Smart | Default. Silero VAD detects speech locally. |
| Volume | Triggers above a sound threshold. Noise can trigger the key. |
| Open mic | Holds the key while an allowed window has focus and capture is healthy. |
| Disabled | Blocks output. |
| Local test | Directs output only to the independent receiver. |

Use the gear to change the microphone, language, sensitivity and release delay. Increase release delay if the key drops between words. Try headphones and calibrate in silence to reduce false triggers.

## Updates and privacy

On startup AutoVoice checks the [latest stable GitHub release](https://github.com/KissCallMe/AutoVoice/releases/latest). You decide whether to download and launch setup. AutoVoice checks the size and SHA-256 reported by GitHub. Settings lets you turn off automatic checks or check manually.

Audio stays in memory. The update request contacts GitHub without uploading audio or preferences. PayPal opens your browser and Pix is generated locally. Detection works offline. Installed updates preserve settings. To remain portable, keep `preferencias.json` when replacing your ZIP contents.

## Known issues and Vanguard

- AutoVoice is independent of Riot Games and has no endorsement. **Compatibility with League of Legends or Vanguard and freedom from penalties cannot be guaranteed.** Follow the applicable rules and respect any input restrictions.
- Elevated apps and games may ignore simulated input. Soft speech may lose its first syllable. Voices from speakers may trigger detection.
- If detection misses your installation, open **Settings → Allowed apps** and select the executable manually. If the microphone has no signal, check Windows permissions.

## Participate

[Report a bug or suggest a feature](https://github.com/KissCallMe/AutoVoice/issues/new/choose) · [Build and test](CONTRIBUTING.md) · [Support via PayPal or Pix](docs/SUPPORT.md)

Original code is available under the [MIT license](LICENSE). Models, dependencies, trademarks and the game screenshot retain their respective rights. See [third-party notices](docs/AVISOS.txt).

[Security and private reports](SECURITY.md) · [Full guide](docs/GUIDE.md#english--autovoice-131) · [Tests](TEST_REPORT.md)
