# Interface-Struktur (MVVM)

*Autor: Levin Barth*

## Grundidee

Die Seiten (ViewModels) greifen nie direkt auf eine API oder die Datenbank zu.
Sie kennen nur ein **Interface** und bekommen das passende Objekt über den Konstruktor.
Welche Klasse hinter einem Interface steckt, steht an einer einzigen Stelle: `Program.cs`.

```
View (.cshtml)  ->  ViewModel (PageModel)  ->  Interface  ->  Klasse  ->  API / Datenbank
```

| MVVM | Im Projekt |
|---|---|
| View | `Pages/*.cshtml` |
| ViewModel | `Pages/*.cshtml.cs` (PageModel) |
| Model | `Classes/` (Fachklassen), `API/` (API-Zugriff), `Services/` (DB-Zugriff) |

## Die drei Interfaces

| Interface | Ordner | Methoden | Umgesetzt von | Benutzt von |
|---|---|---|---|---|
| `IAktienDatenService` | `API/` | `AktieSuchenAsync`, `AktieLadenAsync` | `FinnhubVerbindung` | Aktienmarkt |
| `IMarktDatenService` | `API/` | `KursverlaufLadenAsync`, `NewsLadenAsync` | `MassiveVerbindung` | Aktienmarkt, News |
| `IDepotService` | `Services/` | `KontoLadenAsync`, `KontoSpeichernAsync`, `DepotLadenAsync`, `KaufenAsync`, `VerkaufenAsync` | `DepotService` | Verrechnungskonto (später Portfolio, Kaufen/Verkaufen) |

## Registrierung in `Program.cs`

```csharp
builder.Services.AddScoped<IAktienDatenService, FinnhubVerbindung>();
builder.Services.AddScoped<IMarktDatenService, MassiveVerbindung>();
builder.Services.AddScoped<IDepotService, DepotService>();
```

## Beispiel: So benutzt eine Seite ein Interface

Vereinfacht aus `Pages/News.cshtml.cs`:

```csharp
public class NewsModel : PageModel
{
    private readonly IMarktDatenService _marktDaten;

    public NewsModel(IMarktDatenService marktDaten)   // kommt automatisch aus Program.cs
    {
        _marktDaten = marktDaten;
    }

    public async Task OnGetAsync(string? order)
    {
        Antwort = await _marktDaten.NewsLadenAsync(30, order ?? "desc");
    }
}
```

## Aufteilung der Verantwortung

- **Fachlogik** bleibt in den Klassen, z. B. `Verrechnungskonto.Einzahlen()` / `Auszahlen()` und `Depot.Kaufen()` / `Verkaufen()`.
- **Laden und Speichern** übernimmt der Service, z. B. `DepotService.KaufenAsync()`: Konto und Depot laden, `Depot.Kaufen()` aufrufen, alles in einem `SaveChanges` speichern.
- **API-Aufrufe** laufen über `ApiVerbindung` (gemeinsame Basisklasse mit HttpClient), von der `FinnhubVerbindung` und `MassiveVerbindung` erben.

## Warum so?

- Die Seite hängt nicht von Finnhub, Massive oder der Datenbank ab.
- Soll eine andere API benutzt werden, wird nur die Zeile in `Program.cs` geändert, keine Seite.
- Interfaces sind nach **Aufgabe** benannt (`IAktienDatenService`), nicht nach Anbieter (`IFinnhub`). So bleibt der Name richtig, auch wenn die API wechselt.

## Neues Interface hinzufügen

1. Interface anlegen, z. B. `Services/IEinstellungenService.cs`
2. Klasse schreiben, die es umsetzt: `public class EinstellungenService : IEinstellungenService`
3. In `Program.cs` registrieren: `builder.Services.AddScoped<IEinstellungenService, EinstellungenService>();`
4. In der Seite über den Konstruktor anfordern
