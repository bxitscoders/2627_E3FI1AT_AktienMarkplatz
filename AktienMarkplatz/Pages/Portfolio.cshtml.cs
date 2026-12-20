using System.Security.Claims;
using AktienMarkplatz.API;
using AktienMarkplatz.Classes;
using AktienMarkplatz.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    // Zeigt die Aktien, die der Benutzer besitzt, und den Kursverlauf einer davon.
    [Authorize(Roles = "User, Admin")]
    public class PortfolioModel : PageModel
    {
        private readonly IDepotService _depot;
        private readonly IMarktDatenService _marktDaten;

        public PortfolioModel(IDepotService depot, IMarktDatenService marktDaten)
        {
            _depot = depot;
            _marktDaten = marktDaten;
        }

        // Das Depot des eingeloggten Benutzers mit allen Positionen.
        public Depot Depot { get; private set; } = null!;

        // Die Aktie, deren Kursverlauf angezeigt wird, null wenn das Depot leer ist.
        public Position? AusgewaehltePosition { get; private set; }

        // Kursverlauf der ausgewaehlten Aktie, null wenn das Depot leer ist.
        public Kursverlauf? Verlauf { get; private set; }

        public async Task OnGetAsync(string? symbol, string? zeitraum)
        {
            Depot = await _depot.DepotLadenAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Angeklickte Aktie anzeigen, sonst die erste im Depot.
            AusgewaehltePosition = Depot.PositionSuchen(symbol ?? "") ?? Depot.Positionen.FirstOrDefault();

            if (AusgewaehltePosition != null)
                Verlauf = await _marktDaten.KursverlaufLadenAsync(AusgewaehltePosition.Symbol, zeitraum);
        }
    }
}
