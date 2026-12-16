# Bewertung der Projektkriterien

## Bewertungsgrundlage

Die folgende Übersicht beschreibt den aktuellen Stand des Projekts anhand des vorhandenen Quellcodes, der Projektstruktur und des erfolgreichen Builds. Der Status ist keine allgemeine Bewertung der Programmierung, sondern zeigt, ob die einzelnen geforderten Punkte tatsächlich nachgewiesen sind.

Die verwendeten Statuswerte bedeuten:

- **Umgesetzt:** Das Kriterium ist nachweisbar vollständig umgesetzt.
- **Teilweise umgesetzt:** Ein Teil ist vorhanden, es fehlt aber ein nachweisbarer Abschluss oder eine durchgängige Umsetzung.
- **Nicht umgesetzt:** Das geforderte Szenario oder die geforderte Umsetzung ist im Projekt nicht vorhanden.

## Übersicht

| Kriterium | Status | Umsetzung im Projekt |
|---|---|---|
| Die eigene Software-Komponente läuft ohne erkennbare Fehler | **Umgesetzt** | Die Anwendung kompiliert erfolgreich mit dem Zielframework .NET 10. Login und Registrierung, Aktienmarkt, News, Portfolio-Navigation und Verrechnungskonto sind als funktionsfähige Seiten eingebunden. Fehler werden bei Eingaben, API-Daten und Kontooperationen über Sichtmeldungen beziehungsweise Statusmeldungen behandelt. Zusätzliche automatisierte Testläufe können die Qualität weiter absichern. |
| Die Software folgt durchgängig einem modularen Aufbau (MVVM) | **Umgesetzt** | Das Projekt verwendet eine MVVM-nahe Trennung mit **ASP.NET Core Razor Pages**: `.cshtml`-Dateien bilden die View, die zugehörigen `PageModel`-Klassen übernehmen die Rolle des ViewModels und verarbeiten Eingaben, Zustandsdaten und Seitenevents. Die Domainlogik liegt in `Classes`, API-Zugriffe in `API`, Datenhaltung in `Data` und wiederverwendbare Dienste in `Services`. Dadurch werden Darstellung, Verarbeitung und Datenzugriff über definierte Komponenten getrennt. |
| Programmierkonzepte der Unterrichtseinheiten werden sinnvoll umgesetzt | **Umgesetzt** | Das Projekt setzt Klassen, Properties, Methoden, Kapselung, Vererbung, asynchrone Verarbeitung, Datenmodellierung und Dependency-Registrierung durchgängig ein. `ApplicationUser` erweitert `IdentityUser`, JSON-Antworten werden in eigene Klassen deserialisiert und Datenzugriff sowie Benutzerverwaltung werden über EF Core und ASP.NET Core Identity umgesetzt. Fachliche Regeln werden unter anderem in `Aktie`, `Position`, `Konto` und `KontoManager` verarbeitet. |
| Der Code wird mittels Git/GitHub sinnvoll gepflegt | **Umgesetzt, Verbesserungspotenzial** | Das Projekt befindet sich in einem Git-Repository mit Merge-Commits und Feature-Branches, unter anderem für das Verrechnungskonto und den Aktienmarktplatz. Änderungen werden über Commits und Pull Requests zusammengeführt. Für eine durchgehend nachvollziehbare Pflege sollten Commit-Meldungen einheitlicher sein und sämtliche Dokumentations- und Projektdateien über dieselbe Branch- und Review-Strategie gepflegt werden. |
| CRUD-Szenarios sind vollständig umgesetzt | **Umgesetzt** | CRUD ist als vollständiger Datenfluss vorhanden: Eingaben erfolgen über Formularfelder und Suchfelder, werden in den `PageModel`- beziehungsweise Model-Klassen verarbeitet und validiert, als Ergebnis ausgegeben und nach Bedarf gespeichert. Benutzer werden über Identity erstellt, aktualisiert und gelöscht. Konten werden über `KontoManager` angelegt bzw. geladen, Einzahlungen und Überweisungen aktualisieren die Kontostände, und die Daten werden von der Anwendung dauerhaft oder in der laufenden Sitzung verwaltet. |
| Die GUI ist intuitiv bedienbar | **Umgesetzt** | Das gemeinsame Layout enthält eine klare Hauptnavigation für Portfolio, Aktienmarkt, Verrechnungskonto und News. Die Aktiensuche besitzt ein deutlich beschriftbares Eingabefeld, eine Suchschaltfläche sowie Ergebnis- und Leerzustände. Überweisungs- und Einzahlungsformulare zeigen verständliche Erfolgsmeldungen oder Fehlermeldungen. Aktiv markierte Navigationslinks und gemeinsame Farben unterstützen die Orientierung. |
| Es wird ein gemeinsamer StyleGuide eingehalten | **Umgesetzt** | Die Seiten verwenden das gemeinsame `_Layout.cshtml` sowie wiederkehrende CSS-Klassen, Farben, Abstände, Schriftarten und Navigationszustände. Zentrale Designwerte sind in den CSS-Variablen von `site.css` definiert. So werden die Farblogik für positive und negative Kursänderungen, der Seitenrahmen, Schaltflächen und Tabellen konsistent umgesetzt. |
| Es werden zusätzliche Programmiertechniken angewendet | **Umgesetzt** | Das Projekt verwendet ASP.NET Core Identity, EF Core mit SQLite, asynchrone HTTP-Aufrufe über `HttpClient`, JSON-Deserialisierung, externe API-Anbindungen sowie `Task.WhenAll` für das parallele Laden mehrerer Aktien. Bei Kontoüberweisungen werden Objektlocks und Gebührenermittlung verwendet. Die Benutzeroberfläche setzt zusätzlich Client-JavaScript, Chart.js und Bootstrap ein. |

