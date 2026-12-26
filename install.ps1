# Baut das Widget und registriert es für den angemeldeten Benutzer. Voraussetzung: Entwicklermodus.
$ErrorActionPreference = 'Stop'

$unlock = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock' -ErrorAction SilentlyContinue
if ($unlock.AllowDevelopmentWithoutDevLicense -ne 1) {
    throw 'Der Entwicklermodus ist aus. Bitte in den Windows-Einstellungen einschalten (Suche nach "Entwicklermodus").'
}

# Windows hält Dateien eines registrierten Pakets auch nach dem Entfernen noch offen. Deshalb bekommt
# jede Installation einen eigenen Ordner unter deploy, alte Ordner werden gelöscht, sobald sie frei sind.
Get-Process DrWindowsWidget -ErrorAction SilentlyContinue | Stop-Process -Force

$platform = if ($env:PROCESSOR_ARCHITECTURE -eq 'ARM64') { 'ARM64' } else { 'x64' }
$project = Join-Path $PSScriptRoot 'src\DrWindowsWidget'
$deploy = Join-Path $PSScriptRoot "deploy"
$target = Join-Path $deploy (Get-Date -Format "yyyyMMdd-HHmmss")
dotnet build $project -c Release "-p:Platform=$platform" "-p:OutDir=$target/"
if ($LASTEXITCODE -ne 0) { throw 'Der Build ist fehlgeschlagen.' }

# Eine steigende Version macht daraus ein Update, bei dem angeheftete Widgets erhalten bleiben sollen.
$manifest = Join-Path $target "AppxManifest.xml"
$xml = [xml](Get-Content $manifest -Raw -Encoding UTF8)
$now = Get-Date
$xml.Package.Identity.Version = "1.{0}.{1}.0" -f ($now - [datetime]"2020-01-01").Days, [int][math]::Floor($now.TimeOfDay.TotalMinutes)
$xml.Save($manifest)

Add-AppxPackage -Register $manifest -ForceApplicationShutdown
Get-ChildItem $deploy -Directory | Where-Object FullName -ne $target | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
Write-Host 'Fertig. Widgetboard mit Win+W öffnen, auf "+" klicken und "Dr. Windows News" anheften.'
