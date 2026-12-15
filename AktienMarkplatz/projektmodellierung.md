# Projektmodellierung – Aktienmarktplatz

## 1. Projektbeschreibung und Technologie-Schema

**Projekt:** ASP.NET-Core-Webanwendung für einen Aktienmarktplatz mit Benutzeranmeldung, Aktien-/Dividendeninformationen, News und einem Verrechnungskonto.

**Ziel:** Benutzer können sich registrieren und anmelden, Aktien über einen externen Börsendienst suchen, Kursinformationen/Dividenden anzeigen und Guthaben zwischen dem eigenen Konto und dem zentralen Verrechnungskonto übertragen.

**Technologie-Schema:**

```text
Browser
  └─ Razor Pages (HTML/CSS/JavaScript)
	   ├─ ASP.NET Core Identity ── EF Core ── SQLite
	   ├─ AktienmarktModel / NewsModel / VerrechnungskontoModel
	   └─ API/Connection ── HTTP/JSON ── Externe Polygon-API

Domain-Klassen: Aktie, Boerse, Benutzer, Depot, Position, Transaktion,
				Konto und KontoManager
```

| Ebene | Technologie / Bestandteile |
|---|---|
| Präsentation | Razor Pages, HTML, CSS, JavaScript, Identity-UI |
| Anwendung | ASP.NET Core .NET 10, PageModel-Klassen |
| Datenzugriff | Entity Framework Core, ASP.NET Core Identity, SQLite |
| Externe Datenquelle | Polygon-API über `HttpClient` und JSON-Response-Klassen |
| Entwicklungsumgebung | Visual Studio 2026, SQLite, dotnet-ef |

Die Datenbank enthält die ASP.NET-Identity-Tabellen. Die im Projekt verwendeten Konten werden aktuell in einer statischen Speicherstruktur verwaltet und sind nicht dauerhaft in SQLite gespeichert. Kurs-, Dividenden- und Newsdaten stammen von der externen API.

## 2. ERM – Entity-Relationship-Modell

### 2.1 Logisches Fachmodell

```mermaid
erDiagram
	BENUTZER ||--o| DEPOT : besitzt
	BENUTZER ||--|| KONTO : besitzt
	DEPOT ||--o{ POSITION : enthält
	POSITION }o--|| AKTIE : referenziert
	BENUTZER ||--o{ TRANSAKTION : führt_aus
	TRANSAKTION }o--|| AKTIE : betrifft
	BENUTZER ||--|| VERRECHNUNGSKONTO : verwaltet_oder_nutzt

	BENUTZER {
		string BenutzerId PK
		string Benutzername
		string EMail
	}
	KONTO {
		string OwnerId PK
		decimal Kontostand
	}
	DEPOT {
		string DepotId PK
		string BenutzerId FK
	}
	POSITION {
		string PositionId PK
		string DepotId FK
		string Symbol FK
		int Anzahl
		double DurchschnittlicherKaufpreis
	}
	AKTIE {
		string Symbol PK
		string Name
		double AktuellerKurs
		double VeraenderungHeuteProzent
	}
	TRANSAKTION {
		string TransaktionsId PK
		string BenutzerId FK
		string Symbol FK
		int Anzahl
		double PreisPro
		datetime Datum
	}
	VERRECHNUNGSKONTO {
		string OwnerId PK
		decimal Kontostand
	}
```

**Hinweis:** Dies ist das fachliche Sollmodell. In der aktuellen Implementierung sind `Konto`, `KontoManager`, `Depot`, `Position` und `Transaktion` als .NET-Klassen vorhanden. Eine dauerhafte Tabellenpersistierung dieser Domain-Entitäten ist noch nicht vollständig umgesetzt.

### 2.2 Persistiertes Datenmodell (ASP.NET Identity)

Die `ApplicationUser`-Klasse erbt von `IdentityUser` und erweitert das Modell derzeit nicht mit eigenen Eigenschaften.

```mermaid
erDiagram
	AspNetUsers ||--o{ AspNetUserClaims : hat
	AspNetUsers ||--o{ AspNetUserLogins : hat
	AspNetUsers ||--o{ AspNetUserTokens : hat
	AspNetUsers }o--o{ AspNetUserRoles : zugeordnet
	AspNetRoles }o--o{ AspNetUserRoles : zugeordnet
	AspNetRoles ||--o{ AspNetRoleClaims : hat

	AspNetUsers {
		string Id PK
		string UserName
		string NormalizedUserName
		string Email
		string NormalizedEmail
		string PasswordHash
		bool EmailConfirmed
	}
	AspNetRoles {
		string Id PK
		string Name
		string NormalizedName
	}
	AspNetUserRoles {
		string UserId FK
		string RoleId FK
	}
```

