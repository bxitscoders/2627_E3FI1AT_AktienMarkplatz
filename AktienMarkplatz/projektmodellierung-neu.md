# Projektmodellierung – Aktienmarktplatz

## 1. Projektbeschreibung

**Projekt:** Der Aktienmarktplatz ist eine Webanwendung, mit der man den Aktienhandel simulieren kann. Benutzer legen ein Konto an, zahlen Spielgeld auf ihr Verrechnungskonto ein, suchen Aktien und kaufen oder verkaufen sie zum echten, aktuellen Börsenkurs. Die gekauften Aktien landen im eigenen Depot.

**Funktionen:**

- Registrieren und Anmelden (ASP.NET Core Identity, Rollen „Admin“ und „User“)
- Aktie nach Name oder Tickersymbol suchen, aktuellen Kurs und Tagesveränderung anzeigen
- Kursverlauf als Liniendiagramm für 1 Woche, 1 Monat, 6 Monate oder 1 Jahr
- Aktien kaufen und verkaufen. Bezahlt wird vom Verrechnungskonto, jede Transaktion wird gespeichert.
- Portfolio mit allen Positionen des Benutzers
- Verrechnungskonto: Kontostand anzeigen, Geld ein- und auszahlen
- Aktuelle Börsen-News

**Architektur:** Die Anwendung folgt dem MVVM-Muster von Razor Pages. Die Seiten (`.cshtml`) sind die View, die PageModels (`.cshtml.cs`) das ViewModel, die Klassen in `Classes/` das Model. Die Seiten greifen über Interfaces auf Dienste zu (`IDepotService`, `IAktienDatenService`, `IMarktDatenService`). Welche Klasse hinter einem Interface steckt, legt `Program.cs` per Dependency Injection fest.

### Technologie-Schema

```mermaid
flowchart LR
    Browser["Browser<br/>HTML · CSS · Bootstrap · Chart.js"]

    subgraph Server["ASP.NET Core (.NET 10)"]
        direction TB
        Pages["Razor Pages<br/>View + PageModel"]
        Services["Services<br/>IDepotService → DepotService"]
        Model["Fachklassen<br/>Depot · Position · Verrechnungskonto · Transaktion"]
        Api["API-Verbindungen<br/>FinnhubVerbindung · MassiveVerbindung"]
        Identity["ASP.NET Core Identity"]
        EF["Entity Framework Core"]
    end

    DB[("SQLite<br/>aktienmarktplatz.db")]
    Finnhub(["Finnhub-API<br/>Suche + aktueller Kurs"])
    Massive(["Massive-API<br/>Kursverlauf + News"])

    Browser -- "HTTP (GET/POST)" --> Pages
    Pages --> Services
    Pages --> Api
    Pages --> Identity
    Services --> Model
    Services --> EF
    Identity --> EF
    EF --> DB
    Api -- "HTTPS / JSON" --> Finnhub
    Api -- "HTTPS / JSON" --> Massive
```

| Ebene | Technologie |
|---|---|
| Präsentation | Razor Pages, HTML, CSS, Bootstrap, Chart.js (Kursdiagramm) |
| Anwendung | ASP.NET Core (.NET 10), C#, Dependency Injection |
| Datenzugriff | Entity Framework Core 10 (Code First, Migrations), ASP.NET Core Identity |
| Datenbank | SQLite |
| Externe Daten | Finnhub-API (Aktiensuche, Kurse), Massive-API (Kursverlauf, News), per `HttpClient` und JSON |
| Werkzeuge | Visual Studio, Git/GitHub, dotnet-ef |

Aktienkurse werden nicht in der Datenbank gespeichert, sondern bei Bedarf von der API geholt und 10 Minuten zwischengespeichert. In der Datenbank liegen nur Benutzer, Konten, Positionen und Transaktionen.

---

## 2. ERM – Entity-Relationship-Modell

