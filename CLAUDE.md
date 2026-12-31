# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Windows Shell Note

On this machine, `cmd.exe` in PATH may resolve to the msys64 version, which cannot run Windows batch files (`.bat`) correctly. **Always use the full path `C:\Windows\System32\cmd.exe`** when invoking cmd.exe from PowerShell or Bash tools. Example (for genuine remaining `.bat` files, e.g. `platforms/windows/docker/Docker_Build_Helper.bat`):

```powershell
& "C:\Windows\System32\cmd.exe" /c "cd /d E:\repo\emgucv_5.0\platforms\windows\docker && Docker_Build_Helper.bat"
```

Note: from **Git Bash**, avoid `cmd.exe /c "..."` entirely — Bash's MSYS path-mangling layer rewrites the bare `/c` flag into a Windows drive path (`C:\`), silently corrupting the invocation into an interactive shell that immediately exits on EOF with no output or error. Use the PowerShell tool for `cmd.exe`/`.bat` invocations instead.

All Windows native-build scripts (`platforms/windows/Build_Binary*.ps1`) are now PowerShell — invoke them directly (`& .\Build_Binary.ps1 -Arch x86_64 ...`), no `cmd.exe` wrapper needed. The legacy `.bat` equivalents have been removed.

## Windows Build Prerequisites