## 3. RM – Relationales Modell

Das relationale Modell des persistierten ASP.NET-Identity-Bestandteils wird im folgenden ER-Diagramm dargestellt:

```mermaid
erDiagram
	AspNetUsers ||--o{ AspNetUserClaims : "besitzt"
	AspNetUsers ||--o{ AspNetUserLogins : "nutzt"
	AspNetUsers ||--o{ AspNetUserTokens : "besitzt"
	AspNetUsers ||--o{ AspNetUserRoles : "hat"
	AspNetRoles ||--o{ AspNetUserRoles : "enthält"
	AspNetRoles ||--o{ AspNetRoleClaims : "besitzt"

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

### 3.1 Schlüssel und Beziehungen

| Relation | Primärschlüssel | Fremdschlüssel / Verweis |
|---|---|---|
| `AspNetUsers` | `Id` | – |
| `AspNetRoles` | `Id` | – |
| `AspNetUserRoles` | `UserId`, `RoleId` | `UserId` → `AspNetUsers.Id`; `RoleId` → `AspNetRoles.Id` |
| `AspNetUserClaims` | `Id` | `UserId` → `AspNetUsers.Id` |
| `AspNetRoleClaims` | `Id` | `RoleId` → `AspNetRoles.Id` |
| `AspNetUserLogins` | `LoginProvider`, `ProviderKey` | `UserId` → `AspNetUsers.Id` |
| `AspNetUserTokens` | `UserId`, `LoginProvider`, `Name` | `UserId` → `AspNetUsers.Id` |

### 3.2 Kardinalitäten

- Ein Benutzer kann mehrere Claims, Logins und Tokens besitzen.
- Ein Benutzer kann mehreren Rollen zugeordnet sein.
- Eine Rolle kann mehreren Benutzern zugeordnet sein.
- Eine Rolle kann mehrere Rollen-Claims besitzen.

Die Zuordnung zwischen Benutzern und Rollen wird über die Zwischentabelle `AspNetUserRoles` realisiert.

### Screenshot aus DB-Tool

> **Einfügen:** Öffnen Sie die SQLite-Datenbank (Standard: `Data/aktienmarktplatz.db`) in einem DB-Tool wie SQLiteStudio, DB Browser for SQLite oder Visual Studio. Erstellen Sie ein Bildschirmfoto des Schemas bzw. der Tabellensicht mit den `AspNet*`-Tabellen und speichern Sie es hier als `Doku/rm-screenshot.png`.

![Relationales Modell aus dem DB-Tool](Doku/rm-screenshot.png)

## 4. UML-Klassendiagramm

```mermaid
classDiagram
	class Aktie {
		+string Symbol
		+string Name
		+double AktuellerKurs
		+double VeraenderungHeuteProzent
		+KursAktualisieren(neuerKurs)
		+HandelstagFestlegen(eroeffnung, schluss)
		+Steigt() bool
		+VeraenderungCssKlasse() string
		+KursAenderung() string
	}

	class Boerse {
		-List~Aktie~ Aktien
		+Hinzufuegen(aktie)
		+GroessteAktien() List~Aktie~
	}

	class Position {
		+Aktie Aktie
		+int Anzahl
		+double DurchschnittlicherKaufpreis
		+AnzahlErhoehen(menge, kaufpreis)
		+AnzahlVerringern(menge) bool
		+GetAktuellerWert() double
	}

	class Depot {
		-List~Position~ Positionen
	}

	class Konto {
		-object _lock
		+string OwnerId
		+decimal Kontostand
		+Einzahlen(betrag) bool
		+Abheben(betrag) bool
		+TransferTo(ziel, betrag) bool
		+TransferToWithFee(ziel, betrag, feePercent) bool
	}

	class KontoManager {
		<<static>>
		+Konto Verrechnungskonto
		+GetOrCreateUserKonto(userId) Konto
		+GiveTestMoney(userId, betrag) bool
		+FundVerrechnungskonto(betrag) bool
		+TransferWithFee(fromId, toId, amount, feePercent) bool
	}

	class Connection {
		-HttpClient _httpClient
		+GetAktie(suchbegriff) DividendenAntwort
		+AktieLaden(ticker, name) Aktie
		+GetNews(limit, order) NewsSucheAntwort
	}

	class ApplicationUser

	Boerse o-- "*" Aktie
	Depot o-- "*" Position
	Position --> Aktie
	KontoManager --> Konto
	AktienmarktModel --> Connection
	AktienmarktModel --> Boerse
	ApplicationUser --|> IdentityUser
