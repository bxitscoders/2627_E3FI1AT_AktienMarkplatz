# Styleguide – Aktienmarktplatz

*Autor: Tamino Schinke*

Dieser Styleguide legt fest, wie im Projekt Code, Oberfläche und Git-Commits geschrieben werden. Alle Teammitglieder halten sich daran, damit der Code einheitlich aussieht und jeder die Teile der anderen schnell versteht.

## 1. Sprache

- **Fachliche Bezeichner sind deutsch / Englisch:** Klassen, Methoden, Properties und Variablen heißen nach dem Fachbegriff, z. B. `Verrechnungskonto`, `Einzahlen`, `Kontostand`, `PositionSuchen`.

- **Umlaute werden in Bezeichnern umschrieben:** `ae`, `oe`, `ue`, `ss` statt `ä`, `ö`, `ü`, `ß`, z. B. `AnzahlErhoehen`, `PunktHinzufuegen`.

- **Englisch nur bei Vorgaben des Frameworks:** Namen, die ASP.NET Core vorgibt, bleiben englisch, z. B. `OnGetAsync`, `OnPostAsync`, `PageModel`, `ApplicationUser`, `UserManager`.

- **Kommentare und Oberflächentexte sind deutsch.** In der Oberfläche werden echte Umlaute verwendet.

## 2. Benennung in C#

| Element | Schreibweise | Beispiel |
|---|---|---|
| Klasse, Record | PascalCase, Substantiv | `Depot`, `Kauftransaktion` |
| Interface | `I` + PascalCase | `IDepotService`, `IAktienDatenService` |
| Methode | PascalCase, möglichst Verb | `Kaufen`, `KontoLadenAsync`, `ReichtFuer` |
| Asynchrone Methode | endet auf `Async` | `DepotLadenAsync`, `KaufenAsync` |
| Property | PascalCase | `Kontostand`, `AktuellerKurs` |
| Privates Feld | `_` + camelCase, möglichst `readonly` | `_depot`, `_marktDaten` |
| Parameter, lokale Variable | camelCase | `userId`, `anzahl`, `gesamt` |
| PageModel | Seitenname + `Model` | `PortfolioModel` |
| Page-Handler | `OnGet`/`OnPost` + Aktion + `Async` | `OnPostKaufenAsync` |

## 3. Aufbau und Formatierung

- **Einrückung:** 4 Leerzeichen, keine Tabs.

- **Geschweifte Klammern** stehen in einer eigenen Zeile (Allman-Stil). Ausnahme: kurze Abbruchbedingungen dürfen in einer Zeile stehen, z. B. `if (betrag <= 0) return false;`.

- **Eine öffentliche Klasse pro Datei**, Dateiname = Klassenname. Ausnahme: kleine Hilfsklassen für eine API-Antwort dürfen in derselben Datei stehen.

- **Namespace** entspricht dem Ordner, z. B. `AktienMarkplatz.Services` für `Services/`.

- **Nullable-Prüfung ist eingeschaltet** (`<Nullable>enable</Nullable>`). Werte, die fehlen dürfen, werden mit `?` markiert. Der Build soll ohne Warnungen aus eigenem Code laufen.

- **Geldbeträge** werden als `decimal` gespeichert und mit `ToString("N2")` und `$` ausgegeben. Die Kurse kommen von der API in US-Dollar.

- **Kommentare** erklären, *warum* etwas so gelöst ist, nicht was jede Zeile tut, z. B. warum der Kurs beim Kaufen neu geladen wird.

## 4. Architektur (MVVM)

| Schicht | Ordner | Regel |
|---|---|---|
| View | `Pages/*.cshtml` | Nur Darstellung, keine Logik außer einfachen `if`/`foreach` |
| ViewModel | `Pages/*.cshtml.cs` | Nimmt Eingaben an und ruft Dienste **nur über Interfaces** auf |
| Model | `Classes/` | Fachlogik (Kaufen, Einzahlen, …), kennt weder Datenbank noch API |
| Dienste | `Services/`, `API/` | Datenbank- und API-Zugriff, jeweils hinter einem Interface |


- **Interfaces und Dependency Injection:** Neue Dienste bekommen ein Interface und werden in `Program.cs` registriert. PageModels bekommen das Interface über den Konstruktor.

- **Seitenschutz:** Jede Seite mit Benutzerdaten bekommt `[Authorize]`, Admin-Seiten `[Authorize(Roles = "Admin")]`.

- **POST-Handler leiten nach dem Speichern um** (Post-Redirect-Get), damit ein Neuladen nichts doppelt ausführt.

## 5. Oberfläche (Razor und CSS)

- **Gemeinsames Layout:** Alle Seiten nutzen `Pages/Shared/_Layout.cshtml`.

- **Farben, Abstände und Schriften** kommen aus den CSS-Variablen in `wwwroot/css/site.css`, z. B. `var(--akzent)`, `var(--gain)` für steigende und `var(--loss)` für fallende Kurse. Neue Farben werden als Variable in `site.css` angelegt statt als fester Wert in einer Seite.

- **Seitenspezifisches CSS** steht in der zugehörigen `.cshtml.css`-Datei (CSS-Isolation), z. B. `Portfolio.cshtml.css`.

- **CSS-Klassen nach BEM:** `block__element--modifier`, deutsch benannt, z. B. `kauf__form`, `konto-kopf__betrag`, `btn--sekundaer`.

- **Meldungen** an den Benutzer sind kurze, ganze deutsche Sätze und sagen, was zu tun ist, z. B. „Bitte eine Anzahl größer als 0 eingeben.“

## 6. Datenbank

- **Code First:** Tabellen entstehen aus den C#-Klassen über Entity Framework Core. Änderungen am Schema immer per Migration (`dotnet ef migrations add <Name>`), nie direkt in der Datenbank.

- **Tabellennamen** sind deutsch und stehen im Plural: `Positionen`, `Transaktionen`, `Verrechnungskonten`.

- **Primärschlüssel** heißen `Id`, Fremdschlüssel auf den Benutzer heißen `UserId`.

## 7. Git

- **Commit-Nachrichten** sind deutsch, kurz und beschreiben die Änderung, z. B. „Verkaufen von Aktien hinzugefügt“. Nachrichten wie „Add new“ oder „fix“ sind nicht erlaubt.

- **Ein Commit = eine zusammengehörige Änderung.**- **Vor dem Push** wird gepullt und geprüft, dass das Projekt baut.

- **Erkennbare Namen:** Jedes Teammitglied committet unter einem einheitlichen Namen (`git config user.name`).

- **Am Ende liegt alles im `master`-Branch.**