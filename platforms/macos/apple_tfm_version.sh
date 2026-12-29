#!/usr/bin/env bash
# Prints the iOS/MacCatalyst platform version to put in the .NET TFM
# (net<N>.0-ios<VERSION> / net<N>.0-maccatalyst<VERSION>) for the installed Xcode.
# An empty result means the bare TFM, i.e. the workload's newest bindings.
#
# The bare TFM resolves to the newest bindings in the installed .NET workload,
# which require the matching Xcode, so it breaks whenever the workload moves ahead
# of Xcode (MT4162, "not available in MacCatalyst 27.2"). Every .NET version also has
# one baseline platform version that all its workloads keep shipping: 26.0 for .NET 10
# and 27.2 for .NET 11. Use that wherever Xcode has it. In-between versions
# such as 26.5 disappear once a newer workload is installed.
# Update the table below for a new .NET version.
#
# Set EMGU_IOS_TFM_VERSION to override the detection.

if [ -n "${EMGU_IOS_TFM_VERSION+x}" ]; then
    echo "$EMGU_IOS_TFM_VERSION"
    exit 0
fi

SDK_VERSION="$(xcrun --sdk iphoneos --show-sdk-version 2>/dev/null)"
if [[ ! "$SDK_VERSION" =~ ^([0-9]+)\.([0-9]+) ]]; then
    echo "apple_tfm_version.sh: could not read the iOS SDK version from xcrun; using the bare TFM" >&2
    echo ""
    exit 0
fi
MAJOR=${BASH_REMATCH[1]}
MINOR=${BASH_REMATCH[2]}
DOTNET_MAJOR="$(dotnet --version 2>/dev/null | cut -d. -f1)"

if [ "$DOTNET_MAJOR" = 11 ] && { [ "$MAJOR" -gt 27 ] || { [ "$MAJOR" -eq 27 ] && [ "$MINOR" -ge 2 ]; }; }; then
    echo "27.2"
elif [ "$MAJOR" -ge 27 ]; then
    echo ""
elif [ "$MAJOR" -eq 26 ]; then
    echo "26.0"
else
    echo "apple_tfm_version.sh: iOS SDK $SDK_VERSION is older than any platform version this table knows; using the bare TFM" >&2
    echo ""
fi