```

## 5. UML-Use-Case-Diagramm

```mermaid
flowchart LR
	Benutzer([Benutzer])

	Benutzer --> UC1([Registrieren])
	Benutzer --> UC2([Anmelden])
	Benutzer --> UC3([Aktie suchen])
	Benutzer --> UC4([Dividenden anzeigen])
	Benutzer --> UC5([News anzeigen])
	Benutzer --> UC6([Kontostand anzeigen])
	Benutzer --> UC7([Geld einzahlen])
	Benutzer --> UC8([Geld überweisen])

	UC3 --> UC4
	UC7 --> UC6
	UC8 --> UC6

	Identity[(ASP.NET Identity)]
	SQLite[(SQLite-Datenbank)]
	Polygon[(Externe Aktien-API)]

	UC1 --> Identity
	UC2 --> Identity
	UC3 --> Polygon
	UC4 --> Polygon
	UC5 --> Polygon
	UC6 --> SQLite
```

## 6. Use-Case „Aktie suchen“

| Punkt | Beschreibung |
|---|---|
| Akteur | Angemeldeter Benutzer |
| Ziel | Dividendeninformationen zu einer Aktie anzeigen |
| Vorbedingung | Benutzer ist angemeldet und die externe API ist erreichbar |
| Hauptablauf | 1. Benutzer öffnet `/Aktienmarkt`. 2. Benutzer gibt Ticker oder Namen ein. 3. Das Formular sendet eine GET-Anfrage. 4. `AktienmarktModel` erstellt eine `Connection`. 5. `GetAktie()` ruft die externe API auf. 6. Die JSON-Antwort wird in `DividendenAntwort` deserialisiert. 7. Die Seite zeigt Tabelle oder Leerzustand. |
| Alternativablauf | Eingabe ist leer oder keine Daten gefunden: Es wird eine passende Meldung angezeigt. |
| Nachbedingung | Die Dividendenhistorie ist für den Benutzer sichtbar. |

### UML-Sequenzdiagramm für den Use Case

```mermaid
sequenceDiagram
	actor Benutzer
	participant Razor as Aktienmarkt-Seite
	participant Page as AktienmarktModel
	participant API as Connection
	participant Service as Polygon-API

	Benutzer->>Razor: Ticker oder Name eingeben
	Razor->>Page: OnGetAsync(symbol)
	Page->>API: GetAktie(symbol)
	API->>Service: HTTP GET mit API-Key
	Service-->>API: JSON-Dividendenantwort
	API-->>Page: DividendenAntwort
	Page-->>Razor: Antwort und Symbol
	Razor-->>Benutzer: Tabelle oder Leerzustand
```

## 7. Technische Abläufe

- **Anmeldung:** ASP.NET Core Identity übernimmt Registrierung, Login, Passwort-Hashing und Autorisierung.
- **Aktienmarkt:** `AktienmarktModel.OnGetAsync` ruft `Connection.GetAktie` und lädt die Übersicht bekannter Aktien über `Connection.AktieLaden` auf.
- **News:** `NewsModel.OnGetAsync` ruft `Connection.GetNews` auf und filtert die Ausgabe nach ausgewählter Sortierung.
- **Verrechnungskonto:** `KontoManager` verwaltet Konten und das zentrale Verrechnungskonto im Arbeitsspeicher. Überweisungen werden mit Objektlocks und Gebührenberechnung ausgeführt.

## 8. Dokumentationshinweise

- Den Screenshot des relationalen Modells nach dem Erstellen unter `AktienMarkplatz/Doku/rm-screenshot.png` ablegen.
- API-Schlüssel nicht in Dokumentation, Git oder Screenshots sichtbar veröffentlichen.
- Bei Erweiterung der Domain-Entitäten um Persistierung müssen ERM, RM und das Datenbank-Schema erneut abgestimmt werden.
