# BongoCat Chest Companion

**English** | [한국어](README.ko.md)

An unofficial Windows plugin that claims BongoCat's **left cosmetic chest and right emote chest** when they become available.

The plugin uses the game's existing purchase handler after the cooldown ends and enough counts are available. Each chest costs 1,000 counts; when both are ready, they are processed one at a time. No mouse coordinates or display settings are required. The plugin does not change counts or cooldowns.

## Download and installation

Download **BongoAutoClaim-1.1.2.zip** from [Releases](https://github.com/jxchlee/bongocat-chest-companion/releases). `Code → Download ZIP` provides development sources without a compiled plugin DLL.

The release contains **the plugin and installation scripts only**. Game files, BepInEx binaries, and Unity core libraries are not bundled. You must separately obtain compatible Windows corlibs before installing. This is **not a fully self-contained, one-click installer**.

1. Close BongoCat normally.
2. Extract the release ZIP into a new folder.
3. Prepare the compatible Windows corlib folder described below.
4. Run `Install.cmd` and enter your BongoCat installation folder and corlib folder. The installer downloads BepInEx from its official release and checks its pinned SHA-256 hash.
5. Launch BongoCat through Steam. Both chest types are enabled by default.

The installer stops if another mod loader is already installed; it does not overwrite an existing mod installation. See [detailed installation notes (Korean)](docs/INSTALL.md) for additional examples.

Once installed, the plugin loads with BongoCat, including when Windows starts BongoCat automatically. No separate clicker needs to run. Reinstalling the game may remove the plugin files, requiring installation again.

### Required Windows core libraries

This game's stripped Mono runtime is missing APIs required by the loader. The tested setup uses BepInEx 5.4.23.6 with a separate, compatible Windows corlib folder.

- [Official BepInEx 5.4.23.6 release](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)
- [BongoCat compatibility discussion, issue #1144](https://github.com/BepInEx/BepInEx/issues/1144)
- [Community archive discussed in that issue](https://github.com/user-attachments/files/23295785/BongocatManaged.zip)

The community archive is not an authenticated official Unity distribution. Obtain and use it only if you have the necessary permission and have checked its source. This project does not bundle or automatically download it. The installer accepts only the exact framework files and hashes listed in `corlibs-manifest.json`; additional UnityEngine or game DLLs are not copied.

The archive used in local testing had SHA-256:

```text
90c337eae84389e387fe3c6d9bbb42be9afc99ae85650561e6d1e1316b619e82
```

See [dependency notes (Korean)](docs/DEPENDENCIES.md) and [third-party notices](THIRD-PARTY-NOTICES.md).

### PowerShell installation

Use Steam's **Manage → Browse local files** to find your game folder. Paths vary by PC.

```powershell
.\Install.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -CorlibDir 'D:\Dependencies\BongocatManaged'
```

If PowerShell's execution policy blocks the script, a process-scoped invocation is available. Follow your organization's policies on managed computers.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -CorlibDir 'D:\Dependencies\BongocatManaged'
```

You can supply an already downloaded official BepInEx ZIP with `-BepInExZip`. Add `-CheckOnly` to validate prerequisites without downloading or installing anything. Write permission to the game folder is required.

## Supported configuration

| Component | Tested value |
| --- | --- |
| OS | Windows x64 |
| BongoCat | Steam BuildID 27287284 |
| Unity | 6000.2.8f1 Mono |
| BepInEx | 5.4.23.6 Windows x64 |
| Plugin | 1.1.2 |
| Assembly-CSharp.dll SHA-256 | `9050f3d5be155ac99996b1f4509a090bfbb019555416bf074b409addd2cc4bbd` |

The plugin disables claiming on other game builds. Game updates require compatibility review and a rebuild. This does not imply that the current Steam release matches the tested build, or that every PC and future version is supported.

## Enable or disable claiming

Run these commands in PowerShell from the extracted release folder:

```powershell
.\Set-AutoClaim.ps1 -State Off -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat'
.\Set-AutoClaim.ps1 -State On -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat'
```

Alternatively, edit `BepInEx/config/local.bongocat.autoclaim.cfg` in the game folder:

```ini
[General]
Enabled = true
ClaimEmoteChest = true
```

`Enabled` controls all claiming. `ClaimEmoteChest` includes the right-hand emote chest. Changes apply within five seconds; an already started purchase may still complete.

## Troubleshooting

Check `BepInEx/LogOutput.log` in the game folder:

- `Loaded. Normal chest enabled=True; emote=True`: both chest types are enabled.
- `Game reported purchase success` with `spentDelta=1000`: the game reported a successful purchase and a 1,000-count deduction.
- `secondsLeft`: the game's remaining cooldown. Even at zero, claiming may wait for sufficient counts or Steam inventory tokens.
- `Unsupported game build`: the game version does not match. Do not remove the version check to force it to run.
- Crash or black screen at startup: close the game and set `enabled = false` under `[General]` in `doorstop_config.ini` to disable the loader and return to the base game.

Avoid posting complete logs publicly: they may include your username, local paths, or Steam-related information. Share only relevant error excerpts after removing personal information.

## Uninstall

Close BongoCat, then run:

```powershell
.\Uninstall.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat'
```

The script removes only added files that still match their installation-manifest hashes. Modified settings, logs, and empty folders are preserved.

## Build from source and validation

Building requires Windows, the .NET 10 SDK, your own installation of the supported game build, and a separate BepInEx installation.

```powershell
.\scripts\Build-Release.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -BepInExDir 'D:\Dependencies\BepInEx'
```

This creates `release/BongoAutoClaim-1.1.2.zip`, including both README languages. Game DLLs and external libraries are not copied into the build output or release ZIP. The repository includes 22 simulation checks for purchase eligibility and sequential processing of both buttons; these do not replace live Unity and Steam testing.

Local validation: both chest types were successfully claimed on an earlier reviewed game build. For the currently supported build, the four purchase-related types were reviewed as unchanged, followed by a live emote claim and a 1,000-count deduction. The cosmetic chest was still on its normal cooldown during that validation, so a new cosmetic purchase on this build is not claimed as verified. The public installer was tested for installation and removal in a copied fixture folder, not on other PCs.

## Project name

The display name is **BongoCat Chest Companion**. The DLL name (`BongoAutoClaim.dll`) and settings ID (`local.bongocat.autoclaim`) are retained for compatibility with existing installations.

## License

The plugin and original scripts are MIT licensed. External components and the game retain their respective rights. See [third-party notices](THIRD-PARTY-NOTICES.md).
