# Einreichung im Microsoft Store

[English](README.md) | **Deutsch**

## Vor der Einreichung

- [ ] Erlaubnis von Dr. Windows für Name, Artikel und Bilder einholen und als Nachweis bereithalten
- [ ] Entwicklerkonto anlegen und den App-Namen im Partner Center reservieren
- [ ] `Name`, `Publisher` und `PublisherDisplayName` aus dem Partner Center in
      `src/DrWindowsWidget/Package.appxmanifest` eintragen
- [ ] Version erhöhen, wenn schon eine eingereicht wurde. Die erste Stelle darf nicht 0 sein, die letzte muss 0 sein.
- [ ] Windows App Certification Kit ausführen
- [ ] ARM64-Paket auf einem ARM-Gerät testen
- [ ] Mindestens einen echten Screenshot des Widgetboards ergänzen. Die Bilder in `images` sind gestaltete
      Darstellungen mit Beispielartikeln.

## Pakete bauen

```powershell
dotnet build src\DrWindowsWidget -c Release -p:Platform=x64 -p:GenerateAppxPackageOnBuild=true -p:UapAppxPackageBuildMode=StoreUpload -p:AppxBundle=Never
```

```powershell
dotnet build src\DrWindowsWidget -c Release -p:Platform=ARM64 -p:GenerateAppxPackageOnBuild=true -p:UapAppxPackageBuildMode=StoreUpload -p:AppxBundle=Never
```

Die beiden `.msixupload`-Dateien liegen danach unter `src\DrWindowsWidget\AppPackages` und werden zusammen
hochgeladen. Eine eigene Signatur ist nicht nötig, der Store signiert die Pakete.

## Store-Eintrag (Deutsch)

Der englische Store-Eintrag steht in der [englischen Fassung](README.md#store-listing-english).

### Kurzbeschreibung

> Von Fans für Fans: die neuesten Artikel von Dr. Windows direkt in deinem Windows-11-Widgetboard.

### Beschreibung

> Von Fans für Fans: Mit diesem Widget hast du die neuesten Artikel von Dr. Windows immer im Blick, direkt im Widgetboard von Windows 11.
>
> Öffne das Widgetboard mit Win+W und sieh sofort, was es Neues rund um Windows und Microsoft gibt. Ein Klick öffnet den Artikel in deinem Browser.
>
> Wähle die Größe, die zu dir passt: Klein zeigt den neuesten Artikel, Mittel die letzten drei und Groß einen Aufmacher mit großem Bild und zwei weitere. Der blaue Hintergrund passt sich dem hellen und dunklen Windows-Design an.
>
> Die Artikel werden alle 30 Minuten aktualisiert oder sofort, wenn du auf „Aktualisieren“ klickst. Ohne Internetverbindung bleiben die zuletzt geladenen Artikel sichtbar.
>
> So geht's los: Widgetboard öffnen, auf „+“ klicken und „Dr. Windows News“ anheften.
>
> Voraussetzung ist Windows 11 ab Version 22H2 mit aktiviertem Widgetboard. Das Widget ist kostenlos, zeigt keine Werbung und kommt ohne Konto aus. Der Quellcode ist auf GitHub verfügbar.

### Neuigkeiten in dieser Version

> Von Fans für Fans: Das ist die erste Version. Viel Spaß beim Lesen!

### Produktfeatures

- Die neuesten Artikel von Dr. Windows im Widgetboard
- Drei Größen: Klein, Mittel und Groß
- Passt sich dem hellen und dunklen Design an
- Aktualisiert sich alle 30 Minuten
- Zeigt die letzten Artikel auch ohne Verbindung
- Ohne Werbung und ohne Konto

### Suchbegriffe

Windows, Nachrichten, News, Widget, RSS, Microsoft, Technik

### Bilder

| Datei | Verwendung | Bildunterschrift |
|---|---|---|
| `images/screenshot-1-uebersicht.png` | Screenshot 1 | Von Fans für Fans: Dr. Windows im Widgetboard |
| `images/screenshot-2-groessen.png` | Screenshot 2 | Klein, Mittel oder Groß |
| `images/screenshot-3-hell-dunkel.png` | Screenshot 3 | Passt zum hellen und dunklen Design |
| `images/screenshot-4-aktuell.png` | Screenshot 4 | Immer auf dem neuesten Stand |
| `images/app-tile-300x300.png` | App-Kachelsymbol 1:1 | |
| `images/hero-1920x1080.png` | Titelbild 16:9 | |

## Angaben im Partner Center

| Feld | Vorschlag |
|---|---|
| Kategorie | Nachrichten und Wetter |
| Preis | Kostenlos |
| Website | https://github.com/tscholze/dotnet-w11-drwfeed |
| Support | https://github.com/tscholze/dotnet-w11-drwfeed/issues |
| Datenschutzerklärung | https://github.com/tscholze/dotnet-w11-drwfeed/blob/main/PRIVACY.de.md (Englisch: https://github.com/tscholze/dotnet-w11-drwfeed/blob/main/PRIVACY.md) |

### Begründung für `runFullTrust`

> The app is a packaged Win32/.NET desktop app that implements a Windows widget provider (IWidgetProvider). The Widgets Board activates it as an out-of-process COM server (com:ExeServer), which requires runFullTrust. The app does not request elevation, does not modify system settings and only downloads a public RSS feed over HTTPS.

### Hinweise für die Zertifizierung

> This app provides a widget for the Windows 11 Widgets Board. The user interface is in German. To test it: press Win+W, select "+", choose "Dr. Windows News" and pin it. Starting the app from the Start menu shows a dialog with the same instructions. No account is required. An internet connection is needed to load the articles.
