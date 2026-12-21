using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AktienMarkplatz.API;
using AktienMarkplatz.Classes;
using AktienMarkplatz.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    // Seite zum Suchen einer Aktie, Anzeigen ihres aktuellen Kurses und Kaufen.
    [Authorize(Roles = "User, Admin")]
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
        private readonly IDepotService _depot;

        // Die Seite kennt nur die Interfaces. Welche Klasse dahinter steckt
        // (FinnhubVerbindung, MassiveVerbindung), wird in Program.cs festgelegt.
        public AktienmarktModel(IAktienDatenService aktienDaten, IMarktDatenService marktDaten, IDepotService depot)
        {
            _aktienDaten = aktienDaten;
            _marktDaten = marktDaten;
            _depot = depot;
        }

        // Die gesuchte Aktie, null wenn nichts gefunden wurde.
        public Aktie? GefundeneAktie { get; private set; }

        // Kursverlauf der gesuchten Aktie, null wenn keine Aktie gefunden wurde.
        public Kursverlauf? Verlauf { get; private set; }

        public string Symbol { get; set; } = string.Empty;

        // Die Beispielaktien mit aktuellem Kurs, fuer die Tabelle "Aktienprodukte".
        public Aktie[] BeispielAktienKurse { get; private set; } = [];

        // Fuer den Kaufbereich: verfuegbares Geld und wie viele Stueck der Benutzer schon besitzt.
        public decimal Kontostand { get; private set; }
        public int AnzahlImDepot { get; private set; }

        // TempData, damit die Meldung den Redirect nach dem Kauf ueberlebt.
        [TempData]
        public string? Meldung { get; set; }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task OnGetAsync(string symbol, string? zeitraum)
        {
            Symbol = symbol;

            if (!string.IsNullOrWhiteSpace(symbol))
            {
                GefundeneAktie = await _aktienDaten.AktieSuchenAsync(symbol);

                if (GefundeneAktie is not null)
                {
                    Verlauf = await _marktDaten.KursverlaufLadenAsync(GefundeneAktie.Symbol, zeitraum);

                    Kontostand = (await _depot.KontoLadenAsync(UserId)).Kontostand;
                    Depot depot = await _depot.DepotLadenAsync(UserId);
                    AnzahlImDepot = depot.PositionSuchen(GefundeneAktie.Symbol)?.Anzahl ?? 0;
                }

                // Bei einer Suche wird nur das Ergebnis gezeigt, die Beispielaktien nicht.
                return;
            }

            BeispielAktienKurse = await Task.WhenAll(
                BeispielAktien.Select(beispiel => _aktienDaten.AktieLadenAsync(beispiel.Ticker, beispiel.Name)));
        }

        // Kauft Aktien. Der Kurs wird hier neu geladen und nicht aus dem Formular genommen,
        // damit niemand den Preis im Browser veraendern kann.
        public async Task<IActionResult> OnPostKaufenAsync(string ticker, string name, int anzahl)
        {
            Aktie aktie = await _aktienDaten.AktieLadenAsync(ticker, name);
            Verrechnungskonto konto = await _depot.KontoLadenAsync(UserId);
            decimal gesamt = anzahl * (decimal)aktie.AktuellerKurs;

            if (anzahl <= 0)
            {
                Meldung = "Bitte eine Anzahl größer als 0 eingeben.";
            }
            else if (aktie.AktuellerKurs <= 0)
            {
                Meldung = "Für diese Aktie gibt es gerade keinen Kurs. Bitte später erneut versuchen.";
            }
            else if (!konto.ReichtFuer(gesamt))
            {
                // Genug Geld? Wenn nicht: zeigen, wie viel gebraucht wird und wie viel fehlt.
                decimal fehlt = gesamt - konto.Kontostand;
                Meldung = $"Nicht genug Geld: {anzahl} × {aktie.Symbol} kosten {gesamt:N2} $, " +
                          $"auf dem Konto sind {konto.Kontostand:N2} $. Es fehlen {fehlt:N2} $.";
            }
            else if (await _depot.KaufenAsync(UserId, aktie, anzahl))
            {
                // konto ist dasselbe Objekt, das der DepotService geaendert hat (gleicher DbContext),
                // der Kontostand ist hier also schon der neue.
                Meldung = $"{anzahl} × {aktie.Symbol} für {gesamt:N2} $ gekauft. " +
                          $"Neuer Kontostand: {konto.Kontostand:N2} $.";
            }
            else
            {
                Meldung = "Kauf nicht möglich. Bitte erneut versuchen.";
            }

            // Redirect, damit ein Neuladen der Seite nicht nochmal kauft.
            return RedirectToPage(new { symbol = ticker });
        }

        // Verkauft Aktien. Wie beim Kaufen wird der Kurs neu geladen und nicht aus dem Formular genommen.
        public async Task<IActionResult> OnPostVerkaufenAsync(string ticker, string name, int anzahl)
        {
            Aktie aktie = await _aktienDaten.AktieLadenAsync(ticker, name);
            Verrechnungskonto konto = await _depot.KontoLadenAsync(UserId);
            Depot depot = await _depot.DepotLadenAsync(UserId);
            int imDepot = depot.PositionSuchen(aktie.Symbol)?.Anzahl ?? 0;
            decimal erloes = anzahl * (decimal)aktie.AktuellerKurs;

            if (anzahl <= 0)
            {
                Meldung = "Bitte eine Anzahl größer als 0 eingeben.";
            }
            else if (aktie.AktuellerKurs <= 0)
            {
                Meldung = "Für diese Aktie gibt es gerade keinen Kurs. Bitte später erneut versuchen.";
            }
            else if (anzahl > imDepot)
            {
                Meldung = $"Du besitzt nur {imDepot} × {aktie.Symbol}.";
            }
            else if (await _depot.VerkaufenAsync(UserId, aktie, anzahl))
            {
                Meldung = $"{anzahl} × {aktie.Symbol} für {erloes:N2} $ verkauft. " +
                          $"Neuer Kontostand: {konto.Kontostand:N2} $.";
            }
            else
            {
                Meldung = "Verkauf nicht möglich. Bitte erneut versuchen.";
            }

            // Redirect, damit ein Neuladen der Seite nicht nochmal verkauft.
            return RedirectToPage(new { symbol = ticker });
        }
    }
}
