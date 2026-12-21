# Projektmodellierung – Aktienmarktplatz

## 1. Projektbeschreibung

*Autor: Fabian Kuhn*

Der Aktienmarktplatz ist eine ASP.NET-Core-Webanwendung mit Razor Pages. Angemeldete Benutzer können Aktien suchen, aktuelle Kurse und Kursverläufe anzeigen, Aktien kaufen und verkaufen, ihr Portfolio einsehen, Geld auf ein persönliches Verrechnungskonto einzahlen oder auszahlen sowie ihre E-Mail-Adresse und Telefonnummer verwalten. Administratoren können zusätzlich Benutzer auflisten, Rollen ändern und Benutzerkonten löschen; Selbstlöschung und das Entfernen des letzten Administrators werden verhindert.

Die Anwendung besteht aus drei technischen Bereichen:

1. **Web- und Präsentationsschicht:** Razor Pages mit `.cshtml`-Views und zugehörigen `PageModel`-Klassen.
2. **Anwendungs- und Fachschicht:** Domainklassen für Aktien, Depots, Positionen, Konten und Transaktionen sowie Dienste für Depotvorgänge.
3. **Daten- und Schnittstellenschicht:** ASP.NET Core Identity und Entity Framework Core mit SQLite sowie externe HTTP-Schnittstellen zu Finnhub und Massive.

Das Projekt verwendet keine klassische WPF-MVVM-Implementierung. Als technologieentsprechende Umsetzung wird eine MVVM-nahe Architektur mit Razor-Pages-View und PageModel verwendet:

- `.cshtml` = View
- `PageModel` = ViewModel
- `Classes` = Fachmodell
- `Services` = Anwendungslogik und Datenzugriff
- `Data/ApplicationDbContext` = Datenbankkontext
- `DatenVerwaltenModel` = angemeldete Benutzer verwalten ihre E-Mail-Adresse und Telefonnummer
- `SettingsModel` = nur für die Rolle `Admin` zugängliche Benutzer- und Rollenverwaltung

## 2. Technologie-Schema

*Autor: Suti*

```text
Browser
  |
  v
ASP.NET Core Razor Pages
  |
  +-- .cshtml (View / Darstellung)
  +-- PageModel (ViewModel / GET- und POST-Verarbeitung)
  |
  +-- Dienste über Interfaces
	   +-- IAktienDatenService --> FinnhubVerbindung
	   +-- IMarktDatenService --> MassiveVerbindung
	   +-- IDepotService -------> DepotService

Domainklassen
  +-- Aktie, Kursverlauf, Kurspunkt
  +-- Depot, Position
  +-- Verrechnungskonto
  +-- Transaktion, Kauftransaktion, Verkaufstransaktion
  +-- DatenVerwaltenModel / Identity UserManager (eigene Profildaten)
  +-- SettingsModel / Identity UserManager (Admin-Benutzerverwaltung)

Persistierung und externe Daten
  +-- ApplicationDbContext / Entity Framework Core / SQLite
  +-- ASP.NET Core Identity
  +-- Finnhub-API: Suche und aktuelle Kurse
  +-- Massive-API: Kursverläufe und News
```

| Ebene | Aktuelle Technologie | Aufgabe |
|---|---|---|
| Benutzeroberfläche | Razor Pages, HTML, CSS, JavaScript, Bootstrap | Darstellung und Formularbedienung |
| Anwendung | ASP.NET Core .NET 10, PageModels | GET-/POST-Verarbeitung und Seitendaten |
| Identität und Profil | ASP.NET Core Identity, `IdentityRole`, `UserManager`, `SignInManager` | Registrierung, Anmeldung, Rollen, Profiländerungen und Admin-Benutzerverwaltung |
| Datenzugriff | Entity Framework Core, SQLite | Benutzer-, Konto-, Position- und Transaktionsdaten |
| Aktiendaten | Finnhub-API über `HttpClient` | Aktiensuche und aktuelle Kurse |
| Marktdaten | Massive-API über `HttpClient` | Kursverläufe und Börsen-News |
| Dependency Injection | ASP.NET Core DI-Container | Bereitstellung der Schnittstellen-Implementierungen |
| Entwicklung | Visual Studio 2026, dotnet-ef | Entwicklung, Migration und Build |

## 3. ERM – Entity-Relationship-Modell

*Autor: Suti*