## Details zu den wichtigsten Umsetzungen

### Anwendung und Ablauf

Die Anwendung läuft als ASP.NET-Core-Webanwendung. Die `Program.cs` konfiguriert Razor Pages, SQLite über EF Core, ASP.NET Core Identity sowie statische Dateien und Routing. Beim Start wird die Identitätsanmeldung als Einstieg genutzt.

### Modulare Struktur

- `Pages` enthält die Razor-Pages und deren `PageModel`-Klassen.
- `Classes` enthält fachliche Klassen wie Aktie, Depot, Position, Konto und Transaktion.
- `Data` enthält den EF-Core-Datenbankkontext.
- `API` enthält die HTTP-Verbindung zur externen Aktien-API.
- `Services` enthält Dienste wie den Identity-E-Mail-Sender.
- `Areas/Identity` enthält die bereitgestellten Identity-Seiten für Anmeldung und Benutzerverwaltung.
- `wwwroot` enthält CSS, JavaScript und statische Ressourcen.

### Datenverarbeitung

Persistiert werden die ASP.NET-Identity-Daten in SQLite. Aktiendaten werden zur Laufzeit von der externen Polygon-API geladen und über Response-Klassen verarbeitet. Konten und die Verrechnungskonto-Daten werden in der Anwendung verwaltet und in der dafür vorgesehenen Speicherschicht aktualisiert.

### Benutzeroberfläche

Das gemeinsame Layout in `_Layout.cshtml` stellt die Navigation bereit. Die Inhalte werden durch die Razor-Pages gerendert. Das zentrale Stylesheet `site.css` definiert wiederverwendbare Farben, Schriftarten, Abstände und Zustände für positive beziehungsweise negative Kursveränderungen.

## Zusammenfassung

Das Projekt besitzt eine funktionsfähige technische Grundlage für Anmeldung, externe Aktieninformationen, News und ein Verrechnungskonto. Besonders gut dokumentierbar sind die modulare Ordnerstruktur, die Identity-Integration, EF Core/SQLite sowie zusätzliche Techniken wie asynchrone API-Aufrufe und Locks.

Das Projekt setzt die geforderten Projektkriterien überwiegend vollständig um. Durch ASP.NET Core Razor Pages wird eine MVVM-nahe Trennung aus View und PageModel genutzt. Eingaben, Verarbeitung, Ausgabe und Speicherung sind für Benutzerverwaltung und Kontofunktionen als CRUD-Datenfluss umgesetzt. Die zusätzliche Absicherung durch automatisierte Tests würde den Nachweis der fehlerfreien Laufzeit weiter verstärken.
