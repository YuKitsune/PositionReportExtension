<h1 align="center">
  Position Report
</h1>

<h3 align="center">
  A position report window for vatSys.

  [![GitHub Workflow Status](https://img.shields.io/github/actions/workflow/status/YuKitsune/PositionReportExtension/build.yml?branch=main)](https://github.com/YuKitsune/PositionReportExtension/actions/workflows/build.yml)
  [![License](https://img.shields.io/github/license/YuKitsune/PositionReportExtension)](https://github.com/YuKitsune/PositionReportExtension/blob/main/LICENSE)
  [![Latest Release](https://img.shields.io/github/v/release/YuKitsune/PositionReportExtension?include_prereleases)](https://github.com/YuKitsune/PositionReportExtension/releases)
  [![built with Fallout](https://img.shields.io/badge/built%20with-Fallout-F5C800?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPGNpcmNsZSBjeD0iMTIiIGN5PSIxMiIgcj0iMTIiIGZpbGw9IiNGNUM4MDAiLz48ZyBmaWxsPSIjMTExIj48Y2lyY2xlIGN4PSIxMiIgY3k9IjEyIiByPSIzLjEiLz48cGF0aCBkPSJNOS45OSA5LjAyQTMuNiAzLjYgMCAwIDEgMTQuMDEgOS4wMkwxOC40OSAyLjM4QTExLjYgMTEuNiAwIDAgMCA1LjUxIDIuMzhaTTE1LjU5IDExLjc1QTMuNiAzLjYgMCAwIDEgMTMuNTggMTUuMjRMMTcuMDkgMjIuNDNBMTEuNiAxMS42IDAgMCAwIDIzLjU3IDExLjE5Wk0xMC40MiAxNS4yNEEzLjYgMy42IDAgMCAxIDguNDEgMTEuNzVMMC40MyAxMS4xOUExMS42IDExLjYgMCAwIDAgNi45MSAyMi40M1oiLz48L2c%2BPC9zdmc%2B)](https://github.com/Fallout-build/Fallout)
</h3>

![The position report window](Screenshot.png)

The Position Report extension adds a position report window to vatSys.
Right-click the cleared flight level (CFL) in a track label to open it.
In the window, you can enter a position report at the last waypoint, provide the estimates for the next waypoints, set the present level (PRL), and remove any off-track deviations (OTD).

## Using the window

Right-click the CFL in the label of a track.

| Item | Description |
|---|---|
| Callsign (top right) | The callsign of the flight plan. |
| `TFC` | Not available yet. |
| `BACK ON ROUTE` | Removes the OTD. It is available only when the flight plan has an OTD. |
| Previous waypoint and its time | The last waypoint that the aircraft overflew, and its actual time over (ATO). Click the time to change it. |
| CFL | The cleared flight level: three digits for one level (for example, `160`), or the lower and the upper level for a block level (for example, `150B170`). |
| `PRL` | The present level. Click it to select a new level. |
| Next waypoints and their times | The next three waypoints, and their estimated times over (ETO). |
| `Enter` | Applies all the changes, and closes the window. |
| `Escape` | Discards all the changes, and closes the window. |

The window does not change the flight plan until you press <kbd>Enter</kbd> or click `Enter`.

## Requirements

- [vatSys](https://virtualairtrafficsystem.com/) and .NET Framework 4.7.2 or later.
- A profile that has the right-click action `Label_PRW_Popup` on the CFL item in its `Labels.xml` file (this is the default). For example:

    ```xml
    <Item Type="LABEL_ITEM_CFL" Colour="CFLHighlight" LeftClick="Label_CFL_Popup" MiddleClick="Label_NewCFL_Toggle" RightClick="Label_PRW_Popup" />
    ```

    vatSys has no built-in function for this action, so this extension uses it to open the window. If a label has a different right-click action on the CFL, the window does not open from that label.

## Installation

The latest version is on the [releases page](https://github.com/YuKitsune/PositionReportExtension/releases/latest).
You can install it as an extension or as a plugin. **Do not install both, because vatSys will run it two times.**

### As an extension (recommended)

The extension needs the [vatSys Extension Host](https://github.com/YuKitsune/VatSysExtensions/tree/main/source/VatSysExtensionHost). With the extension host, you can enable, disable, and update the extension while vatSys runs.

1. Install the [vatSys Extension Host](https://github.com/YuKitsune/VatSysExtensions/tree/main/source/VatSysExtensionHost).
2. Download `PositionReportExtension.<version>.vsext`.
3. Put it in the plugins directory of your profile:
    ```
    Documents\vatSys Files\Profiles\<Profile Name>\Plugins
    ```
4. Open vatSys.

### As a plugin

Use the plugin if you do not use the vatSys Extension Host.

1. Download `PositionReportPlugin.<version>.zip`.
2. Extract the files into your vatSys plugins directory:
    ```
    Documents\vatSys Files\Profiles\<Profile Name>\Plugins\PositionReportPlugin
    ```
3. Run `unblock-dlls.bat` (included in the zip) to unblock the DLL files.
4. Open vatSys.

## Development

To build the extension, use a Windows computer with the [.NET SDK 10.0.401 or later](https://dotnet.microsoft.com/download) and .NET Framework 4.7.2 or later.
If vatSys is not installed, the build downloads it.

Install the [Fallout](https://github.com/Fallout-build/Fallout) build tool, in the root of the repository:

```shell
dotnet tool restore
```

| Command | Description |
|---|---|
| `dotnet fallout compile` | Compiles the extension and the plugin. |
| `dotnet fallout install-extension --profile-name "<profile name>"` | Installs the extension package to the profile. |
| `dotnet fallout install-plugin --profile-name "<profile name>"` | Installs the plugin to the profile. |
| `dotnet fallout uninstall --profile-name "<profile name>"` | Removes the extension and the plugin from the profile. |
| `dotnet fallout package` | Makes the `.vsext` package and the plugin zip file. |

Without `--profile-name`, the build installs to `<vatSys directory>\bin\Plugins` for all the profiles. That directory is usually in Program Files, so the build must run as an administrator.

### Releases

The project uses [release-please](https://github.com/googleapis/release-please) and [Conventional Commits](https://www.conventionalcommits.org/).
When you merge the release pull request, the release workflow uploads `PositionReportExtension.<version>.vsext` and `PositionReportPlugin.<version>.zip` to the GitHub release.