### 3.1 Persistiertes Datenmodell (fachliche und Identity-Entitäten)

```mermaid
erDiagram
	AspNetUsers ||--o| Verrechnungskonten : besitzt
	AspNetUsers ||--o{ Positionen : besitzt
	AspNetUsers ||--o{ Transaktionen : führt_aus
	AspNetUsers ||--o{ AspNetUserRoles : hat
	AspNetRoles ||--o{ AspNetUserRoles : enthält

	AspNetUsers {
		TEXT Id PK
		TEXT UserName
		TEXT NormalizedUserName
		TEXT Email
		TEXT NormalizedEmail
		INTEGER EmailConfirmed
		TEXT PasswordHash
	}

	AspNetRoles {
		TEXT Id PK
		TEXT Name
		TEXT NormalizedName
	}

	Verrechnungskonten {
		INTEGER Id PK
		TEXT UserId FK "1:1"
		TEXT Kontostand
	}

	Positionen {
		INTEGER Id PK
		TEXT UserId FK
		TEXT Symbol
		TEXT Name
		INTEGER Anzahl
		TEXT DurchschnittlicherKaufpreis
	}

	Transaktionen {
		INTEGER Id PK
		TEXT UserId FK
		TEXT Discriminator
		TEXT Datum
		TEXT Symbol
		TEXT Name
		INTEGER Anzahl
		TEXT PreisPro
	}

	AspNetUserRoles {
		TEXT UserId PK, FK
		TEXT RoleId PK, FK
	}
```

Aktien und Kursverläufe werden nicht als eigene Tabellen gespeichert. Aktuelle Aktienkurse und Suchtreffer kommen von Finnhub, Kursverläufe und News von Massive. Gespeichert werden die Benutzerkonten, Verrechnungskonten, Depotpositionen und Kauf-/Verkauftransaktionen. Die Profilseite aktualisiert vorhandene Identity-Felder in `AspNetUsers` (E-Mail-Adresse, Benutzername und Telefonnummer); dafür wird keine zusätzliche Tabelle benötigt. `Positionen` enthält das Tickersymbol und den Namen als Datenkopie; eine Fremdschlüsselbeziehung zu einer Aktien-Tabelle gibt es nicht.

### 3.2 Fachmodell ohne persistente Aktienentität

```mermaid
classDiagram
	class Depot {
		+string UserId
		+List~Position~ Positionen
		+PositionSuchen(symbol) Position?
		+Kaufen(konto, aktie, anzahl) Kauftransaktion?
		+Verkaufen(konto, aktie, anzahl) Verkaufstransaktion?
		+Einstandswert() decimal
	}

	class Position {
		+int Id
		+string UserId
		+string Symbol
		+string Name
		+int Anzahl
		+decimal DurchschnittlicherKaufpreis
		+AnzahlErhoehen(menge, kaufpreis)
		+AnzahlVerringern(menge) bool
		+GewinnVerlust(kurs) decimal
	}

	class Verrechnungskonto {
		+int Id
		+string UserId
		+decimal Kontostand
		+Einzahlen(betrag) bool
		+Auszahlen(betrag) bool
		+ReichtFuer(betrag) bool
	}

	Depot o-- "0..*" Position : verwaltet
	Depot ..> Verrechnungskonto : verwendet
	Depot ..> Aktie : Kauf- und Verkaufsparameter
```

## 4. RM – Relationales Modell

*Autor: Suti*

Das relationale Modell entspricht den EF-Core-Migrationen und umfasst die ASP.NET-Identity-Tabellen sowie die zusätzlich persistierten `Verrechnungskonten`, `Positionen` und `Transaktionen`. Nicht persistiert werden `Aktie`, `Depot`, `Kursverlauf` und `Kurspunkt`; diese werden zur Laufzeit aus gespeicherten Positionen beziehungsweise externen API-Daten aufgebaut.

