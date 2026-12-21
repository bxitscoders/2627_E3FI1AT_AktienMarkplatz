using AktienMarkplatz.Data; // Namespace von ApplicationUser ggf. anpassen
using AktienMarkplatz.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AktienMarkplatz.Pages
{
    [Authorize]
    public class DatenVerwaltenModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public DatenVerwaltenModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public string Email { get; set; } = string.Empty;

        public string? Telefonnummer { get; set; }

        public string? Fehler { get; set; }

        [TempData]
        public string? Meldung { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            Email = user.Email ?? user.UserName ?? string.Empty;
            Telefonnummer = user.PhoneNumber;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? email, string? telefonnummer)
        {
            // Es wird immer der eingeloggte Benutzer geändert, nie eine ID aus dem Formular.
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            email = email?.Trim() ?? string.Empty;
            telefonnummer = string.IsNullOrWhiteSpace(telefonnummer) ? null : telefonnummer.Trim();

            // Eingaben für die Anzeige behalten, falls ein Fehler auftritt
            Email = email;
            Telefonnummer = telefonnummer;

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            {
                Fehler = "Bitte eine gültige E-Mail-Adresse angeben.";
                return Page();
            }

            if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                var vorhanden = await _userManager.FindByEmailAsync(email);
                if (vorhanden is not null && vorhanden.Id != user.Id)
                {
                    Fehler = "Diese E-Mail-Adresse wird bereits verwendet.";
                    return Page();
                }

                var emailResult = await _userManager.SetEmailAsync(user, email);
                if (!emailResult.Succeeded)
                {
                    Fehler = FehlerText(emailResult);
                    return Page();
                }

                var nameResult = await _userManager.SetUserNameAsync(user, email);
                if (!nameResult.Succeeded)
                {
                    Fehler = FehlerText(nameResult);
                    return Page();
                }

                // SetEmailAsync setzt EmailConfirmed auf false, das würde sonst den Login blockieren
                user.EmailConfirmed = true;
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    Fehler = FehlerText(updateResult);
                    return Page();
                }
            }

            if (telefonnummer != user.PhoneNumber)
            {
                var phoneResult = await _userManager.SetPhoneNumberAsync(user, telefonnummer);
                if (!phoneResult.Succeeded)
                {
                    Fehler = FehlerText(phoneResult);
                    return Page();
                }
            }

            // Login-Cookie aktualisieren, sonst steht noch der alte Name darin
            await _signInManager.RefreshSignInAsync(user);

            Meldung = "Deine Daten wurden gespeichert.";
            return RedirectToPage();
        }

        private static string FehlerText(IdentityResult result)
            => string.Join(" ", result.Errors.Select(e => e.Description));
    }
}
