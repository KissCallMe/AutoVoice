<div align="center">

# AutoVoice

**Automatic push-to-talk for League of Legends and other Windows apps**

[**Download AutoVoice for Windows x64**](https://github.com/KissCallMe/AutoVoice/releases/latest) · [Português do Brasil](README.md) · [Full guide](docs/GUIDE.md#english--autovoice-130) · [Issues](https://github.com/KissCallMe/AutoVoice/issues) · [Support via PayPal or Pix](docs/SUPPORT.md)

<img src="docs/screenshots/en-US-home.png" width="335" alt="AutoVoice with X selected as the push-to-talk key" />&nbsp;&nbsp;<img src="docs/screenshots/en-US-options.png" width="335" alt="Microphone settings and LoL detection" />

</div>

AutoVoice detects speech on your computer. It holds your voice chat key while you speak and releases it after you pause. You can keep both hands on the controls.

Free and open source. Choose English or Brazilian Portuguese. Speech detection works offline without an account or an audio recording.

## Install

1. Open the [latest release](https://github.com/KissCallMe/AutoVoice/releases/latest) and find **Assets**.
2. Download **AutoVoice-Setup-…-x64.exe**. Quit any running copy of AutoVoice.
3. Run setup. Leave **Create a desktop shortcut** checked if you want one. Start AutoVoice from the shortcut or the Start menu.

For portable use, download **AutoVoice-…-win-x64.zip**, extract the entire archive to a writable folder and open `AutoVoice.exe`. Keep the files together. The **Source code** archives are for developers.

Requires Windows 10 or 11 x64 and microphone access. The runtime is included. The installer has no publisher signature. Check the download source and the SHA-256 file attached to the release.

## Set up LoL voice chat

1. Click the purple key and press the key you want. It defaults to **X**.
2. In League of Legends, go to **Options → Hotkeys → Voice**. Bind **the same key** to **Push to Talk (Team)** and save.
3. Click **Test**. Focus the receiver, speak and check for DOWN and UP events. Close the receiver.
4. Where simulated input is allowed, click **Enable**. AutoVoice detects the game and lobby executables. If you see **Waiting for focus**, switch to the allowed window.

<img src="docs/screenshots/en-US-guide.png" width="740" alt="Portuguese LoL screenshot with Hotkeys marked 1 and the team binding marked 2" />

**Use Disable or Ctrl + Alt + F10 to stop.** Disable before typing in chat. The focus filter cannot distinguish text boxes within a window.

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
- Executable discovery was tested. Gameplay and voice transmission in the lobby were not verified. AutoVoice cannot create a voice channel or enable features unavailable in the game.
- Elevated apps and games may ignore simulated input. Soft speech may lose its first syllable. Voices from speakers may trigger detection.
- If detection misses your installation, open **Settings → Allowed apps** and select the executable manually. If the microphone has no signal, check Windows permissions.

## Participate

[Report a bug or suggest a feature](https://github.com/KissCallMe/AutoVoice/issues/new/choose) · [Build and test](CONTRIBUTING.md) · [Support via PayPal or Pix](docs/SUPPORT.md)

Original code is available under the [MIT license](LICENSE). Models, dependencies, trademarks and the game screenshot retain their respective rights. See [third-party notices](docs/AVISOS.txt).