```mermaid
erDiagram
	AspNetUsers ||--o| Verrechnungskonten : besitzt
	AspNetUsers ||--o{ Positionen : besitzt
	AspNetUsers ||--o{ Transaktionen : führt_aus
	AspNetUsers ||--o{ AspNetUserClaims : besitzt
	AspNetUsers ||--o{ AspNetUserLogins : nutzt
	AspNetUsers ||--o{ AspNetUserTokens : besitzt
	AspNetUsers ||--o{ AspNetUserRoles : hat
	AspNetRoles ||--o{ AspNetUserRoles : enthält
	AspNetRoles ||--o{ AspNetRoleClaims : besitzt

	AspNetUsers {
		TEXT Id PK
		TEXT UserName
		TEXT NormalizedUserName
		TEXT Email
		TEXT NormalizedEmail
		INTEGER EmailConfirmed
		TEXT PasswordHash
		TEXT SecurityStamp
		TEXT ConcurrencyStamp
		TEXT PhoneNumber
		INTEGER PhoneNumberConfirmed
		INTEGER TwoFactorEnabled
		TEXT LockoutEnd
		INTEGER LockoutEnabled
		INTEGER AccessFailedCount
	}

	AspNetRoles {
		TEXT Id PK
		TEXT Name
		TEXT NormalizedName
		TEXT ConcurrencyStamp
	}

	AspNetUserRoles {
		TEXT UserId PK, FK
		TEXT RoleId PK, FK
	}

	Verrechnungskonten {
		INTEGER Id PK
		TEXT UserId FK
		TEXT Kontostand
	}

	Positionen {
		INTEGER Id PK
		TEXT UserId FK
		TEXT Symbol
		TEXT Name
		INTEGER Anzahl
		TEXT DurchschnittlicherKaufpreis
	}

	Transaktionen {
		INTEGER Id PK
		TEXT UserId FK
		TEXT Discriminator
		TEXT Datum
		TEXT Symbol
		TEXT Name
		INTEGER Anzahl
		TEXT PreisPro
	}

	AspNetUserClaims {
		INTEGER Id PK
		TEXT UserId FK
		TEXT ClaimType
		TEXT ClaimValue
	}

	AspNetRoleClaims {
		INTEGER Id PK
		TEXT RoleId FK
		TEXT ClaimType
		TEXT ClaimValue
	}

	AspNetUserLogins {
		TEXT LoginProvider PK
		TEXT ProviderKey PK
		TEXT ProviderDisplayName
		TEXT UserId FK
	}

	AspNetUserTokens {
		TEXT UserId PK, FK
		TEXT LoginProvider PK
		TEXT Name PK
		TEXT Value
	}
```

### 4.1 Schlüssel und Beziehungen

| Relation | Primärschlüssel | Fremdschlüssel / Verweis |
|---|---|---|
| `AspNetUsers` | `Id` | – |
| `AspNetRoles` | `Id` | – |
| `AspNetUserRoles` | `UserId`, `RoleId` | `UserId` → `AspNetUsers.Id`; `RoleId` → `AspNetRoles.Id` |
| `AspNetUserClaims` | `Id` | `UserId` → `AspNetUsers.Id` |
| `AspNetRoleClaims` | `Id` | `RoleId` → `AspNetRoles.Id` |
| `AspNetUserLogins` | `LoginProvider`, `ProviderKey` | `UserId` → `AspNetUsers.Id` |
| `AspNetUserTokens` | `UserId`, `LoginProvider`, `Name` | `UserId` → `AspNetUsers.Id` |
| `Verrechnungskonten` | `Id` | `UserId` → `AspNetUsers.Id`; eindeutiger Index erzwingt 1:1 je Benutzer |
| `Positionen` | `Id` | `UserId` → `AspNetUsers.Id`; Index auf `UserId` |
| `Transaktionen` | `Id` | `UserId` → `AspNetUsers.Id`; Index auf `UserId`, TPH-Spalte `Discriminator` |

### 4.2 Kardinalitäten

- Ein Benutzer kann mehrere Claims, Logins und Tokens besitzen.
- Ein Benutzer hat höchstens ein Verrechnungskonto; es wird bei der ersten Kontoabfrage angelegt.
- Ein Benutzer kann mehrere Positionen besitzen. Die Depotlogik sucht Positionen anhand des Tickersymbols und fasst Nachkäufe in einer Position zusammen; ein eindeutiger Datenbankindex auf `UserId` und `Symbol` ist nicht definiert.
- Ein Benutzer kann mehrere Kauf- und Verkauftransaktionen besitzen.
- Ein Benutzer kann mehreren Rollen zugeordnet sein.
- Eine Rolle kann mehreren Benutzern zugeordnet sein.
- Eine Rolle kann mehrere Rollen-Claims besitzen.