```mermaid
erDiagram
    BENUTZER ||--|| VERRECHNUNGSKONTO : "besitzt"
    BENUTZER ||--o{ POSITION : "hält"
    BENUTZER ||--o{ TRANSAKTION : "führt aus"

    BENUTZER {
        string Id PK
        string UserName
        string Email
        string PasswordHash
    }
    VERRECHNUNGSKONTO {
        int Id PK
        string UserId FK
        decimal Kontostand
    }
    POSITION {
        int Id PK
        string UserId FK
        string Symbol
        string Name
        int Anzahl
        decimal DurchschnittlicherKaufpreis
    }
    TRANSAKTION {
        int Id PK
        string UserId FK
        string Discriminator "Kauf oder Verkauf"
        datetime Datum
        string Symbol
        string Name
        int Anzahl
        decimal PreisPro
    }
```

**Beziehungen:**

| Beziehung | Kardinalität | Bedeutung |
|---|---|---|
| Benutzer – Verrechnungskonto | 1 : 1 | Jeder Benutzer hat genau ein Konto. Es wird beim ersten Aufruf automatisch angelegt. |
| Benutzer – Position | 1 : n | Ein Benutzer hat beliebig viele Positionen, pro Aktie genau eine. |
| Benutzer – Transaktion | 1 : n | Jeder Kauf und Verkauf wird als eigene Transaktion gespeichert. |

**Generalisierung:** Eine Transaktion ist entweder ein Kauf oder ein Verkauf. Beide Arten haben dieselben Attribute und liegen deshalb in einer gemeinsamen Tabelle. Die Spalte `Discriminator` unterscheidet sie (Single Table Inheritance bzw. Table-per-Hierarchy).

**Hinweis zur Aktie:** Die Aktie ist bewusst keine eigene Entität. Name und Kurs kommen live von der API. Position und Transaktion speichern nur Symbol und Name. Bei der Transaktion wird zusätzlich der Preis zum Zeitpunkt des Handels festgehalten.

Die Identity-Tabellen für Rollen, Claims, Logins und Tokens (`AspNetRoles`, `AspNetUserRoles` usw.) stellt ASP.NET Core Identity bereit. Im ERM sind sie zur Übersicht weggelassen.

---

## 3. RM – Relationales Modell

Schreibweise: <u>Primärschlüssel</u> unterstrichen, ↑ Fremdschlüssel.

