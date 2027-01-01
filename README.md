# MyEmulators

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MyEmulators/
- Original author(s): Christer Carlsund
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

MyEmulators emulator launcher plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/MyEmulators-0.2.1.0.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild myEmulators/myEmulators.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* window ID moved from 5678 to 50910 to avoid MyTorrents conflict
* guarded the missing-configuration OK dialog when window 2002 is unavailable
* window 50910 opens and renders the My Emulators layout in the MediaPortal 1.39 Titan test client
* package passes release preflight and portable client smoke test

## Skins

The package ships only the plugin payload (`%Plugins%\Windows\myEmulators.dll`) and
no `%Skin%` files. The maintained MediaPortal 1.39 skins carry this plugin's window
layout and media; the Titan `myEmulators.xml` layout formerly bundled here is owned
by the Titan skin.

Origin and licence: see `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MyEmulators, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MyEmulators - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MyEmulators - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MyEmulators - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MyEmulators - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
