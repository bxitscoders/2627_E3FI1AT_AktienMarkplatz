# AktienMarkplatz

Webanwendung zum Verfolgen von Aktienkursen und zum Verwalten eines eigenen (simulierten) Depots.
Benutzer melden sich an, suchen Aktien, sehen aktuelle Kurse und Kursverläufe, lesen Börsen-News
und verwalten ihr Verrechnungskonto.

Schulprojekt (Berufsschule), umgesetzt im Scrum-Prozess.

---

## Inhalt

1. [Schnellstart für die Bewertung](#schnellstart-für-die-bewertung)
2. [Test-Zugang](#test-zugang)
3. [Voraussetzungen](#voraussetzungen)
4. [Installation und Start](#installation-und-start)
5. [Datenbank](#datenbank)
6. [Funktionen](#funktionen)
7. [Tech-Stack](#tech-stack)
8. [Architektur (MVVM)](#architektur-mvvm)
9. [Projektstruktur](#projektstruktur)
10. [Team](#team)
11. [Dokumentation](#dokumentation)

---

## Schnellstart für die Bewertung

```bash
git clone <Repo-URL>
cd AktienMarkplatz/AktienMarkplatz
dotnet restore
dotnet run --launch-profile https
```

Danach im Browser **https://localhost:7280** öffnen und mit dem [Test-Zugang](#test-zugang) anmelden.

- Die Datenbank (SQLite) liegt fertig im Repo, ein DB-Import ist **nicht** nötig.
- Alle Abhängigkeiten sind NuGet-Pakete und werden mit `dotnet restore` geladen, es müssen keine DLLs eingebunden werden.
- Die API-Keys für die Kursdaten stehen bereits in `appsettings.json`.

---

## Test-Zugang

| E-Mail (Benutzername) | Passwort | Rolle |
|---|---|---|
| `SchuleTest123@123` | `!SchuleTest123` | User |
| `admin@aktienmarkplatz.de` | `Admin123!` | Admin |

Weitere Test-Nutzer stehen im [GitHub-Wiki unter „Test-Nutzer“](https://github.com/bxitscoders/2627_E3FI1AT_AktienMarkplatz/wiki/Test-Nutzer).

Alternativ kann über **Registrieren** ein neues Konto angelegt werden. Neue Benutzer bekommen automatisch die Rolle `User`.
Der Admin `admin@aktienmarkplatz.de` wird beim Start der App automatisch angelegt, falls er fehlt (`Classes/IdentitaetsSeeder.cs`).

---

## Voraussetzungen

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Internetverbindung (Kurse und News kommen von externen APIs)
- Optional: Visual Studio 2022/2026 oder JetBrains Rider

---

## Installation und Start

### Mit der Kommandozeile

```bash
cd AktienMarkplatz/AktienMarkplatz
dotnet restore                       # NuGet-Pakete wiederherstellen
dotnet dev-certs https --trust       # einmalig: Entwicklungszertifikat für HTTPS
dotnet run --launch-profile https    # App starten
```

Adresse: **https://localhost:7280** (HTTP: http://localhost:5164)

### Mit Visual Studio

1. `AktienMarkplatz.slnx` öffnen
2. Startprofil **https** auswählen
3. Mit **F5** starten

---

## Datenbank

- **System:** SQLite
- **Datei:** `AktienMarkplatz/Data/aktienmarktplatz.db` (im Repo enthalten, inklusive Testdaten)
- **Zugriff:** Entity Framework Core (OR-Mapper) mit Migrations
- **DB-Benutzer:** nicht nötig, SQLite ist eine Datei-Datenbank ohne Server und Login

Die Datenbank ist bereits auf dem neuesten Stand. Nur wenn sie neu aufgebaut werden soll:

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update
```

Zum Ansehen der Tabellen eignet sich z. B. [DB Browser for SQLite](https://sqlitebrowser.org/).

| Tabelle | Inhalt |
|---|---|
| `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` | Benutzer und Rollen (ASP.NET Identity, Passwörter gehasht) |
| `Verrechnungskonten` | Geldkonto je Benutzer (1:1 zum Benutzer) |
| `Positionen` | Aktien im Depot je Benutzer (Anzahl, Durchschnittspreis) |
| `Transaktionen` | Verlauf aller Käufe und Verkäufe |

---

## Funktionen

| Bereich | Funktion | Stand |
|---|---|---|
| Login / Registrierung | Anmelden, Abmelden, Registrieren, Passwörter gehasht | fertig |
| Rollen | `Admin` und `User`, alle Fachseiten nur für angemeldete Benutzer | fertig |
| Aktienmarkt | Übersicht großer Aktien, Suche nach Name oder Ticker, aktueller Kurs | fertig |
| Kursverlauf | Diagramm für 1 Woche, 1 Monat, 6 Monate, 1 Jahr | fertig |
| News | Aktuelle Börsen-News, sortierbar nach Datum | fertig |
| Verrechnungskonto | Kontostand anzeigen, Geld einzahlen und auszahlen (Währung: US-Dollar) | fertig |
| Kaufen | Aktien zum aktuellen Kurs kaufen, bezahlt vom Verrechnungskonto | fertig |
| Verkaufen | Eigene Aktien zum aktuellen Kurs verkaufen, Erlös geht aufs Verrechnungskonto | fertig |
| Portfolio | Eigene Positionen, Einstandswert und Kursverlauf je Aktie anzeigen | fertig |
| Profil verwalten | Eigene E-Mail-Adresse und Telefonnummer ändern (`DatenVerwalten`) | fertig |
| Benutzerverwaltung (Admin) | Benutzer auflisten, zum Admin machen oder Admin entziehen, Benutzer löschen (`Settings`) | fertig |

---

## Tech-Stack

| Bereich | Technologie |
|---|---|
| Sprache / Framework | C#, ASP.NET Core Razor Pages, .NET 10 |
| Datenbank | SQLite mit Entity Framework Core 10 |
| Authentifizierung | ASP.NET Core Identity |
| Aktiensuche und Kurse | [Finnhub API](https://finnhub.io/) |
| Kursverlauf und News | [Massive API](https://massive.com/) |
| Oberfläche | HTML, CSS, Razor |
| Versionsverwaltung | Git / GitHub |

---

## Architektur (MVVM)

Razor Pages folgen dem MVVM-Muster:

| MVVM | Im Projekt |
|---|---|
| **View** | `.cshtml`-Dateien in `Pages/` |
| **ViewModel** | `PageModel`-Klassen (`.cshtml.cs`) |
| **Model** | Fachklassen in `Classes/`, API-Zugriff in `API/`, DB-Zugriff in `Services/` und `Data/` |

Die ViewModels greifen nie direkt auf eine API oder die Datenbank zu, sondern nur über **Interfaces**.
Welche Klasse hinter einem Interface steckt, wird zentral in `Program.cs` festgelegt (Dependency Injection).
So lässt sich z. B. die Kurs-API austauschen, ohne eine Seite zu ändern.

| Interface | Aufgabe | Umsetzung |
|---|---|---|
| `IAktienDatenService` | Aktien suchen, aktuellen Kurs laden | `FinnhubVerbindung` |
| `IMarktDatenService` | Kursverlauf und News laden | `MassiveVerbindung` |
| `IDepotService` | Verrechnungskonto, Kaufen, Verkaufen | `DepotService` |

```
View (.cshtml) ──> ViewModel (PageModel) ──> Interface ──> Service / API-Verbindung ──> API bzw. Datenbank
```

---

## Projektstruktur

```
AktienMarkplatz/
├── API/              Interfaces und Verbindungen zu Finnhub und Massive
├── Areas/Identity/   Login, Registrierung, Kontoverwaltung
├── Classes/          Fachklassen (Aktie, Kursverlauf, Verrechnungskonto, Depot, ...)
├── Data/             DbContext und SQLite-Datenbank
├── Doku/             Projektdokumentation
├── Migrations/       EF-Core-Migrations
├── Models/           ApplicationUser (Identity-Benutzer)
├── Pages/            Views (.cshtml) und ViewModels (.cshtml.cs)
├── Services/         Datenbank-Services (DepotService) und E-Mail
├── wwwroot/          CSS, JavaScript, Bilder
└── Program.cs        Start der App und Registrierung der Services
```

---

## Team

| Name | GitHub-Benutzer |
|---|---|
| Tamino Schinke | `Tamino.Schinke` / `Tamino Schinke` / `tamino` |
| Levin Barth | `lebarth` / `Levin` |
| _Name eintragen_ | `Suti05` / `Suti2005` |

---

## Dokumentation

Weitere Dokumente liegen im Ordner [`AktienMarkplatz/Doku`](AktienMarkplatz/Doku):

| Datei | Inhalt |
|---|---|
| `projektmodellierung.md` | Projektbeschreibung, Technologie-Schema, ERM, RM, UML-Klassendiagramm, Use Cases, Sequenzdiagramm |
| `Screenshots/rm-screenshot.png` | Relationales Modell als Screenshot aus DB Browser for SQLite |
| `Interface-Struktur.md` | Aufbau der Interfaces und Dependency Injection (MVVM) |
| `API-Doku.md` | Beschreibung der verwendeten APIs |
| `Code-Review-und-Verbesserungen.md` | Code-Review (SOLID, Patterns) und Verbesserungsvorschläge |
| `Projektbewertung_SWProjekt.md` | Bewertungskriterien des Software-Projekts |

Das UML-Klassendiagramm liegt außerdem unter `AktienMarkplatz/Klassendiagram.cd` (in Visual Studio öffnen).

Im [GitHub-Wiki](https://github.com/bxitscoders/2627_E3FI1AT_AktienMarkplatz/wiki) stehen die Test-Nutzer und die Protokolle der Sprint-Retrospektiven.
