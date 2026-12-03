This is a basic MAUI project based on the dotnet MAUI template. It should display the Emgu CV / Open CV build information.

It uses Emgu CV from the `Emgu.CV.runtime.maui.mini` NuGet package (see `BuildInfo.csproj`), the way an
application of your own would. The mini package has no DNN module, so the About page reports DNN as not
available.

Requirements: the .NET 11 SDK with the MAUI workload. The package's iOS and Mac Catalyst builds need
Xcode 27.

To make sure you have dotnet MAUI workload installed, open the terminal and run this 
> dotnet workload restore

To restore the nuget package, in the terminal run this command:
> dotnet restore
 
To build the Mac OS MAUI App and run it, use this command:
> dotnet build -t:Run -f net11.0-maccatalyst

To build the iOS MAUI app and run it on an ios simulator, use this command:
> dotnet build -t:Run -f net11.0-ios

To build the iOS MAUI .ipa file for iOS device, use this command:
> dotnet publish -f net11.0-ios -c Release -r ios-arm64 --self-contained

To build the iOS MAUI app and run it on an iOS device, use this command:
> dotnet build -t:Run -f net11.0-ios -c Release -r ios-arm64 --self-contained -p:_DeviceName={YOUR_IOS_DEVICE_UUID}

To find the connected iOS device UUID, use this command:
> xcrun xctrace list devices

To build the Android MAUI app, first start up an Android simulator (or connect to an Android device), then use the following command and build and run the Android app:
> dotnet build -t:Run -f net11.0-android

For Windows build, you can use Visual Studio on windows. To build and run it as a plain .exe instead
(no MSIX packaging; it needs the Windows App Runtime 2.7 installed), use:
> dotnet build -f net11.0-windows10.0.19041.0 -p:WindowsPackageType=None

then run `bin\Debug\net11.0-windows10.0.19041.0\win-x64\BuildInfo.exe`.