Die Zuordnung zwischen Benutzern und Rollen wird über die Zwischentabelle `AspNetUserRoles` realisiert. `Verrechnungskonten.UserId` ist zugleich Fremdschlüssel und eindeutige 1:1-Beziehung zum Benutzer. `Positionen.UserId` und `Transaktionen.UserId` verweisen auf den Benutzer; beim Löschen eines Benutzers werden diese abhängigen Daten per Modellkonfiguration gelöscht.

`Transaktionen` verwendet Entity Framework Core Table-per-Hierarchy: Kauf- und Verkauftransaktionen werden gemeinsam in einer Tabelle gespeichert. Die Spalte `Discriminator` unterscheidet die konkrete Transaktionsart.

### Screenshot aus dem DB-Tool

![Relationales Modell aus DB Browser for SQLite](Screenshots/rm-screenshot.png)

*Datenbank `Data/aktienmarktplatz.db`, geöffnet in DB Browser for SQLite. Primärschlüssel (`Id`) und Fremdschlüssel (`UserId`) sind mit eigenen Symbolen markiert.*

## 5. UML-Klassendiagramm

*Autor: Suti*

Das Klassendiagramm ist bewusst auf die zentralen Seitenmodelle, Fachklassen, Schnittstellen und Persistenzklassen beschränkt. Es enthält die angemeldete Profilverwaltung, das Admin-PageModel und den Portfolio-Kursverlauf. Einfache Mermaid-Klassennamen sorgen für Kompatibilität mit älteren Markdown-Viewern.

```mermaid
classDiagram
	class AktienmarktModel {
		+OnGetAsync(symbol, zeitraum)
		+OnPostKaufenAsync(ticker, name, anzahl)
		+OnPostVerkaufenAsync(ticker, name, anzahl)
	}
	class PortfolioModel {
		+OnGetAsync()
	}
	class VerrechnungskontoModel {
		+OnGetAsync()
		+OnPostEinzahlenAsync()
		+OnPostAuszahlenAsync()
	}
	class NewsModel {
		+OnGetAsync(order)
	}
	class DatenVerwaltenModel {
		+OnGetAsync()
		+OnPostAsync(email, telefonnummer)
	}
	class SettingsModel {
		+OnGetAsync()
		+OnPostAdminMachenAsync(id)
		+OnPostAdminEntziehenAsync(id)
		+OnPostBenutzerLoeschenAsync(id)
	}

	class Aktie {
		+Symbol
		+Name
		+AktuellerKurs
		+VeraenderungHeuteProzent
		+HandelstagFestlegen(eroeffnung, schluss)
	}
	class Depot {
		+UserId
		+Positionen
		+PositionSuchen(symbol)
		+Kaufen(konto, aktie, anzahl)
		+Verkaufen(konto, aktie, anzahl)
		+Einstandswert()
	}
	class Position {
		+Id
		+UserId
		+Symbol
		+Anzahl
		+DurchschnittlicherKaufpreis
		+AnzahlErhoehen(menge, kaufpreis)
		+AnzahlVerringern(menge)
	}
	class Verrechnungskonto {
		+Id
		+UserId
		+Kontostand
		+Einzahlen(betrag)
		+Auszahlen(betrag)
	}
	class Transaktion {
		+Id
		+UserId
		+Datum
		+Symbol
		+Anzahl
		+PreisPro
		+Gesamtbetrag()
	}
	class Kauftransaktion
	class Verkaufstransaktion
	class Kursverlauf
	class Kurspunkt
	class MassiveNewsAntwort

	class IAktienDatenService {
		<<interface>>
		+AktieSuchenAsync(suchbegriff)
		+AktieLadenAsync(ticker, name)
	}
	class IMarktDatenService {
		<<interface>>
		+KursverlaufLadenAsync(ticker, zeitraum)
		+NewsLadenAsync(limit, order)
	}
	class IDepotService {
		<<interface>>
		+KontoLadenAsync(userId)
		+KontoSpeichernAsync(konto)
		+DepotLadenAsync(userId)
		+KaufenAsync(userId, aktie, anzahl)
		+VerkaufenAsync(userId, aktie, anzahl)
	}

	class ApiVerbindung
	class FinnhubVerbindung
	class MassiveVerbindung
	class DepotService
	class UserManager
	class SignInManager
	class ApplicationDbContext
	class ApplicationUser
	class IdentityUser
	class IdentityDbContext

	Depot o-- Position : verwaltet
	Depot ..> Verrechnungskonto : verwendet
	Depot ..> Aktie : verarbeitet
	Depot ..> Kauftransaktion : erzeugt
	Depot ..> Verkaufstransaktion : erzeugt
	Transaktion <|-- Kauftransaktion
	Transaktion <|-- Verkaufstransaktion
	Kursverlauf *-- Kurspunkt : enthaelt

	AktienmarktModel ..> IAktienDatenService : nutzt
	AktienmarktModel ..> IMarktDatenService : nutzt
	AktienmarktModel ..> IDepotService : nutzt
	PortfolioModel ..> IDepotService : nutzt
	PortfolioModel ..> IMarktDatenService : laedt Kursverlauf
	VerrechnungskontoModel ..> IDepotService : nutzt
	NewsModel ..> IMarktDatenService : nutzt
	NewsModel ..> MassiveNewsAntwort : zeigt
	DatenVerwaltenModel ..> UserManager : liest und aktualisiert Profil
	DatenVerwaltenModel ..> SignInManager : aktualisiert Anmeldesitzung
	SettingsModel ..> UserManager : verwaltet Benutzer

	IMarktDatenService ..> MassiveNewsAntwort : liefert
	ApiVerbindung <|-- FinnhubVerbindung
	ApiVerbindung <|-- MassiveVerbindung
	IAktienDatenService <|.. FinnhubVerbindung
	IMarktDatenService <|.. MassiveVerbindung
	IDepotService <|.. DepotService
	DepotService ..> ApplicationDbContext : verwendet
	ApplicationDbContext ..> Verrechnungskonto : speichert
	ApplicationDbContext ..> Position : speichert
	ApplicationDbContext ..> Transaktion : speichert
	IdentityDbContext <|-- ApplicationDbContext
	IdentityUser <|-- ApplicationUser
```

