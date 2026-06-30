# WingetHello

WingetHello is a tiny Windows demo application for GitHub Releases and WinGet packaging.

It opens a native Windows window that says:

> Hello from GitHub + WinGet!

## Build

```powershell
dotnet publish .\src\WingetHello\WingetHello.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o .\artifacts\publish
dotnet tool restore
dotnet wix build .\installer\Product.wxs -d PublishDir=.\artifacts\publish -o .\artifacts\WingetHello-1.0.0-win-x64.msi
```

## License

MIT
