# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Projekt starten & bauen

```powershell
# Projekt starten (Laragon muss laufen)
dotnet run

# Nur bauen ohne starten
dotnet build

# EF-Scaffold neu ausführen (ACHTUNG: überschreibt AppDbContext.cs und alle Models/*.cs außer *Metadata.cs)
dotnet ef dbcontext scaffold "server=localhost;port=3306;database=spielebacklog;user=root" Pomelo.EntityFrameworkCore.MySql --output-dir Models --context-dir Data --context AppDbContext --force --no-onconfiguring
```

## Datenbank

- **MySQL 8.4** via Laragon auf `localhost:3306`, Datenbank `spielebacklog`, Benutzer `root`, kein Passwort
- Verbindungsstring in `appsettings.json` → `ConnectionStrings.DefaultConnection`
- **Kein EF Migrations-Workflow** — Schema-Änderungen manuell per SQL in Laragon (phpMyAdmin/HeidiSQL)
- MySQL-Binary: `C:\laragon\bin\mysql\mysql-8.4.3-winx64\bin\mysql.exe`
- Beim App-Start legt `Data/SeedData.cs` automatisch Lookup-Daten an (Status, Prioritäten, Plattformen, Stores, Benutzer "Ruben") wenn die Tabellen leer sind

## Kritische Regel: partial class Pattern

`AppDbContext.cs` und alle `Models/*.cs` sind **scaffolded** — sie werden bei `dotnet ef dbcontext scaffold --force` überschrieben. Erweiterungen dürfen **NIE** direkt in diese Dateien geschrieben werden.

| Was | Wo |
|---|---|
| Neue Property zu einem Model hinzufügen | `Models/XxxMetadata.cs` als `public partial class Xxx` |
| EF-Konfiguration (MaxLength etc.) | `Data/AppDbContextExtensions.cs` via `OnModelCreatingPartial` |
| Validierung (DataAnnotations) | `Models/ViewModels/*.cs` oder Metadata-Klassen, nie in scaffolded Models |

Bereits umgesetzt: `Models/SpielMetadata.cs` fügt `BildUrl` zu `Spiel` hinzu; `Data/AppDbContextExtensions.cs` konfiguriert `HasMaxLength(500)` dafür.

## Architektur-Überblick

**ASP.NET Core 8 MVC**, EF Core 8 mit Pomelo/MySQL, vollständig Scaffold-basiert, kein Auth.

### Datenbankmodell

| Tabelle | Zweck |
|---|---|
| `Spiel` | Spielstammdaten + `BildUrl` (partial); M:N zu `Genre` und `Plattform` |
| `Backlogeintrag` | Verknüpft `Benutzer` + `Spiel` + `Plattform` + `Store` + `Backlogstatus` + `Prioritaet` |
| `Spielsession` | Gehört zu `Backlogeintrag`; `Datum` (DateOnly) + `Kommentar` |
| `Backlogstatus` | Lookup: Geplant / Spielt / Abgeschlossen / Abgebrochen |
| `Prioritaet` | Lookup mit `Reihenfolge`-Feld (byte) |
| `Benutzer`, `Genre`, `Plattform`, `Store`, `Spielstore` | Stamm- und Verknüpfungstabellen |

### Services

- `Services/SteamImportService.cs` — typed `HttpClient`, registriert via `AddHttpClient<T>()`
  - `LadeSpieldatenAsync(string steamUrl)` → `SteamSpielDaten?` (gibt nie eine Exception weiter, null bei Fehler)
  - Extrahiert App-ID per Regex aus Steam-URLs oder direkt als Zahl
- `Models/SteamSpielDaten.cs` — Steam-API-DTOs; `SteamApiResponse : Dictionary<string, SteamAppEntry>` löst den dynamischen App-ID-Key

### ViewModels (`Models/ViewModels/`)

| ViewModel | Zweck |
|---|---|
| `SpielHinzufuegenViewModel` | Bündelt Spiel- + Backlog-Felder für den Hinzufügen-Flow; hat `Modus` ("steam"/"manuell") und `Genres` als `List<string>` |
| `DashboardViewModel` | Statistiken (Anzahlen nach Status) + letzte 6 Backlogeinträge für Home/Index |
| `BacklogeintragBearbeitenViewModel` | Nur editierbare Felder (Status, Plattform, Store, Priorität, Bewertung, Notizen) + readonly Spielinfos zur Anzeige |

### Wichtige Konvention: ViewBag in Hinzufügen/Edit

`SpielController.FuelleDropdownsAsync` und `BacklogeintragController.FuelleEditDropdownsAsync` setzen Dropdowns via **`ViewBag`** (z.B. `ViewBag.StatusId`). Die Views lesen ebenfalls `ViewBag`. Nie auf `ViewData["StatusId"]` wechseln — das liefert in Tag Helpers `null` und erzeugt einen 500er.

