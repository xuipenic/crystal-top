# CRYSTAL top 💎

CRYSTAL top is a blue-themed Windows desktop app built with **WPF / .NET 8**.

## Modules in preview 0.1
- **Crystal Browser** — WebView2 browser with address navigation, back, forward and reload.
- **Crystal Phone** — virtual phone home screen and a simple notes window.
- **Crystal Cat** — virtual cat with feeding, playing, petting, hunger and happiness meters.

## Build with GitHub Actions
Every push to `main` starts the workflow in **Actions → Build CRYSTAL top**. The workflow publishes a self-contained Windows x64 build and uploads it as the artifact **CRYSTAL-top-Windows-x64**.

To download it:
1. Open the repository's **Actions** tab.
2. Select the latest **Build CRYSTAL top** run.
3. Wait until it finishes successfully.
4. Download **CRYSTAL-top-Windows-x64** under Artifacts.

## Local build
Requires .NET 8 SDK and Windows:
```powershell
dotnet restore CRYSTAL_top.csproj
dotnet run --project CRYSTAL_top.csproj
```

The browser requires Microsoft Edge WebView2 Runtime. Most current Windows installations already include it.

## Status
This is an early preview. The phone gallery and calculator are placeholders; cat state is currently kept only while the app remains open.