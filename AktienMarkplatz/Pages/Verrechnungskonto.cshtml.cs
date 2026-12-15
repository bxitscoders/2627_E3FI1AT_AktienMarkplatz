using System.Security.Claims;
using AktienMarkplatz.Classes;
using AktienMarkplatz.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    // Zeigt den Kontostand des eingeloggten Benutzers und erlaubt Einzahlungen.
    [Authorize]
    public class VerrechnungskontoModel : PageModel
    {
        private readonly IDepotService _depot;

        // Die Seite kennt nur das Interface, die Klasse dahinter wird in Program.cs festgelegt.
        public VerrechnungskontoModel(IDepotService depot)
        {
            _depot = depot;
        }

        public decimal Kontostand { get; private set; }

        [BindProperty]
        public decimal Betrag { get; set; }

        // TempData, damit die Meldung den Redirect nach dem Einzahlen ueberlebt.
        [TempData]
        public string? Meldung { get; set; }

        public async Task OnGetAsync()
        {
            Verrechnungskonto konto = await _depot.KontoLadenAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            Kontostand = konto.Kontostand;
        }

        public async Task<IActionResult> OnPostEinzahlenAsync()
        {
            Verrechnungskonto konto = await _depot.KontoLadenAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            if (konto.Einzahlen(Betrag))
            {
                await _depot.KontoSpeichernAsync(konto);
                Meldung = $"{Betrag:N2} $ wurden eingezahlt.";
            }
            else
            {
                Meldung = "Bitte einen Betrag größer als 0 eingeben.";
            }

            // Redirect, damit ein Neuladen der Seite nicht nochmal einzahlt.
            return RedirectToPage();
        }
        // Name muss zum Formular passen: asp-page-handler="Auszahlen" ruft OnPostAuszahlenAsync auf.
        public async Task<IActionResult> OnPostAuszahlenAsync()
        {
            Verrechnungskonto konto = await _depot.KontoLadenAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (Betrag <= 0)
            {
                Meldung = "Bitte einen Betrag größer als 0 eingeben.";
            }
            else if (konto.Auszahlen(Betrag))
            {
                await _depot.KontoSpeichernAsync(konto);
                Meldung = $"{Betrag:N2} $ wurden an dein Girokonto gesendet.";
            }
            else
            {
                Meldung = $"Nicht genug Geld: Auf dem Konto sind nur {konto.Kontostand:N2} $.";
            }

            // Redirect, damit ein Neuladen der Seite nicht nochmal auszahlt.
            return RedirectToPage();
        }
    }
}
