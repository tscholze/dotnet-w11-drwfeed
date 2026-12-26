# Dr. Windows Widget

[English](README.md) | **Deutsch**

[![Build und Tests](https://github.com/tscholze/dotnet-w11-drwfeed/actions/workflows/ci.yml/badge.svg)](https://github.com/tscholze/dotnet-w11-drwfeed/actions/workflows/ci.yml)

*Von Fans für Fans*

Ein Widget für das Windows-11-Widgetboard, das die neuesten Artikel aus dem
[RSS-Feed von Dr. Windows](https://www.drwindows.de/news/feed) anzeigt. Geschrieben in C# mit .NET 10
und dem Windows App SDK.

| Drei Größen | Hell und Dunkel |
|---|---|
| ![Widget in den Größen Klein, Mittel und Groß](docs/images/sizes.png) | ![Widget im hellen und im dunklen Design](docs/images/themes.png) |

*Gestaltete Vorschau mit Beispielartikeln*

## Funktionen

- **Drei Größen:** Klein zeigt einen Artikel, Mittel drei, Groß einen Aufmacher mit großem Bild und zwei weitere.
- **Hell und Dunkel:** Der Hintergrund in Dr.-Windows-Blau passt sich dem Windows-Design an.
- **Direkt zum Artikel:** Ein Klick öffnet den Beitrag im Browser.
- **Aktuell:** Der Feed wird alle 30 Minuten geladen, außerdem über „Aktualisieren“ und beim Öffnen des
  Widgetboards, wenn der Stand älter als 5 Minuten ist.
- **Offline:** Ohne Verbindung bleiben die zuletzt geladenen Artikel stehen, und die Fußzeile in Mittel und Groß zeigt „Offline“.

## Voraussetzungen

- Windows 11 ab Version 22H2
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Windows App Runtime](https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads) ab Version 2.7.2
- Eingeschalteter Entwicklermodus, weil das Paket nicht signiert ist

## Installieren

```powershell
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

Danach das Widgetboard mit Win+W öffnen, auf „+“ klicken und „Dr. Windows News“ anheften. Fehlt es in der
Liste, hilft es, sich bei Windows ab- und wieder anzumelden.

Das Widget läuft direkt aus dem Ordner `deploy`, der deshalb erhalten bleiben muss. Zum Aktualisieren
`install.ps1` erneut ausführen.

## Entfernen

```powershell
Get-AppxPackage DrWindowsWidget | Remove-AppxPackage
```

## Entwickeln

| Datei | Aufgabe |
|---|---|
| `src/DrWindowsWidget/WidgetProvider.cs` | Schnittstelle zum Widgetboard |
| `src/DrWindowsWidget/Feed.cs` | Feed laden, auswerten und zwischenspeichern |
| `src/DrWindowsWidget/Card.cs` | Daten für die Karte |
| `src/DrWindowsWidget/Templates/news.json` | Layout als Adaptive Card |
| `src/DrWindowsWidget/WelcomeDialog.cs` | Anleitung beim Start aus dem Startmenü |
| `src/DrWindowsWidget/Package.appxmanifest` | Paket- und Widget-Registrierung |

Tests ausführen:

```powershell
dotnet test tests\DrWindowsWidget.Tests
```

Bei jedem Push auf `main` und in jedem Pull Request laufen die Tests, und die Pakete für x64 und ARM64 werden gebaut.

Texte, Bilder und Anleitung für den Microsoft Store liegen unter [store](store/README.de.md).

## Datenschutz

Das Widget erhebt keine personenbezogenen Daten. Details stehen in der [Datenschutzerklärung](PRIVACY.de.md).

## Lizenz

Der Quellcode steht unter der [MIT-Lizenz](LICENSE). Artikel, Bilder und der Name Dr. Windows gehören ihren
jeweiligen Rechteinhabern.
