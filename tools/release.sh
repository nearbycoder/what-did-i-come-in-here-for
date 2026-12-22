#!/bin/bash
# tools/release.sh [Windows Linux Mac Android iOS Sim Web]: build and package every download into dist/release
R=$(cd "$(dirname "$0")/.." && pwd); O=$R/dist/release; B=$R/dist/build; N=What-Did-I-Come-In-Here-For; P="What Did I Come In Here For"; mkdir -p "$O" "$B"; cd "$R" || exit 1
u() { LOG="$R/dist/$1.log" tools/unity.sh Build -buildTarget "$2" -to "$1" -out "$3" && ! grep -m1 "Couldn't find the required resources" "$R/dist/$1.log"; }
# Unity 7 beta's build cache sometimes hands back a player with shaders missing, which draws black and logs nothing. Their file is then ~300 KB short.
# If this trips: delete game/Library/PlayerDataCache/<platform> and build again.
shaders() { local n; n=$(find "$2" -name globalgamemanagers.assets -exec stat -f %z {} \; | head -1); [ "${n:-0}" -ge "$3" ] || { echo "$1: shaders missing (${n:-0} of $3 bytes)"; exit 1; }; }
for t in ${@:-Windows Linux Mac Android iOS Sim Web}; do echo "== $t"; case $t in
Mac) u Mac OSXUniversal "$B/Mac/$P.app" || exit 1; shaders Mac "$B/Mac" 1250000; "$R/tools/smoke.sh" "$B/Mac/$P.app" || exit 1; codesign --force --deep -s - "$B/Mac/$P.app"; ditto -c -k --keepParent "$B/Mac/$P.app" "$O/$N-macOS.zip";;
Windows) u Windows Win64 "$B/Windows/$P/$P.exe" || exit 1; shaders Windows "$B/Windows" 1390000; (cd "$B/Windows" && zip -qr -X "$O/$N-Windows-x64.zip" "$P" -x '*DoNotShip*' '*BackUpThisFolder*');;
Linux) u Linux Linux64 "$B/Linux/$P/$P.x86_64" || exit 1; shaders Linux "$B/Linux" 2740000; COPYFILE_DISABLE=1 tar --exclude '*DoNotShip*' --exclude '*BackUpThisFolder*' -C "$B/Linux" -czf "$O/$N-Linux-x64.tar.gz" "$P";;
Android) # shellcheck disable=SC1091
  [ -f signing/env ] && . signing/env; u Android Android "$O/$N-Android-arm64.apk" || exit 1;;
iOS) u iOS iOS "$B/iOS" || exit 1; xcodebuild -project "$B/iOS/Unity-iPhone.xcodeproj" -scheme Unity-iPhone -configuration Release -sdk iphoneos -derivedDataPath "$B/iOS-dd" CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY= build > "$R/dist/xcode-ios.log" 2>&1 || { tail -20 "$R/dist/xcode-ios.log"; exit 1; }
  A=$(ls -d "$B/iOS-dd/Build/Products/"*iphoneos/*.app | head -1); mkdir -p "$B/ipa/Payload"; rsync -a --delete "$A" "$B/ipa/Payload/"; (cd "$B/ipa" && zip -qr -X -FS "$O/$N-iOS-unsigned.ipa" Payload);;
Sim) u Sim iOS "$B/Sim" || exit 1; xcodebuild -project "$B/Sim/Unity-iPhone.xcodeproj" -scheme Unity-iPhone -configuration Release -sdk iphonesimulator -derivedDataPath "$B/Sim-dd" CODE_SIGN_IDENTITY=- CODE_SIGNING_REQUIRED=NO ARCHS=arm64 build > "$R/dist/xcode-sim.log" 2>&1 || { tail -20 "$R/dist/xcode-sim.log"; exit 1; }
  A=$(ls -d "$B/Sim-dd/Build/Products/"*iphonesimulator/*.app | head -1); ditto -c -k --keepParent "$A" "$O/$N-iOS-Simulator-arm64.zip";;
Web) u Web WebGL "$R/dist/Web" || exit 1;;
esac; done
(cd "$O" && shasum -a 256 $N-* > SHA256SUMS && ls -la)
