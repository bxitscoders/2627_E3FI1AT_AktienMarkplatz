# Projektmodellierung – Aktienmarktplatz

## 1. Projektbeschreibung

Der Aktienmarktplatz ist eine ASP.NET-Core-Webanwendung mit Razor Pages. Angemeldete Benutzer können Aktien suchen, aktuelle Kurse und Kursverläufe anzeigen, Aktien kaufen und verkaufen, ihr Depot einsehen sowie Geld auf ein persönliches Verrechnungskonto einzahlen oder auszahlen.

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

## 2. Technologie-Schema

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
| Identität | ASP.NET Core Identity, IdentityRole | Registrierung, Anmeldung, Rollen und Autorisierung |
| Datenzugriff | Entity Framework Core, SQLite | Benutzer-, Konto-, Position- und Transaktionsdaten |
| Aktiendaten | Finnhub-API über `HttpClient` | Aktiensuche und aktuelle Kurse |
| Marktdaten | Massive-API über `HttpClient` | Kursverläufe und Börsen-News |
| Dependency Injection | ASP.NET Core DI-Container | Bereitstellung der Schnittstellen-Implementierungen |
| Entwicklung | Visual Studio 2026, dotnet-ef | Entwicklung, Migration und Build |

## 3. ERM – Entity-Relationship-Modell

### 3.1 Persistiertes Datenmodell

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

Aktien selbst werden nicht in einer lokalen Tabelle gespeichert. Aktuelle Kursdaten werden von Finnhub geladen. Der Kursverlauf stammt von Massive. Depotpositionen enthalten nur das Tickersymbol, den Namen, die Anzahl und den durchschnittlichen Kaufpreis.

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

Das relationale Modell umfasst die von ASP.NET Identity verwalteten Benutzer- und Rollentabellen sowie die zusätzlich persistierten `Verrechnungskonten`, `Positionen` und `Transaktionen`:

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
| `Verrechnungskonten` | `Id` | `UserId` → `AspNetUsers.Id`; 1:1 je Benutzer |
| `Positionen` | `Id` | `UserId` → `AspNetUsers.Id` |
| `Transaktionen` | `Id` | `UserId` → `AspNetUsers.Id`; TPH-Spalte `Discriminator` |

### 4.2 Kardinalitäten

- Ein Benutzer kann mehrere Claims, Logins und Tokens besitzen.
- Ein Benutzer besitzt genau ein Verrechnungskonto.
- Ein Benutzer kann mehrere Positionen besitzen; je Benutzer und Tickersymbol ist eine Position vorgesehen.
- Ein Benutzer kann mehrere Kauf- und Verkauftransaktionen besitzen.
- Ein Benutzer kann mehreren Rollen zugeordnet sein.
- Eine Rolle kann mehreren Benutzern zugeordnet sein.
- Eine Rolle kann mehrere Rollen-Claims besitzen.

Die Zuordnung zwischen Benutzern und Rollen wird über die Zwischentabelle `AspNetUserRoles` realisiert. `Verrechnungskonten.UserId` ist zugleich Fremdschlüssel und eindeutige 1:1-Beziehung zum Benutzer. `Positionen.UserId` und `Transaktionen.UserId` verweisen auf den Benutzer; beim Löschen eines Benutzers werden diese abhängigen Daten per Modellkonfiguration gelöscht.

`Transaktionen` verwendet Entity Framework Core Table-per-Hierarchy: Kauf- und Verkauftransaktionen werden gemeinsam in einer Tabelle gespeichert. Die Spalte `Discriminator` unterscheidet die konkrete Transaktionsart.

## 5. UML-Klassendiagramm

Das Klassendiagramm ist bewusst auf die wichtigsten Klassen und Beziehungen beschränkt. Es verwendet einfache Mermaid-Klassennamen ohne Namespaces oder Sonderformatierungen, damit es auch in Markdown-Viewern mit älteren Mermaid-Versionen dargestellt wird.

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

	class IAktienDatenService {
		<<interface>>
		+AktieSuchen(suchbegriff)
		+AktieLaden(ticker, name)
	}
	class IMarktDatenService {
		<<interface>>
		+KursverlaufLaden(ticker, zeitraum)
		+NewsLaden(limit, order)
	}
	class IDepotService {
		<<interface>>
		+KontoLadenAsync(userId)
		+KontoSpeichernAsync(konto)
		+DepotLadenAsync(userId)
		+KaufenAsync(userId, aktie, anzahl)
		+VerkaufenAsync(userId, aktie, anzahl)
	}

	class FinnhubVerbindung
	class MassiveVerbindung
	class DepotService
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
	VerrechnungskontoModel ..> IDepotService : nutzt
	NewsModel ..> IMarktDatenService : nutzt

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

```mermaid
flowchart LR
	Benutzer([Angemeldeter Benutzer])

	Benutzer --> UC1([Registrieren])
	Benutzer --> UC2([Anmelden])
	Benutzer --> UC3([Aktie suchen])
	Benutzer --> UC4([Aktuellen Kurs anzeigen])
	Benutzer --> UC5([Kursverlauf anzeigen])
	Benutzer --> UC6([Aktie kaufen])
	Benutzer --> UC7([Aktie verkaufen])
	Benutzer --> UC8([Portfolio anzeigen])
	Benutzer --> UC9([Geld einzahlen])
	Benutzer --> UC10([Geld auszahlen])
	Benutzer --> UC11([News anzeigen])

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
```

## 7. Use-Case „Aktie kaufen“

