using AktienMarkplatz.API;
using AktienMarkplatz.API.Massive;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    // Seite zum Anzeigen von News-Einträgen (zwei pro Reihe, max. 30 Einträge)
    [Authorize(Roles = "User, Admin")]
    public class NewsModel : PageModel
    {
        private readonly IMarktDatenService _marktDaten;

        // Die Seite kennt nur das Interface, die Klasse dahinter wird in Program.cs festgelegt.
        public NewsModel(IMarktDatenService marktDaten)
        {
            _marktDaten = marktDaten;
        }

        public MassiveNewsAntwort? Antwort { get; private set; }

        // Ausgewählte Sortierreihenfolge ("desc" oder "asc").
        public string SelectedOrder { get; private set; } = "desc";

        public async Task OnGetAsync(string? order)
        {
            // Bestimme Sortierreihenfolge (standard: neueste zuerst)
            SelectedOrder = string.IsNullOrWhiteSpace(order) ? "desc" : order;

            // Hole bis zu 30 News, mit gewählter Reihenfolge
            Antwort = await _marktDaten.NewsLadenAsync(30, SelectedOrder);
        }
    }
}