`pkg-config` is optional. It can be installed via Chocolatey (requires an elevated/admin
PowerShell session -- the Chocolatey install on this machine writes to
`C:\ProgramData\chocolatey`):
```powershell
choco install pkgconfiglite -y
```
`pkgconfiglite` is the only `pkg-config` package on the Chocolatey community repo, a
standalone Win32 build of [pkg-config-lite](https://sourceforge.net/projects/pkgconfiglite/)
that implements the CLI CMake's `FindPkgConfig.cmake` expects. Without it OpenCV's
`ocv_check_modules()` macro (`opencv/cmake/OpenCVUtils.cmake`) skips `pkg_check_modules()` and
configure prints `Could NOT find PkgConfig (missing: PKG_CONFIG_EXECUTABLE)`; nothing in this
build needs it to link.

Emgu CV no longer builds FreeType/HarfBuzz itself or the `opencv_contrib` `freetype` module
(`BUILD_opencv_freetype` is forced OFF in the root `CMakeLists.txt`; the `Emgu.CV.Freetype`
managed API was removed). That module needs an external HarfBuzz with `hb-ft`, while OpenCV 5.x
bundles its own HarfBuzz subset (`opencv/3rdparty/harfbuzz`, no `hb-ft`) for `imgproc`'s
`putText`/`FontFace`. Linking a second HarfBuzz into `cvextern` produces `LNK2005` duplicate
symbols, so use `CvInvoke.PutText(..., FontFace, ...)` for Unicode/CJK text instead.

## Project Overview

Emgu CV is a .NET wrapper for OpenCV. It has two distinct layers:

1. **C++ native layer** (`Emgu.CV.Extern/`): Builds into `cvextern.dll` via CMake. Wraps OpenCV C++ APIs with a C-style API (all functions prefixed `cve`).
2. **C# managed layer** (`Emgu.CV/`, `Emgu.CV.Contrib/`, etc.): P/Invoke wrappers that call into `cvextern`. Uses shared `.projitems` files so one set of source files builds for multiple target frameworks/platforms.

## Build Commands

### Native C++ (CMake)
The CMake build has already been configured in `build_x86_64/`. To rebuild the native library:
```bash
cd build_x86_64
cmake --build . --config Release --target cvextern
```

To reconfigure from scratch (Windows x64):
```bash
mkdir build_x86_64 && cd build_x86_64
cmake .. -G "Visual Studio 17 2022" -A x64
```

### C# (MSBuild / dotnet)
Open the main solution in Visual Studio:
- `build_x86_64/emgucv.sln` — full solution (C++ + C#)
- `Solution/Windows.Desktop/Emgu.CV.sln` — C# only, desktop

Build from command line:
```bash
dotnet build Emgu.CV/NetStandard/Emgu.CV.csproj
dotnet build Solution/Windows.Desktop/Emgu.CV.NetStandard.sln
```

### Native C++ (Android)
The Android build is pre-configured per-ABI in `android_<abi>/` (e.g. `android_arm64-v8a/`, `android_x86_64/`, `android_x86/`, `android_armeabi-v7a/`). To rebuild the native library and the MAUI runtime nuget package for an ABI:
```bash
cd android_arm64-v8a
cmake --build . --config Release --target Emgu.CV.runtime.maui
```

If CMakeLists.txt files changed, reconfigure first:
```bash
cd android_arm64-v8a
cmake .
```

To configure from scratch on Windows, run from **`platforms/android/scripts/`** (PowerShell; the legacy `build.cmd`/`wincfg.cmd`/etc. `.bat`/`.cmd` files have been removed):
```powershell
cd platforms/android/scripts
.\build.ps1 -Abi <abi> -Variant <variant> -AndroidToolchain <toolchain>
```
(positional args also work: `.\build.ps1 arm64-v8a mini`). On macOS/Linux, use `./build.sh [abi] [variant] [toolchain]` instead.

**Abi:** `arm64-v8a`, `x86_64`, `x86`, or `armeabi-v7a`

**Variant:**
- *(empty)* — full build with `opencv_contrib` + Tesseract
- `core` — core OpenCV only, no Tesseract
- `mini` — minimal subset (strips dnn, ml, calib, video, etc.)

Requires environment variables `ANDROID_NDK`, `CMAKE`, and `MAKE` to be set — `build.ps1` auto-detects these via `wincfg.ps1` (dot-sourced) if not already set. Output lands in `android_<abi>/`, and binaries are copied to `libs/android/<abi>/`.

Other scripts in `platforms/android/scripts/` (all PowerShell): `build_all.ps1` / `rebuild_all.ps1` rebuild all four ABIs and merge them into a single `libemgucv-android.zip` (legacy jni/ant-era packaging, predates the MAUI runtime nuget flow above); `remove_from_path.ps1` is a small PATH-cleanup helper used by `rebuild_all.ps1`.

### Native C++ (iOS / Xcode)
The iOS build uses shell scripts in `platforms/ios/`. Run from within **`platforms/ios/`**:

```bash
cd platforms/ios
./build.sh [target] [variant]
```

**Targets (`$1`):**
- *(empty or `all`)* — build all three targets
- `device_arm64` — physical iOS device (arm64)
- `simulator_arm64` — Apple Silicon simulator
- `simulator_x86_64` — Intel simulator

**Variants (`$2`):**
- *(empty)* — full build with `opencv_contrib` + Tesseract
- `core` — core OpenCV only, no contrib/Tesseract
- `mini` — minimal subset (strips dnn, ml, calib, video, etc.)

Example — device only, core variant:
```bash
cd platforms/ios
./build.sh device_arm64 core
```

Output lands in `platforms/ios/{iphoneos_arm64,simulator_arm64,simulator_x86_64}/`.

Prerequisites:
- Xcode installed at `/Applications/Xcode.app`
- `eigen` submodule present (built automatically as a dependency)
- For full/default builds: `opencv_contrib/` submodule present

The script calls `configure_xcode.sh` which invokes `cmake -GXcode` with the appropriate iOS toolchain file from `opencv/platforms/ios/cmake/Toolchains/`, then builds with `xcodebuild`. The deployment target for device and simulator comes from `cmake/ios_min_version.txt` (currently iOS 15.0).

`eigen`'s own build directories are namespaced `eigen/build_ios_<device|simulator>_<arch>/` (not
`eigen/build_<arch>/`) specifically so they don't collide with `platforms/macos`'s own
`eigen/build_<arch>/` (both can target `arm64`, but with different CMake generators --
Xcode here vs. Unix Makefiles for macOS -- and CMake refuses to reconfigure a cache with
a different generator than it was created with), nor with each other (device and
simulator `arm64` builds use different toolchain files/SDKs, and CMake caches are also
toolchain-specific).

### Native C++ (Unity iOS)

Use the regular `./build.sh [target] [variant]` -- same targets/variants as the plain iOS
build above. There is no separate Unity-specific build script: PNG and JPEG are enabled
by default with their respective linkage-visible symbols renamed (`-DBUILD_PNG:BOOL=TRUE
-DWITH_PNG:BOOL=TRUE -DEMGU_CV_PNG_PREFIX:BOOL=TRUE -DBUILD_JPEG:BOOL=TRUE
-DWITH_JPEG:BOOL=TRUE -DEMGU_CV_JPEG_PREFIX:BOOL=TRUE`), so the same
`libs/iOS/libcvextern_ios.xcframework` this build produces works for both regular iOS
consumers and Unity iOS -- there used to be a separate `build_unity.sh` wrapper adding
these flags, but since they're the default now it was redundant and has been removed.

**JPEG needs the prefix flag, not just `WITH_JPEG:BOOL=TRUE`.** A plain
`WITH_JPEG:BOOL=TRUE` builds and links `cvextern` itself cleanly, but the final Unity app
link (Xcode/Mach-O `ld`, not the cvextern build) reports `ld: warning: duplicate symbol
'_jpeg_set_colorspace'` (and others) against **both** `IronSourceAdQualitySDK` (an
ad-mediation Pod Unity bundles into a fresh iOS export by default) and Unity's own
`UnityRuntime.framework` -- both statically link their own libjpeg. Unlike WebGL's
`wasm-ld`, Mach-O's `ld` only *warns* on this and picks one definition arbitrarily -- the
build still reports `** BUILD SUCCEEDED **`. That silent resolution is not actually
safe: running the resulting (unprefixed) app crashes partway through `HelloTexture`'s
self-test, right at the JPEG check, with `EXC_BAD_ACCESS` / `SIGBUS` / `EXC_ARM_DA_ALIGN
("possible pointer authentication failure")` -- confirmed via the actual `.ips` crash
report in `~/Library/Logs/DiagnosticReports/`, the signature of two incompatible libjpeg
builds' internal struct layouts getting cross-called after the linker silently picked
the wrong one.

`EMGU_CV_JPEG_PREFIX` fixes this the way `EMGU_CV_PNG_PREFIX` fixes the
analogous libpng collision for WebGL (and, below, for this same iOS build):
`Emgu.CV.Extern/cmake/generate_jpeg_prefix.py`
generates a force-included rename header (`cmake/JpegPrefix.cmake` triggers generation;
`BuildCvExternTarget.cmake` applies it to the `libjpeg-turbo`, `jpeg12-static`,
`jpeg16-static`, and `opencv_imgcodecs` targets). libjpeg-turbo has no built-in prefix
mechanism analogous to libpng's `PNG_PREFIX`, so getting complete coverage took more than
scanning `jpeglib.h`'s public API:
- The generator scans *every* header under libjpeg-turbo's source directory, not just
  `jpeglib.h`, for the `EXTERN(...)` linkage macro -- libjpeg-turbo uses it both for the
  true public API and for symbols that only need external linkage between its own `.c`
  files (`jpegint.h`, `jchuff.h`, `jsimd.h`, etc.).
- A handful of public data tables (`jpeg_natural_order`, `jpeg_zigzag_order`,
  `jpeg_aritab`, `jpeg_nbits_table`) are declared with a plain `extern`, not
  `EXTERN(...)`, since they're not functions -- missed by the first version of this
  script, caught by actually tracing a real duplicate-symbol report down to its cause.
- `jsamplecomp.h` -- libjpeg-turbo's 8/12/16-bit sample-depth dispatch layer -- redefines
  the underscore-prefixed `EXTERN(...)` names (`_jpeg_idct_islow` etc.) to bit-depth-
  specific final names (`jpeg_idct_islow` / `jpeg12_idct_islow` / `jpeg16_idct_islow`)
  *after* the generated header is force-included, silently overriding the
  underscore-name rename for anything routed through it. The right-hand side of those
  redefinitions is what actually ends up in the compiled object, so those need renaming
  too, not the underscore names -- also only found by tracing an actual duplicate down to
  its root rather than assuming the first fix attempt was complete. (`jpegapicomp.h` has
  a similarly-shaped `#define _jpeg_foo bar` block, but its targets -- `image_width`,
  `jpeg_width`, etc. -- are struct field access macros, not linker symbols, and are
  deliberately not scanned.)

Verified end-to-end: a completely clean Xcode app link (zero duplicate-symbol warnings)
and all 5 `HelloTexture` self-test checks passing on a booted iOS Simulator, including
the JPEG round-trip, with no crash and no `.ips` crash report generated.

**PNG needed the same treatment, plus one extra wrinkle Tesseract's `leptonica`
dependency introduced.** `EMGU_CV_PNG_PREFIX` (`cmake/PngPrefix.cmake`, platform-neutral
-- generalized out of what was originally an Emscripten-only
`EMGU_CV_EMSCRIPTEN_PNG_PREFIX` block) renames libpng's public symbols the same way
`EMGU_CV_JPEG_PREFIX` renames libjpeg-turbo's, applied to the `libpng` and
`opencv_imgcodecs` targets in `BuildCvExternTarget.cmake`. Getting it working end-to-end
took fixing two separate, unrelated bugs, both only surfaced by actually building and
linking rather than by reasoning about the mechanism in the abstract:
- **CMake drops a second `-include` flag applied to the same target via a separate
  `target_compile_options()` call.** `opencv_imgcodecs` needs *both* `pngprefix.h` (from
  the PNG block) and `jpegprefix.h` (from the JPEG block) force-included when both
  prefixes are active. Applying them via two separate `target_compile_options(... -include
  ...)` calls corrupts the generated Xcode response file -- confirmed by reading the
  actual `.resp` file, whose content ended with `'-DPNG_PREFIX=emgu_'
  /path/to/jpegprefix.h`: JPEG's path present, but with no `-include` token in front of
  it, which clang's driver then misparses as an extra input file (`cannot specify -o when
  generating multiple output files`). Reproduced identically after a full clean rebuild,
  ruling out stale-cache artifacts. Fixed by generating a small combined wrapper header
  (`#include`-ing whichever of `pngprefix.h`/`jpegprefix.h` are actually active) and
  applying it to `opencv_imgcodecs` via a single `-include`, instead of one per prefix.
- **Tesseract's `leptonica` dependency (CMake target `libleptonica` -- a custom Emgu-authored
  wrapper `CMakeLists.txt` under `Emgu.CV.Extern/tesseract/libtesseract/leptonica/`, not
  the vendored `leptonica.git`'s own unused one) independently does its own
  `find_package(PNG)` and links straight to the same internal `libpng` target (confirmed
  via `PNG_LIBRARY:INTERNAL=libpng` in `CMakeCache.txt`), but compiles `pngio.c` without
  the `PNG_PREFIX` macro.** Once libpng's own symbols are renamed, `pngio.c`'s calls to
  the plain `png_create_info_struct` etc. names have nothing left to resolve to, and the
  final Unity Xcode link fails with `Undefined symbols for architecture arm64:
  "_png_create_info_struct", referenced from: ... libcvextern_simulator.a[...](pngio.o)`
  -- a *missing*-symbol error this time, not a duplicate one, easy to mistake for a
  different class of problem. (Leptonica's *JPEG* support has no such issue: its own
  `CMakeLists.txt` guards `LEPT_USE_JPEG` off entirely on `APPLE`/`ANDROID`, so it never
  calls into libjpeg-turbo on iOS in the first place.) Fixed by applying the same
  `-DPNG_PREFIX=emgu_ -include pngprefix.h` to the `libleptonica` target too, guarded on
  `TARGET libleptonica` existing (a first attempt guarded on the wrong target name,
  `leptonica` -- the vendored project's own name, not this repo's wrapper -- and silently
  no-op'd with no error, since the guard was a soft `if(TARGET ...)` rather than a hard
  `FATAL_ERROR`; only caught by grepping the configure log for the expected "applied to
  target" message and noticing it was missing).

Verified end-to-end the same way as JPEG: a completely clean Xcode app link (zero
duplicate-symbol *and* zero undefined-symbol warnings) and all 5 `HelloTexture` self-test
checks passing on a booted iOS Simulator, with no crash and no `.ips` crash report
generated.

Build all three targets to get complete Unity coverage. Use the `full` variant (the
default when no variant is given) -- this is what's actually been verified end-to-end for
Unity, including the PNG/JPEG fixes above:
```bash
cd platforms/ios
./build.sh device_arm64 full
./build.sh simulator_arm64 full
./build.sh simulator_x86_64 full
```
This produces `libs/iOS/libcvextern_ios.xcframework` (`ios-arm64` for device,
`ios-arm64_x86_64-simulator` for simulator, lipo'd together from whichever of the three
targets have been built) alongside the flat `libcvextern_iphoneos.a`/
`libcvextern_simulator.a`/`libcvextern_universal.a` files it's assembled from.

**Consuming in Unity: use the xcframework, not the flat `.a` files.**
`Emgu.CV.Unity/Assets/Emgu.CV/Plugins/iOS/` holds `libcvextern_ios.xcframework` (copied
in by `copy_unity_assets`, same "only the `.meta` is checked into git" convention as
every other platform binary here). Do **not** drop `libcvextern_iphoneos.a` and
`libcvextern_simulator.a` in side by side instead -- Unity's Xcode project generation
links every `.a` under `Plugins/iOS/` unconditionally into one target, and since both
files declare an `arm64` slice for genuinely different environments, an `arm64`
Simulator build ends up linking the device slice too:
```
ld: building for 'iOS-simulator', but linking in object file
(.../libcvextern_iphoneos.a[arm64](cap_avfoundation.o)) built for 'iOS'
```
(Confirmed only Simulator builds actually trip this -- device-only `arm64` builds happen
not to, since `ld`'s arch matching silently prefers the correct slice in that direction.
It's still wrong to rely on that.) An xcframework's `Info.plist` declares which slice
belongs to which platform/environment, so Xcode resolves the correct one automatically
instead.

**Building and verifying a Unity iOS Simulator build end-to-end:**
1. **Check the target Unity Editor actually ships an `arm64` Simulator runtime** before
   assuming any of this will run. Unity's own bundled per-platform runtime libraries
   live under `<Editor>/PlaybackEngines/iOSSupport/Trampoline/{Libraries,Frameworks}/`;
   check `lipo -info` on `baselib.a` and (for the framework variants under
   `Frameworks/UnityRuntime-sim-*`) `UnityRuntime.framework/UnityRuntime`. Some Editor
   releases only ship an `x86_64` Simulator runtime with no `arm64` slice at all (e.g.
   6000.3.22f1) -- on Apple Silicon, that's a hard blocker: modern Xcode/Simulator no
   longer installs `x86_64`-only apps at all (confirmed even with Rosetta 2 installed),
   so there's no way to actually run the result. Other releases (e.g. 6000.5.10f1) ship
   a real `UnityRuntime-sim-arm64` (and a `UnityRuntime-sim-x64arm64` universal variant),
   which works. This is an Editor-installation gap, not anything project-side to fix.
2. Even with a capable Editor, Unity defaults to exporting the `x86_64` Simulator
   variant. Set `PlayerSettings.iOS.simulatorSdkArchitecture = AppleMobileArchitectureSimulator.ARM64`
   (and `PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK`) in the build script
   before calling `BuildPipeline.BuildPlayer` -- this isn't automated anywhere in the
   checked-in project today (unlike WebGL's `WebGLBuildSettings.cs`), so any Unity iOS
   Simulator build needs it set explicitly.
3. If anything in the compiled source references `WebCamTexture` (core `Emgu.CV`/demo
   scripts do), also set `PlayerSettings.iOS.cameraUsageDescription` to a non-empty
   string, or the build fails outright with "Camera Usage Description is empty in
   Player Settings."
4. Build the scene to get an Xcode workspace (`BuildTarget.iOS`), then build that
   workspace for the Simulator SDK. `-destination "platform=iOS Simulator,id=<udid>"`
   failed to resolve a concrete booted simulator in this environment even though
   `xcrun simctl list devices` showed it booted; `-sdk iphonesimulator ARCHS=arm64
   ONLY_ACTIVE_ARCH=NO` (no `-destination` at all) worked reliably instead:
   ```bash
   xcodebuild -workspace Unity-iPhone.xcworkspace -scheme Unity-iPhone \
     -configuration Release -sdk iphonesimulator ARCHS=arm64 ONLY_ACTIVE_ARCH=NO \
     -derivedDataPath ./DerivedData CODE_SIGNING_ALLOWED=NO build
   ```
5. Install and launch on a booted simulator, and stream its console to confirm actual
   `CvInvoke` calls ran rather than just checking the build succeeded:
   ```bash
   xcrun simctl install <udid> path/to/Emgu.CV.UnityDemo.app
   xcrun simctl launch --console-pty <udid> <bundle-id>
   ```
   A clean run logs `EmguCV_SelfTest:...PASS`/`FAIL` lines (from `HelloTexture.cs`'s
   `SelfTest`) to stdout, matching whatever module/codec configuration that particular
   `cvextern` build actually has -- `build.sh` enables PNG and JPEG uniformly across all
   three variants (full/core/mini), so a `FAIL`/unavailable report on any of them would
   indicate a real regression, not an expected variant difference.

### Native C++ (MacCatalyst / Xcode)
Similar to iOS, run from within **`platforms/ios/`**:

```bash
cd platforms/ios
./build_catalyst.sh [arch] [variant]
```

**Architectures (`$1`):**
- `arm64` — Apple Silicon
- `x86_64` — Intel

**Variants (`$2`):** same as iOS — *(empty)* for full, `core`, or `mini`.

Example — Apple Silicon, full variant:
```bash
cd platforms/ios
./build_catalyst.sh arm64
```

Output lands in `platforms/ios/catalyst_<arch>/`.

### MAUI Demo App (Windows)

**Prerequisites:** Windows App Runtime 1.8 must be installed. Download from
https://aka.ms/windowsappruntimeinstall or install via `winget install Microsoft.WindowsAppRuntime.1.8`.

Pass `WindowsPackageType=None` on the command line (unpackaged mode) so the app
runs directly as an `.exe` without MSIX packaging. It uses bootstrap mode to
locate the installed Windows App Runtime 1.8 framework package at startup.

**Build:**
```bash
dotnet build Emgu.CV.Example/MAUI/MauiDemoApp/MauiDemoApp.csproj -f net11.0-windows10.0.19041.0 -p:WindowsPackageType=None
```

**Run:**
```bash
Emgu.CV.Example/MAUI/MauiDemoApp/bin/Debug/net11.0-windows10.0.19041.0/win-x64/MauiDemoApp.exe
```

### .NET version per platform

Every generated target framework uses `net<N>.0`, where `<N>` is the major version of the
installed .NET SDK (`DOTNET_VERSION_MAJOR`, read from `dotnet --version` in
`cmake/modules/FindCSharp.cmake`). The SDK on the build machine therefore decides the target:

- **macOS, Windows, iOS, MacCatalyst, Android and WebAssembly:** .NET 11. CI installs `11.x`.
- **Ubuntu and Debian:** .NET 10. CI installs `10.x`.

.NET 11's iOS and MacCatalyst bindings accept only the 27.x platform versions, so iOS and
MacCatalyst builds need Xcode 27. The macOS CI job runs on the `xcode-27` runner image and
selects Xcode 27.2. A machine that can't run Xcode 27, such as the Intel Mac mini (Xcode 26.3
at most), needs the .NET 10 SDK and the `net10.0-ios26.0` TFM from the table below.

### iOS / MacCatalyst TFM and minimum iOS version

The bare `net11.0-ios` / `net11.0-maccatalyst` TFM binds to the newest iOS SDK in the
installed .NET workload, which requires the matching Xcode (27.x bindings need Xcode 27;
26.5 needs Xcode 26.6). Older Xcode releases, such as the Intel Mac mini's maximum of 26.3,
must use an explicit platform version that the workload still ships.
`platforms/macos/apple_tfm_version.sh` picks it from the installed Xcode's iOS SDK, and
`cmake/PlatformDetection.cmake` uses it as `IOS_TFM_VERSION` in every generated
`Directory.Build.props`:

| Xcode | TFM |
|---|---|
| 27.2+ | `net11.0-ios27.2` / `net11.0-maccatalyst27.2` |
| 26.x | `net10.0-ios26.0` / `net10.0-maccatalyst26.0` (.NET 10 SDK only) |

Every 26.x Xcode uses 26.0, not its own minor version. Each SDK pack accepts only its
own version plus 26.0 (its `*.SupportedTargetPlatforms.props`), so a version like 26.5
stops being valid once a newer workload is installed. CI failed this way with
`NETSDK1140: 26.5 is not a valid TargetPlatformVersion`.

For .NET 11 the version is likewise always 27.2, even with a newer Xcode or workload. 27.2 is
.NET 11's baseline, which newer workloads keep shipping. The bare TFM follows the newest bindings
instead, so CI broke with `MT4162` when the workload moved to 27.3 while Xcode was still 27.2.

Override with `EMGU_IOS_TFM_VERSION=<ver>` (script) or `-DIOS_TFM_VERSION=<ver>` (CMake).
Manual `dotnet build -f` commands below must use the same TFM, for example
`-f net11.0-ios$(platforms/macos/apple_tfm_version.sh)`. One machine-wide workload set works
with every Xcode; there is no need to pin it per machine.

The minimum iOS version is set in **`cmake/ios_min_version.txt`**, and only there. It feeds the
native deployment target (`platforms/ios/configure_xcode.sh`, including the MacCatalyst
`-apple-ios<ver>-macabi` target) and the iOS `SupportedOSPlatformVersion` of the generated
runtime and demo props. CMake stops with an error if `IPHONEOS_DEPLOYMENT_TARGET` is passed
with a different value. `Emgu.CV.Example/MAUI/BuildInfo/BuildInfo.csproj` isn't generated, so
update it by hand.

### MAUI Demo App (MacCatalyst)

After the MacCatalyst C++ binary is built, build then launch the MAUI demo app directly on
macOS. Use the TFM for your Xcode (see above); with Xcode 27.2+ it is `net11.0-maccatalyst27.2`:

```bash
dotnet build Emgu.CV.Example/MAUI/MauiDemoApp/MauiDemoApp.csproj -f net11.0-maccatalyst27.2
open "Emgu.CV.Example/MAUI/MauiDemoApp/bin/Debug/net11.0-maccatalyst27.2/maccatalyst-arm64/Emgu.app"
```

Note: `-t:Run` does not work reliably for MacCatalyst — build and `open` separately instead.

If the build fails with "This version of .NET for MacCatalyst requires Xcode
X.Y. The current version of Xcode is X.Z", the installed Xcode is newer than
the version the .NET MacCatalyst SDK expects (the check is an exact
major.minor match). Skip the check by adding `-p:ValidateXcodeVersion=false`
to the build command — this is the SDK's own opt-out for that validation and
does not require changing workloads or Xcode.

### MAUI Demo App (iOS Simulator)

After the C++ iOS binaries are built, you can build and run the MAUI demo app on an iOS simulator.

Build then run on the default iOS simulator. Use the TFM for your Xcode, as in the MacCatalyst
section; with Xcode 27.2+ it is `net11.0-ios27.2`:
```bash
dotnet build Emgu.CV.Example/MAUI/MauiDemoApp/MauiDemoApp.csproj -f net11.0-ios27.2
dotnet build Emgu.CV.Example/MAUI/MauiDemoApp/MauiDemoApp.csproj -f net11.0-ios27.2 -t:Run
```

The project is defined in `Emgu.CV.Example/MAUI/MauiDemoApp/MauiDemoApp.csproj`. The solution file for iOS is at `Solution/iOS/Emgu.CV.iOS.Maui.sln`.

### Native C++ (WebAssembly / Emscripten)

The script in `platforms/emscripten/` configures and builds `libs/webgl/cvextern.a`
using the Emscripten toolchain bundled with the .NET SDK WASM workload
(`Microsoft.NET.Runtime.Emscripten.*.Sdk.*` under `~/.dotnet/packs`).
If the workload is not installed, run `dotnet workload install wasm-tools` first.

**Full build** (all OpenCV modules + contrib, outputs `libs/webgl/cvextern.a`
and `platforms/nuget/Emgu.CV.runtime.webassembly.*.nupkg`,
build tree in `platforms/emscripten/build_dotnet/`):
```bash
cd platforms/emscripten
./cmake_configure_dotnet.sh
```

**Mini build** (core modules only — no contrib, no dnn/calib/photo/features/video,
also outputs `libs/webgl/cvextern.a` and the NuGet package,
build tree in `platforms/emscripten/build_dotnet_mini/`):
```bash
cd platforms/emscripten
./cmake_configure_dotnet.sh mini
```

Both variants build `cvextern.a` and then the `Emgu.CV.runtime.webassembly`
NuGet package in one step. To rebuild just the NuGet package after the native
library is already up to date:
```bash
cd platforms/emscripten/build_dotnet      # or build_dotnet_mini for mini
make Emgu.CV.runtime.webassembly
```

The older `cmake_configure.sh` uses the system Emscripten instead and outputs
to `build/` — do not use it for the Blazor demo.

### Blazor WebAssembly Demo

The demo project is `Emgu.CV.Example/HelloWorld.Blazor/`.  It links
`cvextern.a` into `dotnet.native.wasm` via `NativeFileReference` (supplied by
the `Emgu.CV.runtime.webassembly` NuGet package from the local feed at
`platforms/nuget/`).

**Prerequisites (one-time, automated)**

`WasmCachePath` in the csproj points to `platforms/emscripten/wasm-cache/`.
Because this differs from the SDK's default cache directory, the build sets
`EM_FROZEN_CACHE=0` automatically and rebuilds any missing Emscripten system
libraries (e.g. `libbulkmemory.a`) on the first run.  No manual setup is
needed after a fresh checkout.

**Build:**
```bash
dotnet build Emgu.CV.Example/HelloWorld.Blazor/HelloWorld.Blazor.csproj
```

The first build takes ~4 minutes (Emscripten link step).  Subsequent builds
are incremental and much faster.

**Run:**
```bash
dotnet run --project Emgu.CV.Example/HelloWorld.Blazor/HelloWorld.Blazor.csproj --no-build
```

Then open **http://localhost:5000** and click **Run OpenCV Demo**.

**Key design notes:**
- `BLAZORWASM` define → `ExternLibrary = "cvextern"`, matching the
  `NativeFileReference` filename and the Mono WASM P/Invoke table key.
- `WasmInitialHeapSize` is set to 128 MB because the full statically-linked
  cvextern data segment requires ~80 MB.
- `-O1` link optimisation prevents the WASM local-count browser limit from
  being hit by xfeatures2d functions at the default `-O0`.
- `-flto` is intentionally **not** used even though `cvextern.a` contains
  LLVM IR bitcode (Emscripten's default object format). wasm-ld compiles
  bitcode to WASM at link time without `-flto`; the flag only adds
  cross-module optimisation. With `-flto`, emcc switches all system libraries
  to the LTO sysroot (bitcode), which causes `"attempt to add bitcode file
  after LTO"` when Blazor's regular-WASM objects (pinvoke.o, libmono*.a, etc.)
  lazily pull in `libc.a(htonl.o)` after the LTO pass has concluded.
- `cvextern.a` is shipped via the `Emgu.CV.runtime.webassembly` NuGet package
  (in `build/native/`). The package's `.targets` file adds it to
  `NativeFileReference` when `WasmBuildNative=true`. The local feed is at
  `platforms/nuget/` (configured in `nuget.config`).
- `-sSUPPORT_LONGJMP=wasm` enables WASM-native setjmp/longjmp for OpenCV's
  JPEG codec and others. The SjLj-lowering pass runs via the
  `-mllvm -wasm-enable-sjlj` flag that this Emscripten setting injects.
- `wasm_sjlj.lib.js` provides JS stubs for `__wasm_setjmp` / `__wasm_setjmp_test`
  symbols generated by the LLVM SjLj-lowering pass when bitcode compiled
  without `-fwasm-exceptions` is linked with `-fwasm-exceptions`.

### Native C++ (Unity WebGL)

Unity's WebGL export uses its **own bundled Emscripten toolchain** (a specific
version pinned per Unity Editor release, found under
`<Editor>/PlaybackEngines/WebGLSupport/BuildTools/Emscripten`) -- this is a
**different, ABI-incompatible toolchain** from the .NET SDK's Emscripten
workload used above for the Blazor build (e.g. Unity 6000.3 bundles
Emscripten 3.1.39 / LLVM 17, vs. the .NET SDK's 3.1.56 / LLVM 19). The two
`cvextern` builds are not interchangeable and must never share an output
file. Whenever the target Unity version's bundled Emscripten version changes,
`cvextern.a` must be rebuilt against it.

The [Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli) (`brew
install --cask unity-cli`, or the platform installers linked from that page)
manages Unity Editor installs and drives headless builds:
```bash
unity install lts                              # install the target Editor if needed
unity install-modules -e <version> -m webgl     # WebGL Build Support module
```

**Build `cvextern.a`** -- defaults to the full variant (opencv_contrib + the
full module set, matching the desktop/mobile default; this is the variant
expected at `Emgu.CV.Unity/Assets/Emgu.CV/Plugins/WebGL/cvextern.a`, though
like every other platform binary under `Plugins/`, only the `.meta` is
checked into git -- the binary itself is built locally and copied in by
hand, see `Emgu.CV.Unity/README.md`). Pass `mini` for a smaller build (no
opencv_contrib, no dnn/calib/photo/features/video) if WebGL's download-size
budget matters more than module coverage:
```bash
cd platforms/unity/webgl
./cmake_configure_unity.sh [editor-version]         # full (default), defaults to the newest installed Editor
./cmake_configure_unity.sh [editor-version] mini     # mini, no opencv_contrib
```
Output: `libs/unity-webgl/cvextern.a` (full) or `cvextern_mini.a` (mini) --
kept separate from `libs/webgl/cvextern.a`, the Blazor artifact. The script
locates the Editor's bundled `emcc`/`llvm-ar` directly (no LLVM/Node shim
juggling is needed here -- unlike the .NET SDK path, Unity ships `llvm-ar`
and `llc` directly alongside `emcc`, and its Emscripten cache/sysroot is
prebuilt and frozen, so no warmup compile is required).

The full variant (~131 MB vs. ~29 MB for mini) builds and links cleanly
against Unity's toolchain with no further cvextern-side changes, but its
larger static data segment (~81 MB) exceeds Unity's default WebGL initial
heap. The **consuming Unity project**, not cvextern.a, needs a Player
Settings change: `PlayerSettings.WebGL.initialMemorySize = 256;` (MB) in an
Editor build script -- note this is `initialMemorySize`
(`webGLInitialMemorySize` in `ProjectSettings.asset`), not the older
`PlayerSettings.WebGL.memorySize` (`webGLMemorySize`), which no longer
controls the linker's `-sINITIAL_MEMORY` in Unity 6 and silently no-ops if
you set it instead. Symptom if this is missed:
`wasm-ld: error: initial memory too small, N bytes needed`. This is applied
automatically for WebGL builds by
`Emgu.CV.Unity/Assets/Emgu.CV/Editor/WebGLBuildSettings.cs`
(`IPreprocessBuildWithReport`), which only raises the value if it's below
256MB -- the mini variant doesn't need this, so it's a no-op if you swap
back to mini.

The same script also raises `PlayerSettings.WebGL.exceptionSupport` from
`None` to `FullWithStacktrace` if it's still at the Unity default of `None`.
This one has nothing to do with the module variant -- it bites both mini and
full. `cvextern.a` is compiled without `-fwasm-exceptions` for Unity (see
below), matching Unity's own legacy JS-exception model at final link, but
that model only actually *catches* exceptions when `exceptionSupport` is
above `None`; at `None` (`-sDISABLE_EXCEPTION_CATCHING=1`), any exception
thrown inside `cvextern.a` -- including ones OpenCV throws and catches
internally via `CVAPI_CATCH_CV_ERRORS` -- surfaces instead as an uncaught,
message-less wasm trap (`Uncaught undefined`, no readable stack past the
JS/wasm boundary) on the very first native call made, even a trivial `new
Mat(64, 64, DepthType.Cv8U, 3)`. This is easy to misdiagnose as a memory,
PNG, or module-availability problem since the failure carries no message and
is fully deterministic (identical wasm frame numbers on every reload) --
bisecting down to the first statement of a `MonoBehaviour.Start()` and
testing an isolated bare-Mat scene against both a from-scratch spike project
(works) and the real project (doesn't) is what actually separates this from
those other candidates.

Two flags differ from the Blazor mini build, both required to link
successfully against Unity's own WebGL runtime rather than a bug in cvextern
itself:
- PNG -- Unity's own WebGL player runtime statically links its own libpng
  (for `Texture2D.LoadImage`); a second copy from cvextern.a naively linked
  in causes `wasm-ld: error: duplicate symbol: png_get_uint_32` etc. at
  Unity's final link step. The **full** variant avoids this via
  `EMGU_CV_PNG_PREFIX:BOOL=TRUE` (alongside `BUILD_PNG`/`WITH_PNG:BOOL=TRUE`):
  `Emgu.CV.Extern/cmake/generate_png_prefix.py` parses `png.h`'s
  `PNG_EXPORT`/`PNG_EXPORTA` declarations and generates `pngprefix.h`,
  defining `#define png_foo emgu_png_foo` for all 218 public libpng symbols;
  this is force-included (`-DPNG_PREFIX=emgu_ -include pngprefix.h`) on the
  `libpng` target and, via a small generated wrapper header combining it with
  any other active prefix header, on `opencv_imgcodecs` (see
  `cmake/PngPrefix.cmake` for generation, `Emgu.CV.Extern/cmake/BuildCvExternTarget.cmake`
  for the `target_compile_options` application -- it must be scoped to those
  targets specifically, since `SET_PROPERTY(DIRECTORY ...)` on a
  not-yet-`add_subdirectory()`'d path fails in this CMake version). This
  relies on libpng's own `PNG_PREFIX` mechanism (`pngpriv.h`:
  `#if defined(PNG_PREFIX) ... #include "pngprefix.h"`), not on
  `llvm-objcopy --redefine-sym` (confirmed unsupported on WASM objects by
  Unity's bundled LLVM). Verified end-to-end in a real Unity Editor WebGL
  build (Safari and Chrome): `Imencode`/`Imdecode` PNG round-trips with an
  exact pixel match, no link or runtime errors. The **mini** variant still
  passes `BUILD_PNG:BOOL=FALSE -DWITH_PNG:BOOL=FALSE` (no prefix flag) --
  the identical PNG_PREFIX change hit an unexplained runtime crash
  (`Uncaught exception from main loop`, a raw pointer with no message) when
  tried there, bisected to somewhere at/after the ORB feature-detection
  step, not the PNG code path itself -- so mini keeps PNG disabled and
  decodes images via `Texture2D` + `TextureConvert` instead of
  `CvInvoke.Imread`/`Imwrite`.

  The flag was originally named `EMGU_CV_EMSCRIPTEN_PNG_PREFIX` and its
  generation logic lived directly in `cmake/EmscriptenBuildFlags.cmake`;
  both were generalized (renamed to `EMGU_CV_PNG_PREFIX`, generation moved to
  the platform-neutral `cmake/PngPrefix.cmake`) when the same mechanism was
  extended to fix an analogous libpng collision in the Unity **iOS** build
  (see that section above). After the rename, the native `cvextern.a` build
  for Unity WebGL (`platforms/unity/webgl/cmake_configure_unity.sh`, full
  variant) was rebuilt from scratch and reconfirmed clean: `EMGU_CV_PNG_PREFIX`
  generates and applies correctly (`libpng` and, via the combined-header
  mechanism, `opencv_imgcodecs`), and the build completes with zero errors.
  This re-verification covers only the native library build, not a full
  Unity WebGL project link/browser test (`EMGU_CV_WITH_TESSERACT` is off for
  this build, so the `libleptonica` wrinkle found on iOS doesn't apply here).
- `EMGU_CV_EMSCRIPTEN_WASM_EXCEPTIONS:BOOL=FALSE` -- Unity's own final link
  (its `GameAssembly.a` plus bundled runtime modules) uses Emscripten's
  legacy JS-exception model (`-sDISABLE_EXCEPTION_CATCHING=0`, no
  `-fwasm-exceptions` anywhere in Unity's own `emcc` invocation). Compiling
  cvextern.a with `-fwasm-exceptions` (the default for the Blazor build, see
  `cmake/EmscriptenBuildFlags.cmake`) mismatches that ABI and crashes
  Unity's bundled LLVM 17 `wasm-ld` with a SIGSEGV inside its "Expand
  indirectbr instructions" pass -- seen deep in core OpenCV code (e.g.
  `cv::utils::getConfigurationParameterBool`), not anything module-specific,
  so this isn't fixable by trimming modules.

**Consuming the library in a Unity project:** drop the built `cvextern.a`
into `Assets/Plugins/WebGL/cvextern.a` (see
`Emgu.CV.Unity/Assets/Emgu.CV/Plugins/WebGL/` for the reference copy and its
`.meta`). Unity recognizes bare `.a` files as native plugins automatically by
folder convention; the `.meta`'s `PluginImporter` block should still
explicitly restrict it to the WebGL platform (`SetCompatibleWithPlatform`)
so it isn't accidentally pulled into Standalone/Android/iOS builds of the
same project. No C# code changes are needed to consume it: `CvInvoke.cs`
already special-cases `UNITY_WEBGL` (treats the native library as always
loaded, no dynamic `dlopen`), and the generated `CvInvokeEntryPoints.cs`
already emits `ExternLibrary = "__Internal"` for
`(__IOS__ || UNITY_IPHONE || UNITY_WEBGL) && !UNITY_EDITOR` -- exactly
Unity WebGL's static-linking P/Invoke model.

**Populating the managed C# source:** the checked-in `Emgu.CV.Unity` project
ships **no** Emgu.CV managed source at all -- only native-plugin placeholders
(per the `.meta`-only convention above) and the demo `.unity` scenes /
`Demo/*.cs` scripts that consume it. Opening the project or building any
scene fails immediately with `CS0234` errors (`The type or namespace name
'CvEnum' does not exist in the namespace 'Emgu.CV'`, etc.) until the source
is copied in. Two shell scripts at the project root do this (run from
`Emgu.CV.Unity/` on macOS/Linux; on Windows, `copy_unity_assets.ps1`/
`copy_demo_assets.ps1` run them through WSL):
```bash
cd Emgu.CV.Unity
./copy_unity_assets   # Emgu.CV / Emgu.CV.Contrib / Emgu.Util / Emgu.CV.OCR / Emgu.CV.Models source
./copy_demo_assets    # sample images + haarcascade + DrawMatches.cs for the other demo scenes
```
`copy_unity_assets` copies a **curated** subset (not a straight directory
copy) into `Assets/Emgu.CV/Assets/Scripts/<Module>/` -- notably excluding
`Emgu.CV/Cvb`, `Emgu.CV/PInvoke/{iOS,Android,Windows.Store}`, and a handful
of Contrib modules (Aruco, Mcc, Barcode, DepthAI) that are commented out in
the script itself; edit the script if a build needs one of those.
`copy_demo_assets` requires ImageMagick's `convert` on `PATH` (`brew install
imagemagick`) to convert the sample JPEGs to PNGs, and pulls
`box.png`/`box_in_scene.png` from
`Emgu.CV.Example/MAUI/MauiDemoApp/Resources/Raw/` and a haarcascade from
`opencv_contrib/`; it's only needed for `FeatureMatchingScene`/
`StitchScene`/`FaceDetectionScene`, not `HelloWorldScene`. Neither script's
output is meant to be committed -- like the native binaries, this is local
scaffolding regenerated from the scripts, not tracked in git. Two other gaps
to know about in this managed source, both already fixed in the checked-in
`Emgu.CV.Models` source but worth remembering if a future model file adds
new code the same way: `Clip.cs`/`MultilingualE5.cs`/`Siglip.cs`/
`SmolVlm2.cs`'s private tokenizer classes use `System.Text.Json` (not
available under Unity's scripting runtime), and `Yolo.cs` had one unguarded
`Emgu.CV.Cuda.CudaInvoke.HasCuda` reference (Unity projects never compile in
`Emgu.CV.Cuda`) sitting between two otherwise-correctly-guarded blocks --
both need `#if UNITY_EDITOR || UNITY_IOS || UNITY_ANDROID ||
UNITY_STANDALONE || UNITY_WEBGL` guards, or they break compilation of *any*
Unity build (all platforms, not just WebGL), not a WebGL-specific issue.
The tokenizers currently just throw `PlatformNotSupportedException` on
Unity rather than actually working there. **Future work**: the specific
`JsonDocument`/`JsonElement` pull-parsing API these files use is
reflection-free and IL2CPP/AOT-safe by design (unlike `JsonSerializer<T>`,
which needs source-generated contexts under AOT); the real gap is that
Unity doesn't ship `System.Text.Json` at all under any scripting backend.
Making it work would mean vendoring the compiled `System.Text.Json.dll`
(from NuGet) into `Assets/Plugins/`, plus the small transitive dependency
DLLs older/netstandard2.0-targeting builds need (`System.Buffers`,
`System.Memory`, `System.Numerics.Vectors`,
`System.Runtime.CompilerServices.Unsafe`,
`System.Threading.Tasks.Extensions`) -- none of which are vendored anywhere
in this Unity integration today -- and smoke-testing specifically on WebGL,
which is more restrictive about reflection/threading than desktop/mobile
IL2CPP targets.

**Building and verifying `HelloWorldScene` for WebGL end-to-end**, once the
source is copied in and `cvextern.a` is dropped into `Plugins/WebGL/`:
1. Open the project in the target Unity Editor version once (via Unity Hub
   or `unity-cli`) so it compiles the newly-copied scripts and resolves
   `Packages/manifest.json` -- a plain `-batchmode -quit` launch also works
   and is faster for CI, but a first-ever open is more reliable for surfacing
   compile errors from the copy scripts' output before spending time on a
   full WebGL build.
2. Build `HelloWorldScene.unity` for the `WebGL` target (via `unity-cli`,
   see below, or a small `BuildPlayerOptions` script targeting
   `Assets/Emgu.CV/Demo/HelloWorldScene.unity`). `WebGLBuildSettings.cs`
   (see above) fires automatically during this build and needs no manual
   `PlayerSettings` changes.
3. Serve the output locally (`python3 -m http.server <port>` from the build
   output directory) and open it in a browser. **Use a fresh, distinctive
   port for every rebuild** -- Unity's `[UnityCache]` IndexedDB layer and
   browser service-worker state persist per-origin across reloads, and a
   reused port (even one that feels "fresh" for the session) can silently
   serve a stale prior build's `.data`/`.wasm` files instead of the one just
   produced, with no error indicating this happened.
4. A clean run logs `EmguCV_SelfTest:...PASS` lines (from `HelloTexture.cs`'s
   `SelfTest`) to the browser console and renders the text overlay via the
   scene's `Canvas`/`Image`. An uncaught, message-less `Uncaught undefined`
   wasm trap instead most likely means `PlayerSettings.WebGL.exceptionSupport`
   reverted to `None` somehow (see above) -- check for that before suspecting
   memory or PNG.

**Headless build/verify** via `unity-cli`:
```bash
unity build --target WebGL --execute-method <YourBuildScript.Method> \
  --output-path ./Build/WebGL --editor-version <version> --no-tail
```
The build log streams to `<project>/Logs/build-WebGL-*.log` by default (also
written to `<project>/Logs/build-WebGL-*.log` when `--no-tail` is passed).
`unity build`'s own process exit code is not reliable on its own -- a C#
compile error can leave it at 0 even though `-executeMethod` never ran -- so
always grep the log for `error CS` and check for the literal line
`Build Finished, Result: Success.` (or `Failure.`) rather than trusting the
wrapper's exit code alone.

For a *minimal* native-only smoke test (no C# project involved), export a
trivial function with `EMSCRIPTEN_KEEPALIVE`, drop the resulting `.a` into
`Assets/Plugins/WebGL/`, and disassemble the built wasm with the Editor's
bundled `wasm-dis`
(`<Editor>/PlaybackEngines/WebGLSupport/BuildTools/Emscripten/binaryen/bin/wasm-dis`)
to confirm it appears under `(export "...")` with a real function body, not
as an unresolved import. This does **not** apply to a real cvextern.a build:
`cve*` functions are called directly from IL2CPP-generated C++ (not
JS-exported), and release builds pass `-g0`, so their names are stripped
from the wasm binary entirely -- a clean `Build Finished, Result: Success.`
with no `error CS`/`wasm-ld` lines in the log is the correct signal there.

### Ubuntu Release Package

The CMake build is pre-configured in `platforms/ubuntu/<version>/build/` (e.g. `platforms/ubuntu/22.04/build/`). To build all NuGet packages and CPack archives in one go:

```bash
cd platforms/ubuntu/<version>/build
cmake --build . --config Release --parallel $(nproc)
cpack
```

This produces:
- **NuGet packages** in `platforms/nuget/` — `Emgu.CV.*.nupkg`, `Emgu.CV.Bitmap.*.nupkg`, `Emgu.CV.Models.*.nupkg`, `Emgu.CV.runtime.ubuntu-<version>-x64.*.nupkg`
- **CPack archives** in `platforms/ubuntu/<version>/build/` — `libemgucv-ipp-<version>.sh`, `.tar.gz`, `.tar.Z`

To reconfigure from scratch:
```bash
cd platforms/ubuntu/<version>
./cmake_configure
```

By default `cmake_configure` (Ubuntu and Debian) links the system copies of the image codec
libraries (libtiff, libpng, libjpeg, libwebp, OpenJPEG) and libgeotiff installed by
`apt_install_dependency`. OpenCV falls back to its bundled copy for any library it can't find.
Add `--build-from-source` anywhere in the arguments (e.g. `./cmake_configure mini
--build-from-source`) to build them, plus PROJ, from source and link them statically instead.
`libcvextern.so` then doesn't need them installed at runtime (emgucv/emgucv#1090), but it does
need `libsqlite3.so.0`, which PROJ uses. In CMake terms, the switch sets OpenCV's `BUILD_<LIB>`
options and Emgu's `EMGU_CV_USE_SYSTEM_GEOTIFF` (default `ON`). zlib always comes from the
system on Linux.

### Running Tests
```bash
dotnet test Emgu.CV.Test/Emgu.CV.Test.Net/Emgu.CV.Test.Net.csproj
```

Run a single test (by name filter):
```bash
dotnet test Emgu.CV.Test/Emgu.CV.Test.Net/Emgu.CV.Test.Net.csproj --filter "TestName"
```

Test files (NUnit) are in `Emgu.CV.Test/` as `AutoTest*.cs`.

When testing a `mini` or `core` native build, set `EMGU_CV_TEST_SKIP_MISSING_MODULES=1` to skip the tests that need
OpenCV modules the build leaves out. Leave it unset for a full build, where a missing module is a real failure.

After changing a native function or its C# declaration, run the interop check. It reads the source only,
so it needs no build:
```bash
python3 tests/interop/check_interop.py
```
It reports P/Invoke signatures that don't match the native ones, native functions missing
`CVAPI_CATCH_CV_ERRORS`, C# calls missing `CvInvoke.CheckError()`, and optional C# arguments that the native code
uses without a null check (a crash that can't be caught). CI fails if it reports anything.
Deliberate exceptions are listed at the top of the script.

### Cleaning the Repository

To remove all build outputs and generated files from the repository and every
submodule in one go:

```bash
./miscellaneous/git-clean
```
On Windows, run `.\miscellaneous\git-clean.ps1`; add `-KeepBinary` to keep `libs/`.

The script runs `git clean -d -f -x` in each submodule (opencv, opencv_contrib,
opencv_extra, eigen, vtk, tesseract, leptonica, depthai-core, hdf5) and finally in the repository root. It deletes
**every untracked file**, including:

- CMake build trees (`build_x86_64/`, `platforms/ubuntu/*/build/`,
  `platforms/emscripten/build_dotnet/`, etc.)
- Native binaries under `libs/`
- Generated sources (`*.g.cs`, `Util/VectorOf*.cs`, `Directory.Build.props`,
  `CvInvokeEntryPoints.cs`) — these are recreated by the next CMake configure
- NuGet packages in `platforms/nuget/`
- All `bin/` and `obj/` directories

Before running it, commit (or move out of the tree) any untracked file you
want to keep — uncommitted patches, notes, or downloaded models are deleted
without confirmation. Modified *tracked* files are not affected. After a
clean, the relevant platform `cmake_configure` script must be re-run before
anything can be built.

### C# Project Structure
Projects share source via `.projitems` files (MSBuild Shared Projects):
- `Emgu.CV/Emgu.CV.Shared.projitems` — core OpenCV wrapper
- `Emgu.CV.Contrib/Emgu.CV.Contrib.projitems` — contrib modules (aruco, text, MCC, etc.)
- `Emgu.CV.Cuda/Emgu.CV.Cuda.projitems` — CUDA/GPU support
- `Emgu.CV.OCR/Emgu.CV.OCR.projitems` — Tesseract OCR

Platform runtime libraries (which native DLLs to load) are in `Emgu.CV.Runtime/`:
- `Windows/`, `Mac/`, `Debian/`, `Ubuntu/`, `RHEL/`, `UWP/`, `Maui/`

The entry point project for the main managed assembly is `Emgu.CV/NetStandard/Emgu.CV.csproj`.

### P/Invoke Pattern
All native calls go through the static partial class `CvInvoke` (in `namespace Emgu.CV`). Core wrappers live in `Emgu.CV/PInvoke/`; module-specific wrappers live in their own folder alongside the corresponding C# classes (e.g., `Emgu.CV/Geometry/GeometryInvoke.cs`, `Emgu.CV/Photo/CvInvokePhoto.cs`). All files contribute to the same `partial class CvInvoke`.
- Native library constant: `CvInvoke.ExternLibrary = "cvextern"`
- Calling convention: `CallingConvention.Cdecl`
- Bool marshaling: `UnmanagedType.U1`
- Native function naming convention: `cve` prefix (e.g., `cveMatIsContinuous`)

### Code Generation (Do Not Edit Generated Files)
CMake generates several files automatically — **never edit these manually**:

- `Emgu.CV/PInvoke/CvInvokeEntryPoints.cs` — library name constants
- `Emgu.CV/**/*.g.cs` — P/Invoke stubs generated from `Emgu.CV.Extern/**/*_property.h` files
- `Emgu.CV/Util/VectorOf*.cs` — vector wrappers generated from templates in `Emgu.CV.Extern/cmake/`
- Same pattern applies under `Emgu.CV.Contrib/`, `Emgu.CV.Cuda/`, etc.

The C headers (`*_property.h`) and the CMake templates (`Emgu.CV.Extern/cmake/*.cs.in`, `*.cpp.in`, `*.h.in`) are the sources of truth for generated code.

### Native Library Layout
After building, native binaries land in `libs/runtimes/<rid>/native/` and are referenced by the NuGet packages in `platforms/nuget/`.

### Third-party Dependencies
- `opencv/` — OpenCV source (built as part of CMake)
- `Emgu.CV.Extern/tesseract/` — Tesseract OCR + Leptonica
- `hdf5/`, `eigen/`, `vtk/` — optional components
- `build_x86_64/` — CMake build directory (generated, do not add to git)

### Platform Solutions
- `Solution/Windows.Desktop/` — Windows desktop
- `Solution/Android/`, `Solution/iOS/`, `Solution/Mac/` — mobile/macOS
- `Solution/Ubuntu/` — Linux
- `Solution/CrossPlatform/` — multi-target

## Key Conventions

- The assembly is strong-named using `Emgu.CV.snk`.
- `UNSAFE_ALLOWED` and `AllowUnsafeBlocks` are enabled project-wide.
- `NETSTANDARD` is defined in Debug builds.
- When adding a new native C++ property/method exposed to C#: add the declaration to `Emgu.CV.Extern/<module>/<class>_property.h`, add the implementation to the corresponding `.cpp`, add a `CREATE_OCV_CLASS_PROPERTY` call in `Emgu.CV.Extern/cmake/PropertyInvocations.cmake` (included from `Emgu.CV.Extern/CMakeLists.txt`) pointing to the correct module folder and include header, then re-run CMake to regenerate the `.g.cs` file. Do not write `.g.cs` files by hand. The macro itself is defined in `Emgu.CV.Extern/cmake/CodeGenMacros.cmake`.
- When adding a new `VectorOf*` collection type: use the CMake `CREATE_VECTOR_CS` macro (defined in `Emgu.CV.Extern/cmake/CodeGenMacros.cmake`, most invocations colocated there; a few module-specific ones live in `Emgu.CV.Extern/cmake/PropertyInvocations.cmake`) rather than writing the wrapper manually.
- When adding a new OpenCV module wrapper: create `Emgu.CV.Extern/<module>/<module>_c.h` and `<module>_c.cpp` for the C++ side (guard all implementations with `#ifdef HAVE_OPENCV_<MODULE>` / `throw_no_<module>()` fallback); create a matching `Emgu.CV/<Module>/` folder for the C# wrappers; add `<Compile Include="$(MSBuildThisFileDirectory)<Module>\*.cs" />` to `Emgu.CV/Emgu.CV.Shared.projitems`.
- Native functions reachable from C# that can hit `CV_Error(...)` (directly or via any OpenCV call) must wrap their body in `try { ... } CVAPI_CATCH_CV_ERRORS(returnValueOnError)` (or `CVAPI_CATCH_CV_ERRORS_VOID` for `void` functions) from `Emgu.CV.Extern/emgu_error.h`. A managed exception thrown from inside the `redirectError` callback would need to unwind across the native call frame that invoked it, which the .NET runtime treats as fatal — so the native exception must be caught locally instead, and the corresponding C# wrapper must call `CvInvoke.CheckError()` right after the P/Invoke call to raise the equivalent `CvException` safely, from managed code. This pattern has been rolled out across essentially every module (core, imgproc, video, objdetect, dnn, calib, features, face, photo, stitching, ximgproc, videoio, imgcodecs, ml, xfeatures2d, tracking, tesseract, flann, xphoto, quality, cuda, and more) — new native entry points should follow the same pattern rather than being treated as an exception. Set `EMGU_CV_DISABLE_ERROR_HANDLER=1` to exercise the fallback path used on platforms (iOS, MacCatalyst, Blazor/WASM, Unity WebGL) that never register a `redirectError` callback.
  - This applies to `*Release` functions too, not just functions that do real work — wrap them the same way (e.g. `cveMatRelease` in `Emgu.CV.Extern/core/mat_c.cpp`: `try { delete* mat; *mat = 0; } CVAPI_CATCH_CV_ERRORS_VOID`). It costs nothing (`delete` essentially never throws) and removes a crash vector if it ever did.
  - But the managed `Dispose()`/`DisposeObject()` caller should *not* call `CvInvoke.CheckError()` after the release P/Invoke (see `Mat.DisposeObject()` in `Emgu.CV/Core/Mat.cs`, which calls `MatInvoke.cveMatRelease(ref _ptr)` with no following `CheckError()`). Throwing from `Dispose()`/a finalizer is discouraged in .NET — it can mask the real exception in a `using`/`finally` block and is especially dangerous off a finalizer thread — so any error the native side did record is deliberately left unsurfaced on the disposal path. Wrap natively for crash-safety; stay silent managed-side for correct disposal semantics.
- Root `CMakeLists.txt` and `Emgu.CV.Extern/CMakeLists.txt` are thin entry points: most of their logic lives in included `cmake/*.cmake` files (e.g. `cmake/PlatformDetection.cmake`, `cmake/NugetIds.cmake` at the root; `Emgu.CV.Extern/cmake/PropertyInvocations.cmake`, `Emgu.CV.Extern/cmake/BuildCvExternTarget.cmake` under Extern). `include()` doesn't create a new variable scope or change `CMAKE_CURRENT_SOURCE_DIR`, so these behave identically to inline code — look there first before assuming logic is missing.