| Punkt | Beschreibung |
|---|---|
| Akteur | Angemeldeter Benutzer mit Rolle `User` |
| Ziel | Eine bestimmte Anzahl einer Aktie erwerben und in der Datenbank speichern |
| Vorbedingung | Benutzer ist angemeldet, besitzt ein Verrechnungskonto und die Aktiendaten sind verfügbar |
| Hauptablauf | 1. Benutzer sucht eine Aktie. 2. Das System lädt den aktuellen Kurs über Finnhub. 3. Der Benutzer gibt eine positive Anzahl ein. 4. Das System lädt Kontostand und Depot aus SQLite. 5. Das System prüft Kurs, Anzahl und verfügbares Guthaben. 6. `Depot.Kaufen()` zieht den Kaufbetrag ab und aktualisiert oder erstellt die Position. 7. `DepotService` speichert Konto, Position und Kauftransaktion gemeinsam. 8. Die Seite zeigt eine Erfolgsmeldung und leitet zur Aktienseite zurück. |
| Alternativablauf | Anzahl ungültig, Kurs nicht verfügbar oder Guthaben nicht ausreichend: Das System zeigt eine konkrete Fehlermeldung und beendet den Vorgang. |
| Nachbedingung | Verrechnungskonto und Position sind aktualisiert; eine Kauftransaktion ist in `Transaktionen` gespeichert. |

### UML-Sequenzdiagramm für den Use Case

```mermaid
sequenceDiagram
	actor Benutzer
	participant View as Aktienmarkt-Razor-View
	participant Page as AktienmarktModel
	participant AktieService as IAktienDatenService
	participant Finnhub as FinnhubVerbindung
	participant DepotService as IDepotService
	participant DB as SQLite / EF Core

	Benutzer->>View: Aktie suchen
	View->>Page: OnGetAsync(symbol)
	Page->>AktieService: AktieSuchen(symbol)
	AktieService->>Finnhub: HTTP-Aktienabfrage
	Finnhub-->>AktieService: Aktie und Kurs
	AktieService-->>Page: Aktie
	Page-->>View: Gefundene Aktie und Kursverlauf

	Benutzer->>View: Anzahl eingeben und Kaufen
	View->>Page: OnPostKaufenAsync(ticker, name, anzahl)
	Page->>AktieService: AktieLaden(ticker, name)
	Page->>DepotService: KontoLadenAsync(userId)
	DepotService->>DB: Konto lesen
	Page->>DepotService: KaufenAsync(userId, aktie, anzahl)
	DepotService->>DB: Konto, Position und Kauftransaktion speichern
	DB-->>DepotService: SaveChanges erfolgreich
	DepotService-->>Page: true
	Page-->>View: Meldung und Redirect zur Aktie
	View-->>Benutzer: Erfolgsmeldung
```

## 8. Weitere Use-Case-Abläufe

### Aktie verkaufen

Der Benutzer wählt in der Aktienansicht eine Anzahl aus, die höchstens seiner vorhandenen Position entspricht. Das System lädt den aktuellen Kurs, prüft die Anzahl und ruft `IDepotService.VerkaufenAsync` auf. Dabei werden die Position aktualisiert oder entfernt, der Erlös dem Verrechnungskonto gutgeschrieben und eine Verkaufstransaktion gespeichert.

### Verrechnungskonto

Der Benutzer kann über das Formular einen positiven Betrag einzahlen oder einen Betrag auszahlen, der sein aktuelles Guthaben nicht überschreitet. `Verrechnungskonto` prüft den Betrag; `DepotService` speichert das aktualisierte Konto in der SQLite-Datenbank.

### Portfolio anzeigen

Das System lädt alle Positionen des angemeldeten Benutzers über `DepotService.DepotLadenAsync` und berechnet den Einstandswert aus Anzahl und durchschnittlichem Kaufpreis.

### News und Kursverlauf

Die News-Seite ruft `IMarktDatenService.NewsLaden` auf und erhält Daten von Massive. Die Aktienansicht ruft `KursverlaufLaden` für den gewählten Zeitraum auf und zeigt die geladenen Tageskurse als Diagramm.

## 9. Technische Abläufe

- **Anmeldung und Autorisierung:** ASP.NET Core Identity verwaltet Benutzer und Passwortdaten. Seiten mit Aktien-, Depot- und Kontofunktionen verwenden die Rolle `User`; nicht angemeldete Benutzer werden zur Login-Seite geleitet.
- **Aktiensuche:** `AktienmarktModel.OnGetAsync` ruft über `IAktienDatenService` die `FinnhubVerbindung` auf. Gefundene Aktien werden mit dem aktuellen Kurs ausgestattet.
- **Kursverlauf:** `AktienmarktModel` ruft über `IMarktDatenService` die `MassiveVerbindung` auf und erstellt ein `Kursverlauf`-Objekt mit Kurspunkten.
- **News:** `NewsModel.OnGetAsync` ruft `IMarktDatenService.NewsLaden` auf und übergibt die sortierten Daten an die Razor-View.
- **Portfolio:** `PortfolioModel.OnGetAsync` lädt Positionen über `IDepotService.DepotLadenAsync` und zeigt Anzahl, Symbol, Namen und Einstandswerte.
- **Kauf und Verkauf:** `DepotService` lädt Konto und Depot aus EF Core. `Depot` führt die Fachlogik aus. Konto, Position und Transaktion werden in einem gemeinsamen `SaveChangesAsync` gespeichert.
- **Verrechnungskonto:** `VerrechnungskontoModel` verarbeitet Einzahlungen und Auszahlungen und speichert Änderungen über `IDepotService.KontoSpeichernAsync`.
- **Caching:** Finnhub-Kurse und Massive-Kursverläufe werden für zehn Minuten in statischen Caches zwischengespeichert, um API-Kontingente zu schonen.