## 6. UML-Use-Case-Diagramm

*Autor: Suti*

Das System bietet Standardfunktionen für angemeldete Benutzer sowie eine separate Benutzerverwaltung für Administratoren.

```mermaid
flowchart LR
	Besucher([Besucher])
	Benutzer([Angemeldeter Benutzer])
	Admin([Administrator])

	Besucher --> UC1([Registrieren])
	Besucher --> UC2([Anmelden])
	Benutzer --> UC3([Aktie suchen])
	Benutzer --> UC4([Aktuellen Kurs anzeigen])
	Benutzer --> UC5([Kursverlauf anzeigen])
	Benutzer --> UC6([Aktie kaufen])
	Benutzer --> UC7([Aktie verkaufen])
	Benutzer --> UC8([Portfolio anzeigen])
	Benutzer --> UC9([Geld einzahlen])
	Benutzer --> UC10([Geld auszahlen])
	Benutzer --> UC11([News anzeigen])
	Benutzer --> UC15([Eigene Profildaten ändern])
	Admin --> UC12([Benutzer verwalten])
	Admin --> UC13([Rolle ändern])
	Admin --> UC14([Benutzer löschen])

	UC3 --> UC4
	UC3 --> UC5
	UC6 --> UC8
	UC7 --> UC8
	UC9 --> UC6
	UC10 --> UC8

	Identity[(ASP.NET Identity)]
	SQLite[(SQLite-Datenbank)]
	Finnhub[(Finnhub-API)]
	Massive[(Massive-API)]

	UC1 --> Identity
	UC2 --> Identity
	UC3 --> Finnhub
	UC4 --> Finnhub
	UC5 --> Massive
	UC6 --> SQLite
	UC7 --> SQLite
	UC8 --> SQLite
	UC9 --> SQLite
	UC10 --> SQLite
	UC11 --> Massive
	UC12 --> Identity
	UC15 --> Identity
	UC13 --> Identity
	UC14 --> Identity
```

## 7. Use-Case „Aktie kaufen“

*Autor: Suti*

