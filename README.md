# MyEmulators

MyEmulators emulator launcher plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/MyEmulators.mpe1` - install it from MediaPortal Configuration via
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

Origin and licence: see `NOTICE.md`.
