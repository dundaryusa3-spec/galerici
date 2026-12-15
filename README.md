# Sosy's Workbench for iPhone

This branch builds an unsigned iOS package of the modified Godot C# project from the supplied game files. It is independent of the gallery simulator on the main branch.

## Download

Open [the workflow runs](https://github.com/dundaryusa3-spec/galerici/actions?query=branch%3Asosy-ios-intel) and select a successful **Sosy iPhone IPA** build. Download the **Sosys-Workbench-iPhone** artifact and extract the outer ZIP. Keep the inner `Sosys-Workbench-unsigned.ipa` intact. Its checksum is in `SHA256.txt`.

The build is for physical arm64 devices running iOS 15 or later. It contains no signing identity or provisioning profile. Install with your own Apple signing identity and a compatible provisioning profile. Sideloading tools such as AltStore can sign the IPA at installation. This is not a TestFlight or App Store build.

## Build

The workflow runs on an Intel Mac with macOS 26. The build host is x86_64 and the app target is ios-arm64. To reproduce it on that platform, install Xcode with the iPhoneOS SDK and .NET SDK 10.0.405, select Xcode with xcode-select, and run this from the repository root.

```sh
bash ios/build.sh
```

The build caches verified Godot 4.7.2 archives, compiles the game with NativeAOT for the device only, and builds the Godot host in parallel. It checks the package, the architecture of both binaries and the exported C# entry point. Files appear in `dist/`. These checks do not establish that every repair, audio output or online feature works on an iPhone.

## Project layout

- `src` and `shared` contain the recovered C# project and gameplay changes. The internal assembly name remains ServisJaya because the Godot bindings and project metadata refer to it.
- `ios/shell` is used for Xcode project generation. The exported placeholder pack is replaced before Xcode builds the application. The actual entry scene is `scenes/Boot.tscn`.
- `ios/pack.gd` packages the ready-to-use resources in `.godot/imported`, the compiled scene, script paths and raw data. Keep the hidden .godot folder. Reimporting the project in the editor can discard assets whose original inputs are unavailable.
- `Godot-LICENSE.txt` includes engine license information. The in-game PC uses the [Windows XP wallpaper](https://en.wikipedia.org/wiki/File:Bliss_(Windows_XP).png).
