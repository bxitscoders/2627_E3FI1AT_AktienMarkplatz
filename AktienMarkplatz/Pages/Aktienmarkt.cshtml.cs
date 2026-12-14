using System.Linq;
using System.Threading.Tasks;
using AktienMarkplatz.API;
using AktienMarkplatz.Classes;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    // Seite zum Suchen einer Aktie und Anzeigen ihres aktuellen Kurses.
    public class AktienmarktModel : PageModel
    {
        // Feste Auswahl bekannter Aktien fuer die "Groesste Aktien"-Uebersicht.
        private static readonly (string Ticker, string Name)[] BeispielAktien =
        {
            ("AAPL", "Apple Inc."),
            ("MSFT", "Microsoft Corp."),
            ("SAP", "SAP SE"),
            ("AMZN", "Amazon.com Inc."),
            ("NVDA", "NVIDIA Corp."),
        };

        private readonly IAktienDatenService _aktienDaten;
        private readonly IMarktDatenService _marktDaten;

        // Die Seite kennt nur die Interfaces. Welche Klasse dahinter steckt
        // (FinnhubVerbindung, MassiveVerbindung), wird in Program.cs festgelegt.
        public AktienmarktModel(IAktienDatenService aktienDaten, IMarktDatenService marktDaten)
        {
            _aktienDaten = aktienDaten;
            _marktDaten = marktDaten;
        }

        // Die gesuchte Aktie, null wenn nichts gefunden wurde.
        public Aktie? GefundeneAktie { get; private set; }

        // Kursverlauf der gesuchten Aktie, null wenn keine Aktie gefunden wurde.
        public Kursverlauf? Verlauf { get; private set; }

        public string Symbol { get; set; } = string.Empty;

        public Boerse Boerse { get; private set; } = new();

        public async Task OnGetAsync(string symbol, string? zeitraum)
        {
            Symbol = symbol;

            if (!string.IsNullOrWhiteSpace(symbol))
            {
                GefundeneAktie = await _aktienDaten.AktieSuchen(symbol);

                if (GefundeneAktie is not null)
                {
                    Verlauf = await _marktDaten.KursverlaufLaden(GefundeneAktie.Symbol, zeitraum);
                }

                // Bei einer Suche wird nur das Ergebnis gezeigt, die Beispielaktien nicht.
                return;
            }

            Aktie[] geladeneAktien = await Task.WhenAll(
                BeispielAktien.Select(beispiel => _aktienDaten.AktieLaden(beispiel.Ticker, beispiel.Name)));

            foreach (Aktie aktie in geladeneAktien)
            {
                Boerse.Hinzufuegen(aktie);
            }
        }
    }
}