### Wichtige Controller-Actions

| Action | Beschreibung |
|---|---|
| `GET /Spiel/SteamLaden?url=...` | AJAX-Endpunkt; gibt `{ success, daten, fehler }` als JSON zurück |
| `GET/POST /Spiel/Hinzufuegen?modus=steam\|manuell` | Legt Spiel + Genres (auto-create) + Backlogeintrag in einem Schritt an |
| `GET /Spiel/Auswahlseite` | Auswahlseite: zwei Cards für Steam vs. Manuell |
| `BacklogeintragController.Index` | Filter nach `statusId`, `prioritaetId`, Freitext `suche` (GET-Parameter) |
| `BacklogeintragController.Details` | Lädt via `ThenInclude` auch Genres + Spielsessions |
| `BacklogeintragController.DeleteConfirmed` | Löscht Backlogeintrag **und** das verknüpfte Spiel (Kaskade manuell) |
| `SpielSessionController.Create (POST)` | `ModelState.Remove("BacklogEintrag")` nötig (Navigations-Property-Validierung); setzt Status von "Geplant" (1) auf "Spielt" (2) bei erster Session |
| `VerwaltungController` | Add/Delete für Plattform, Store, Benutzer — kein ViewModel, Parameter direkt via Form-POST |

### Design-System „Cartridge" (Hardware-Brutalismus)

Das gesamte Styling lebt zentral in `wwwroot/css/site.css` — **keine** Inline-Styles, **keine** `<style>`-Blöcke in Views, **keine** hardcodierten Hex-Werte. Alles über CSS-Variablen + Komponentenklassen.

- **Palette:** Gunmetal-Dunkel (`--bg-primary #17181B`, `--bg-panel`, `--bg-panel-alt`), Akzente `--orange #E8523F` (Aktion) + `--volt #D6FF3D` (Fortschritt/Zeit), Kanten `--edge`. Alte Variablennamen (`--accent`, `--cyan`, `--bg-card`, `--border`) existieren als Aliase weiter.
- **Fonts:** `--font-head`/`--font-mono` = **Martian Mono**, `--font-body` = **IBM Plex Sans** (via Google Fonts im Layout). Überschriften erben font-head automatisch — kein `font-family` in Views setzen.
- **Icons:** **Bootstrap Icons** (im Layout eingebunden) statt Emoji: `<i class="bi bi-NAME" aria-hidden="true"></i>`. Icon-only Buttons brauchen `aria-label`.
- **Komponentenklassen:** `.game-card` (+ `__cover`/`__placeholder`/`__body`/`__title`/`__meta`), `.stat-tile` (+ Varianten `--orange`/`--volt`/`--done`), `.surface-panel`/`.surface-elevated`, `.btn-icon`, `.typeplate`, `.segbar`, `.stagger` (gestaffelter Grid-Reveal).
- **Status-Badge:** `<span class="status-badge @Model.Status.CssKlasse">@Model.Status.Name</span>`. Die Property `CssKlasse` liegt in `Models/BacklogstatusMetadata.cs` (partial class) → eliminiert den früher in Views duplizierten Status-Farb-switch. NIE Status-Farben inline mappen.
- CSS-Variablen werden **nur** in `site.css` deklariert (nicht mehr im `_Layout.cshtml`-`<head>`).

### Razor-Regeln

- Innerhalb von `@section Scripts { }` ist kein neuer `@{ }` Code-Block erlaubt → `<partial name="_ValidationScriptsPartial" />` Tag Helper verwenden
- In `@foreach`-Blöcken keine `@{ var x = ... }` Wrapper — Variable direkt im C#-Block deklarieren
- `Spielmodus` hat eine MySQL-Check-Constraint (`chk_spielmodus`): erlaubte Werte sind `Singleplayer`, `Multiplayer`, `Koop` (`null` ist erlaubt, kein anderer String)
- Standarddatum in `SpielSession/Create`: `value="@DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd")"`

### Hinzufügen-Flow (Überblick)

```
Navbar "➕ Hinzufügen"
  → Spiel/Auswahlseite  (Steam oder Manuell wählen)
  → Spiel/Hinzufuegen?modus=steam
      └─ JS: fetch /Spiel/SteamLaden → füllt Felder automatisch
  → POST Spiel/Hinzufuegen
      └─ Legt Spiel an, verknüpft/erstellt Genres, legt Backlogeintrag an
      └─ Redirect → Backlogeintrag/Index (Card-Grid)
```

## Steam API

```
https://store.steampowered.com/api/appdetails?appids={appId}&l=german
```
