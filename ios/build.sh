#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
work="$PWD/build"
cache="${SOSY_CACHE:-$work/cache}"
mkdir -p "$work" dist
python3 ios/fetch.py "$cache"

# Generate the Xcode project in isolation so the editor cannot reimport game assets.
stage="$(mktemp -d "$work/ios.XXXXXX")"
mkdir -p "$stage/shell" "$stage/xcode" "$stage/Payload"
ditto -x -k "$cache/editor.zip" "$stage"
resources="$stage/Godot_mono.app/Contents/Resources"
godot="$stage/Godot_mono.app/Contents/MacOS/Godot"
unzip -oq "$resources/GodotSharp/Tools/nupkgs/Godot.NET.Sdk.4.7.2.nupkg" 'Sdk/iOS.*' -d "$stage"
cp ios/shell/{icon.png,project.godot,export_presets.cfg,Launch.tscn} "$stage/shell/"
printf '\ncustom_template/release="%s/ios.zip"\n' "$cache" >> "$stage/shell/export_presets.cfg"

# NativeAOT compiles only the device slice. Keep the game and engine builds independent.
dotnet publish ServisJaya.csproj -c Release -r ios-arm64 --self-contained true \
  -p:GodotIOS="$stage/Sdk" -p:XCodePath="$(xcode-select -p)" -o "$stage/native" > "$work/publish.log" 2>&1 &
native_pid=$!
"$godot" --headless --path "$stage/shell" --export-release iOS "$stage/xcode/Sosy.ipa"
"$godot" --headless --path "$stage/shell" --script "$PWD/ios/pack.gd" -- "$PWD" "$stage/xcode/Sosy.pck"
xcodebuild -project "$stage/xcode/Sosy.xcodeproj" -scheme Sosy -sdk iphoneos \
    -configuration Release -destination 'generic/platform=iOS' -derivedDataPath "$work/DerivedData" \
    -quiet CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY="" DEVELOPMENT_TEAM="" build
if ! wait "$native_pid"; then
    tail -80 "$work/publish.log"
    exit 1
fi
app="$stage/Payload/Sosy.app"
ditto "$work/DerivedData/Build/Products/Release-iphoneos/Sosy.app" "$app"
cmp "$stage/xcode/Sosy.pck" "$app/Sosy.pck"
lib="$app/Frameworks/ServisJaya.dylib"
mkdir -p "$app/Frameworks"
cp "$stage/native/ServisJaya.dylib" "$lib"
for data in "$stage/native/"*.dat; do
    if [[ -f "$data" ]]; then cp "$data" "$app/"; fi
done
plutil -lint "$app/Info.plist"
lipo "$app/Sosy" -verify_arch arm64
lipo "$lib" -verify_arch arm64
nm -gU "$lib" > "$stage/exports.txt"
grep -F '_godotsharp_game_main_init' "$stage/exports.txt"
(cd "$stage" && zip -qry -1 Sosys-Workbench-unsigned.ipa Payload)
unzip -tq "$stage/Sosys-Workbench-unsigned.ipa"
mv "$stage/Sosys-Workbench-unsigned.ipa" dist/
(cd dist && shasum -a 256 Sosys-Workbench-unsigned.ipa > SHA256.txt)
rm -rf "$stage"
