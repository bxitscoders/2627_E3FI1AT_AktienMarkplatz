using System.Security.Claims;
using AktienMarkplatz.Classes;
using AktienMarkplatz.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    // Zeigt die Aktien, die der Benutzer besitzt.
    // TODO: Aktuelle Kurse, Gewinn/Verlust und Wertverlauf des Portfolios anzeigen.
    public class PortfolioModel : PageModel
    {
        private readonly IDepotService _depot;

        public PortfolioModel(IDepotService depot)
        {
            _depot = depot;
        }

        // Das Depot des eingeloggten Benutzers mit allen Positionen.
        public Depot Depot { get; private set; } = null!;

        public async Task OnGetAsync()
        {
            Depot = await _depot.DepotLadenAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