- **AspNetUsers** (<u>Id</u>, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
- **Verrechnungskonten** (<u>Id</u>, ↑UserId, Kontostand)
- **Positionen** (<u>Id</u>, ↑UserId, Symbol, Name, Anzahl, DurchschnittlicherKaufpreis)
- **Transaktionen** (<u>Id</u>, ↑UserId, Discriminator, Datum, Symbol, Name, Anzahl, PreisPro)
- **AspNetRoles** (<u>Id</u>, Name, NormalizedName, ConcurrencyStamp)
- **AspNetUserRoles** (<u>↑UserId</u>, <u>↑RoleId</u>)

| Tabelle | Primärschlüssel | Fremdschlüssel | Besonderheit |
|---|---|---|---|
| `AspNetUsers` | `Id` (TEXT, GUID) | – | von Identity erzeugt |
| `Verrechnungskonten` | `Id` (INTEGER) | `UserId` → `AspNetUsers.Id` | `UserId` ist **UNIQUE** → 1:1 |
| `Positionen` | `Id` (INTEGER) | `UserId` → `AspNetUsers.Id` | Index auf `UserId` |
| `Transaktionen` | `Id` (INTEGER) | `UserId` → `AspNetUsers.Id` | `Discriminator` = „Kauftransaktion“ / „Verkaufstransaktion“ |
| `AspNetUserRoles` | `UserId`, `RoleId` | → `AspNetUsers`, → `AspNetRoles` | Zwischentabelle n:m |

Alle Fremdschlüssel auf `AspNetUsers` haben **ON DELETE CASCADE**: Wird ein Benutzer gelöscht, verschwinden auch sein Konto, seine Positionen und Transaktionen.

Das Schema wird nicht von Hand angelegt, sondern von Entity Framework Core aus den C#-Klassen erzeugt (Code First). Die Migration `DepotTabellen` legt `Positionen` und `Transaktionen` an, die Migration `VerrechnungskontoTabelle` legt `Verrechnungskonten` an.

### Screenshot aus dem DB-Tool

![Relationales Modell aus dem DB-Tool](Doku/rm-screenshot.png)

*Datenbank `Data/aktienmarktplatz.db`, geöffnet in DB Browser for SQLite.*

---

## 4. UML-Klassendiagramme

### 4.1 Fachklassen (Model)

```mermaid
classDiagram
    class Depot {
        +string UserId
        +List~Position~ Positionen
        +PositionSuchen(symbol) Position
        +Kaufen(konto, aktie, anzahl) Kauftransaktion
        +Verkaufen(konto, aktie, anzahl) Verkaufstransaktion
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
        +IstLeer() bool
        +AktuellerWert(kurs) decimal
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

    class Transaktion {
        <<abstract>>
        +int Id
        +string UserId
        +DateTime Datum
        +string Symbol
        +string Name
        +int Anzahl
        +decimal PreisPro
        +Gesamtbetrag() decimal
        +Art()* string
    }

    class Kauftransaktion {
        +Art() string
    }

    class Verkaufstransaktion {
        +Art() string
    }

    class Aktie {
        +string Symbol
        +string Name
        +double AktuellerKurs
        +double VeraenderungHeuteProzent
        +KursAktualisieren(neuerKurs)
        +HandelstagFestlegen(eroeffnung, schluss)
        +Steigt() bool
    }

    class Kursverlauf {
        +string Titel
        +string Zeitraum
        +List~Kurspunkt~ Punkte
        +PunktHinzufuegen(datum, wert)
        +Hoechst() double
        +Tiefst() double
        +VeraenderungProzent() double
        +StartDatum() DateTime
    }

    class Kurspunkt {
        +DateTime Datum
        +double Wert
    }

    Depot "1" o-- "*" Position : enthält
    Depot ..> Verrechnungskonto : bezahlt über
    Depot ..> Aktie : nutzt Kurs
    Depot ..> Kauftransaktion : erzeugt
    Depot ..> Verkaufstransaktion : erzeugt
    Transaktion <|-- Kauftransaktion
    Transaktion <|-- Verkaufstransaktion
    Kursverlauf "1" *-- "*" Kurspunkt
```

`Depot` enthält die Kauf- und Verkaufslogik, kennt aber keine Datenbank. Ein Kauf prüft das Geld (`Verrechnungskonto.Auszahlen`), passt die Position an (`AnzahlErhoehen`) und liefert eine `Kauftransaktion` zurück.

### 4.2 Services und API (Dependency Injection)

```mermaid
classDiagram
    class IDepotService {
        <<interface>>
        +KontoLadenAsync(userId) Verrechnungskonto
        +KontoSpeichernAsync(konto)
        +DepotLadenAsync(userId) Depot
        +KaufenAsync(userId, aktie, anzahl) bool
        +VerkaufenAsync(userId, aktie, anzahl) bool
    }
    class DepotService {
        -ApplicationDbContext _db
    }

    class IAktienDatenService {
        <<interface>>
        +AktieSuchen(suchbegriff) Aktie
        +AktieLaden(ticker, name) Aktie
    }
    class IMarktDatenService {
        <<interface>>
        +KursverlaufLaden(ticker, zeitraum) Kursverlauf
        +NewsLaden(limit, order) MassiveNewsAntwort
    }

    class ApiVerbindung {
        <<abstract>>
        -HttpClient _httpClient
        #string _apiKey
        #AbfrageAusfuehren~T~(url) T
    }
    class FinnhubVerbindung
    class MassiveVerbindung

    class AktienmarktModel {
        +OnGetAsync(symbol, zeitraum)
        +OnPostKaufenAsync(ticker, name, anzahl)
        +OnPostVerkaufenAsync(ticker, name, anzahl)
    }
    class VerrechnungskontoModel {
        +OnGetAsync()
        +OnPostEinzahlenAsync()
        +OnPostAuszahlenAsync()
    }

    IDepotService <|.. DepotService
    IAktienDatenService <|.. FinnhubVerbindung
    IMarktDatenService <|.. MassiveVerbindung
    ApiVerbindung <|-- FinnhubVerbindung
    ApiVerbindung <|-- MassiveVerbindung

    AktienmarktModel --> IAktienDatenService
    AktienmarktModel --> IMarktDatenService
    AktienmarktModel --> IDepotService
    VerrechnungskontoModel --> IDepotService
```

Die Seiten hängen nur von den Interfaces ab. `FinnhubVerbindung` und `MassiveVerbindung` sind Adapter: Sie übersetzen die JSON-Antworten der APIs in die eigenen Klassen `Aktie` und `Kursverlauf`.

---

## 5. UML-Use-Case-Diagramm

```mermaid
flowchart LR
    Gast(["👤 Gast"])
    Benutzer(["👤 Benutzer"])
    Finnhub(["🖥 Finnhub-API"])
    Massive(["🖥 Massive-API"])

    subgraph System["Aktienmarktplatz"]
        UC1(["Registrieren"])
        UC2(["Anmelden"])
        UC3(["Aktie suchen"])
        UC4(["Kursverlauf anzeigen"])
        UC5(["Aktie kaufen"])
        UC6(["Aktie verkaufen"])
        UC7(["Portfolio anzeigen"])
        UC8(["Geld einzahlen"])
        UC9(["Geld auszahlen"])
        UC10(["News lesen"])
        UCK(["Kontostand prüfen"])
    end

    Gast --- UC1
    Gast --- UC2
    Benutzer --- UC3
    Benutzer --- UC5
    Benutzer --- UC6
    Benutzer --- UC7
    Benutzer --- UC8
    Benutzer --- UC9
    Benutzer --- UC10

    UC4 -. "«extend»" .-> UC3
    UC5 -. "«include»" .-> UCK
    UC9 -. "«include»" .-> UCK

    UC3 --- Finnhub
    UC5 --- Finnhub
    UC6 --- Finnhub
    UC4 --- Massive
    UC10 --- Massive
```

---

## 6. Use Case „Aktie kaufen“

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

### UML-Sequenzdiagramm „Aktie kaufen“

```mermaid
sequenceDiagram
    actor Benutzer
    participant Seite as AktienmarktModel
    participant API as FinnhubVerbindung
    participant Service as DepotService
    participant Depot
    participant Konto as Verrechnungskonto
    participant DB as SQLite (EF Core)

    Benutzer->>Seite: OnPostKaufenAsync(ticker, name, anzahl)
    Seite->>API: AktieLaden(ticker, name)
    API-->>Seite: Aktie mit aktuellem Kurs
    Seite->>Service: KontoLadenAsync(userId)
    Service->>DB: Konto lesen
    Service-->>Seite: Verrechnungskonto
    Seite->>Konto: ReichtFuer(gesamt)

    alt Geld reicht
        Seite->>Service: KaufenAsync(userId, aktie, anzahl)
        Service->>DB: Positionen lesen
        Service->>Depot: Kaufen(konto, aktie, anzahl)
        Depot->>Konto: Auszahlen(anzahl × kurs)
        Depot->>Depot: Position anlegen / AnzahlErhoehen()
        Depot-->>Service: Kauftransaktion
        Service->>DB: SaveChangesAsync() (Konto + Position + Transaktion)
        Service-->>Seite: true
        Seite-->>Benutzer: Redirect + „gekauft, neuer Kontostand …“
    else Geld reicht nicht
        Seite-->>Benutzer: Redirect + „Es fehlen … $“
    end
```
