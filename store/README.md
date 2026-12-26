# Microsoft Store submission

**English** | [Deutsch](README.de.md)

## Before submitting

- [ ] Get permission from Dr. Windows to use the name, articles and images, and keep it as evidence
- [ ] Create a developer account and reserve the app name in Partner Center
- [ ] Enter `Name`, `Publisher` and `PublisherDisplayName` from Partner Center in
      `src/DrWindowsWidget/Package.appxmanifest`
- [ ] Increase the version if one has already been submitted. The first part must not be 0, the last part must be 0.
- [ ] Run the Windows App Certification Kit
- [ ] Test the ARM64 package on an ARM device
- [ ] Add at least one real screenshot of the Widgets Board. The images in `images` are designed illustrations with
      sample articles.

## Build the packages

```powershell
dotnet build src\DrWindowsWidget -c Release -p:Platform=x64 -p:GenerateAppxPackageOnBuild=true -p:UapAppxPackageBuildMode=StoreUpload -p:AppxBundle=Never
```

```powershell
dotnet build src\DrWindowsWidget -c Release -p:Platform=ARM64 -p:GenerateAppxPackageOnBuild=true -p:UapAppxPackageBuildMode=StoreUpload -p:AppxBundle=Never
```

The two `.msixupload` files are then located in `src\DrWindowsWidget\AppPackages` and are uploaded together. You don't
need to sign them yourself, the Store signs the packages.

## Store listing (English)

The German store listing is in the [German version](README.de.md#store-eintrag-deutsch). The app itself is only
available in German, so the package declares only German. Add English as an additional listing language in Partner
Center, and keep the note about the language in the description.

### Short description

> By fans, for fans: the latest articles from Dr. Windows on your Windows 11 Widgets Board. Widget and articles in German.

### Description

> By fans, for fans: This widget keeps the latest articles from Dr. Windows in view, right on the Widgets Board of Windows 11. Please note: The widget and the articles are in German.
>
> Open the Widgets Board with Win+W and see at once what's new around Windows and Microsoft. One click opens the article in your browser.
>
> Choose the size that suits you: Small shows the latest article, medium shows the latest three, and large shows a lead story with a big image plus two more. The blue background adapts to the light and dark Windows themes.
>
> The articles are updated every 30 minutes, or right away when you select "Aktualisieren" (refresh). Without an internet connection, the last loaded articles stay visible.
>
> To get started, open the Widgets Board, select "+" and pin "Dr. Windows News".
>
> Requires Windows 11, version 22H2 or later, with the Widgets Board turned on. The widget is free, shows no ads and works without an account. The source code is available on GitHub.

### What's new in this version

> By fans, for fans: This is the first version. Enjoy reading!

### Product features

- The latest articles from Dr. Windows on your Widgets Board
- Three sizes: small, medium and large
- Adapts to the light and dark themes
- Updates every 30 minutes
- Shows the last articles even without a connection
- No ads and no account

### Search terms

Windows, news, widget, RSS, Microsoft, technology, German

### Images

| File | Use | Caption |
|---|---|---|
| `images/en/screenshot-1-overview.png` | Screenshot 1 | By fans, for fans: Dr. Windows on the Widgets Board |
| `images/en/screenshot-2-sizes.png` | Screenshot 2 | Small, medium or large |
| `images/en/screenshot-3-themes.png` | Screenshot 3 | Fits the light and dark themes |
| `images/en/screenshot-4-up-to-date.png` | Screenshot 4 | Always up to date |
| `images/app-tile-300x300.png` | App tile icon 1:1 | |
| `images/hero-1920x1080.png` | Super hero art 16:9 | |

## Partner Center details

| Field | Suggestion |
|---|---|
| Category | News & weather |
| Price | Free |
| Website | https://github.com/tscholze/dotnet-w11-drwfeed |
| Support | https://github.com/tscholze/dotnet-w11-drwfeed/issues |
| Privacy policy | https://github.com/tscholze/dotnet-w11-drwfeed/blob/main/PRIVACY.md |

### Justification for `runFullTrust`

> The app is a packaged Win32/.NET desktop app that implements a Windows widget provider (IWidgetProvider). The Widgets Board activates it as an out-of-process COM server (com:ExeServer), which requires runFullTrust. The app does not request elevation, does not modify system settings and only downloads a public RSS feed over HTTPS.

### Notes for certification

> This app provides a widget for the Windows 11 Widgets Board. The user interface is in German. To test it: press Win+W, select "+", choose "Dr. Windows News" and pin it. Starting the app from the Start menu shows a dialog with the same instructions. No account is required. An internet connection is needed to load the articles.