| Punkt | Beschreibung |
|---|---|
| **Name** | Aktie kaufen |
| **Akteur** | Angemeldeter Benutzer; Finnhub-API (liefert den Kurs) |
| **Ziel** | Der Benutzer kauft eine bestimmte Anzahl Aktien zum aktuellen Kurs. |
| **Vorbedingung** | Der Benutzer ist angemeldet und hat eine Aktie gesucht. Auf dem Verrechnungskonto liegt Guthaben. |
| **Auslöser** | Der Benutzer gibt eine Anzahl ein und klickt auf „Kaufen“. |
| **Hauptablauf** | 1. Das System lädt den **aktuellen Kurs neu** von der API. Der Preis aus dem Formular wird nicht verwendet, damit niemand ihn im Browser verändern kann.<br>2. Das System berechnet den Gesamtpreis (Anzahl × Kurs).<br>3. Das System prüft, ob das Guthaben reicht.<br>4. Der Betrag wird vom Verrechnungskonto abgebucht.<br>5. Die Position im Depot wird angelegt oder erhöht, der Durchschnittskaufpreis wird neu berechnet.<br>6. Eine Kauftransaktion wird erzeugt.<br>7. Konto, Position und Transaktion werden **gemeinsam** gespeichert (ein `SaveChanges`).<br>8. Das System zeigt eine Bestätigung mit dem neuen Kontostand. |
| **Alternativabläufe** | 3a. Das Guthaben reicht nicht: Das System zeigt an, wie viel fehlt. Es wird nichts gebucht.<br>1a. Die API liefert keinen Kurs (z. B. Anfragelimit): Das System meldet „gerade kein Kurs, später erneut versuchen“.<br>2a. Die Anzahl ist ≤ 0: Das System fordert eine gültige Anzahl an. |
| **Nachbedingung** | Der Kontostand ist um den Kaufpreis gesunken, die Aktie liegt im Depot, der Kauf ist im Transaktionsverlauf gespeichert. |
| **Besonderheit** | Nach dem Kauf leitet die Seite um (Post-Redirect-Get). Ein Neuladen im Browser löst dadurch keinen zweiten Kauf aus. |

### UML-Sequenzdiagramm für den Use Case

```mermaid
sequenceDiagram
	actor Benutzer
	participant View as Aktienmarkt-Razor-View
	participant Page as AktienmarktModel
	participant AktieService as IAktienDatenService
	participant Finnhub as FinnhubVerbindung
	participant MarktService as IMarktDatenService
	participant Massive as MassiveVerbindung
	participant DepotService as DepotService
	participant DB as SQLite / EF Core

	Benutzer->>View: Aktie suchen
	View->>Page: OnGetAsync(symbol)
	Page->>AktieService: AktieSuchenAsync(symbol)
	AktieService->>Finnhub: HTTP-Aktienabfrage
	Finnhub-->>AktieService: Aktie und Kurs
	AktieService-->>Page: Aktie
	Page->>MarktService: KursverlaufLadenAsync(symbol, zeitraum)
	MarktService->>Massive: HTTP-Kursverlaufsabfrage
	Massive-->>MarktService: Tageskurse
	MarktService-->>Page: Kursverlauf
	Page-->>View: Aktie, Kurs und Kursverlauf

	Benutzer->>View: Anzahl eingeben und Kaufen
	View->>Page: OnPostKaufenAsync(ticker, name, anzahl)
	Page->>AktieService: AktieLadenAsync(ticker, name)
	Page->>DepotService: KontoLadenAsync(userId)
	DepotService->>DB: Konto lesen
	Page->>DepotService: KaufenAsync(userId, aktie, anzahl)
	DepotService->>DB: Konto und Position laden
	DepotService->>DB: Konto, Position und Kauftransaktion speichern
	DB-->>DepotService: SaveChangesAsync erfolgreich
	DepotService-->>Page: true
	Page-->>View: Meldung und Redirect zur Aktie
	View-->>Benutzer: Erfolgsmeldung
```

## 8. Weitere Use-Case-Abläufe

*Autor: Suti*

### Eigene Profildaten verwalten

Ein angemeldeter Benutzer öffnet „Daten verwalten“. Die Seite lädt E-Mail-Adresse und Telefonnummer des aktuell angemeldeten Benutzers aus ASP.NET Core Identity. Beim Speichern werden die Eingaben getrimmt und geprüft; die E-Mail muss gültig und eindeutig sein. Wird sie geändert, werden E-Mail-Adresse und Benutzername gemeinsam aktualisiert. Anschließend wird die Anmeldesitzung erneuert. Bei ungültigen oder bereits verwendeten Angaben bleibt der Benutzer auf der Seite und erhält eine Fehlermeldung.

### Benutzerverwaltung (Administrator)

