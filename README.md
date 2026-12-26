# Dr. Windows Widget

**English** | [Deutsch](README.de.md)

[![Build and tests](https://github.com/tscholze/dotnet-w11-drwfeed/actions/workflows/ci.yml/badge.svg)](https://github.com/tscholze/dotnet-w11-drwfeed/actions/workflows/ci.yml)

*By fans, for fans*

A widget for the Windows 11 Widgets Board that shows the latest articles from the
[RSS feed of Dr. Windows](https://www.drwindows.de/news/feed), a German news site about Windows and Microsoft.
Written in C# with .NET 10 and the Windows App SDK. The widget and the articles are in German.

| Three sizes | Light and dark |
|---|---|
| ![Widget in the small, medium and large sizes](docs/images/sizes.png) | ![Widget in the light and dark themes](docs/images/themes.png) |

*Rendered preview with sample articles*

## Features

- **Three sizes:** Small shows one article, medium shows three, and large shows a lead story with a big image plus two more.
- **Light and dark:** The Dr. Windows blue background follows your Windows theme.
- **Straight to the article:** One click opens the article in your browser.
- **Up to date:** The feed is loaded every 30 minutes, when you select "Aktualisieren" (refresh), and when you open
  the Widgets Board and the articles are more than 5 minutes old.
- **Offline:** Without a connection, the last loaded articles stay visible and the footer of the medium and large
  sizes shows "Offline".

## Requirements

- Windows 11, version 22H2 or later
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Windows App Runtime](https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads) 2.7.2 or later
- Developer Mode turned on, because the package is not signed

## Install

```powershell
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

Then open the Widgets Board with Win+W, select "+" and pin "Dr. Windows News". If it is missing from the list,
sign out of Windows and sign in again.

The widget runs directly from the `deploy` folder, so keep that folder. To update, run `install.ps1` again.

## Uninstall

```powershell
Get-AppxPackage DrWindowsWidget | Remove-AppxPackage
```

## Development

| File | Purpose |
|---|---|
| `src/DrWindowsWidget/WidgetProvider.cs` | Interface to the Widgets Board |
| `src/DrWindowsWidget/Feed.cs` | Loads, parses and caches the feed |
| `src/DrWindowsWidget/Card.cs` | Data for the card |
| `src/DrWindowsWidget/Templates/news.json` | Layout as an Adaptive Card |
| `src/DrWindowsWidget/WelcomeDialog.cs` | Instructions shown when started from the Start menu |
| `src/DrWindowsWidget/Package.appxmanifest` | Package and widget registration |

Run the tests:

```powershell
dotnet test tests\DrWindowsWidget.Tests
```

Every push to `main` and every pull request runs the tests and builds the packages for x64 and ARM64.

Texts, images and instructions for the Microsoft Store are in [store](store/README.md) (in German).

## Privacy

The widget does not collect any personal data. See the [privacy policy](PRIVACY.md) (in German) for details.

## License

The source code is available under the [MIT License](LICENSE). The articles, the images and the name Dr. Windows
belong to their respective owners.