Ein Benutzer mit der Rolle `Admin` öffnet die Settings-Seite. Das System lädt die Benutzerliste über ASP.NET Core Identity. Der Administrator kann einen Benutzer zum Admin machen, einem Admin die Rolle entziehen oder einen Benutzer löschen. Der letzte Admin kann weder herabgestuft noch gelöscht werden; außerdem kann der eingeloggte Administrator sich nicht selbst über diese Seite löschen.

### Aktie verkaufen

Der Benutzer wählt in der Aktienansicht eine Anzahl aus, die höchstens seiner vorhandenen Position entspricht. Das System lädt den aktuellen Kurs, prüft die Anzahl und ruft `IDepotService.VerkaufenAsync` auf. Dabei werden die Position aktualisiert oder entfernt, der Erlös dem Verrechnungskonto gutgeschrieben und eine Verkaufstransaktion gespeichert.

### Verrechnungskonto

Der Benutzer kann über das Formular einen positiven Betrag einzahlen oder einen Betrag auszahlen, der sein aktuelles Guthaben nicht überschreitet. `Verrechnungskonto` prüft den Betrag; `DepotService` speichert das aktualisierte Konto in der SQLite-Datenbank.

### Portfolio anzeigen

Das System lädt alle Positionen des angemeldeten Benutzers über `DepotService.DepotLadenAsync` und berechnet den Einstandswert aus Anzahl und durchschnittlichem Kaufpreis. Der Benutzer kann eine Position auswählen; für diese wird der Kursverlauf von Massive geladen und als Diagramm mit Zeitraumwahl angezeigt.

### News und Kursverlauf

Die News-Seite ruft `IMarktDatenService.NewsLadenAsync` auf und erhält Daten von Massive. Die Aktienansicht ruft `KursverlaufLadenAsync` für den gewählten Zeitraum auf und zeigt die geladenen Tageskurse als Diagramm.

## 9. Technische Abläufe

*Autor: Suti*

- **Anmeldung und Autorisierung:** ASP.NET Core Identity verwaltet Benutzer, Passwörter und Rollen `User` und `Admin`. Bei der Registrierung wird die Rolle `User` zugewiesen. Aktienmarkt- und Depotseiten sind rollenbasiert geschützt; die Settings-Seite ist ausschließlich für `Admin` freigegeben. Der Root-Pfad leitet zur Anmeldung mit Rücksprung zum Aktienmarkt weiter.
- **Aktiensuche:** `AktienmarktModel.OnGetAsync` ruft über `IAktienDatenService` die `FinnhubVerbindung` auf. Gefundene Aktien werden mit dem aktuellen Kurs ausgestattet.
- **Kursverlauf:** `AktienmarktModel` ruft über `IMarktDatenService` die `MassiveVerbindung` auf und erstellt ein `Kursverlauf`-Objekt mit Kurspunkten.
- **News:** `NewsModel.OnGetAsync` ruft `IMarktDatenService.NewsLadenAsync` auf und übergibt die sortierten Daten an die Razor-View.
- **Portfolio:** `PortfolioModel.OnGetAsync` lädt Positionen über `IDepotService.DepotLadenAsync`, erlaubt die Auswahl eines Titels und fordert dessen Kursverlauf an. Die View zeigt Positionen, Einstandswerte und das Kursdiagramm.
- **Kauf und Verkauf:** `DepotService` lädt Konto und Depot aus EF Core. `Depot` führt die Fachlogik aus. Konto, Position und Transaktion werden in einem gemeinsamen `SaveChangesAsync` gespeichert.
- **Verrechnungskonto:** `VerrechnungskontoModel` verarbeitet Einzahlungen und Auszahlungen und speichert Änderungen über `IDepotService.KontoSpeichernAsync`.
- **Profilverwaltung:** `DatenVerwaltenModel` ist für angemeldete Benutzer zugänglich. Es liest und aktualisiert E-Mail-Adresse und Telefonnummer des aktuellen Kontos; eine geänderte E-Mail wird auch als Benutzername übernommen. `SignInManager` erneuert danach die Anmeldesitzung.
- **Adminverwaltung:** `SettingsModel` verwendet `UserManager<ApplicationUser>` zur Benutzerauflistung, Rollenänderung und Kontolöschung. Schutzprüfungen verhindern Selbstlöschung und das Entfernen des letzten Admins.
- **Caching:** Finnhub-Kurse und Massive-Kursverläufe werden für zehn Minuten in statischen Caches zwischengespeichert, um API-Kontingente zu schonen.

