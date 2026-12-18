using AktienMarkplatz.Data; // Namespace von ApplicationUser ggf. anpassen
using AktienMarkplatz.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AktienMarkplatz.Pages
{
    [Authorize(Roles = "Admin")]
    public class SettingsModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public SettingsModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public record UserRow(string Id, string Email, bool IsAdmin);

        public List<UserRow> Users { get; set; } = new();

        [TempData]
        public string? Message { get; set; }

        public async Task OnGetAsync() => await LoadUsersAsync();

        public async Task<IActionResult> OnPostMakeAdminAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                // Admin soll die User-Seiten nicht mehr sehen
                await _userManager.RemoveFromRoleAsync(user, "User");
            }

            Message = $"{user.Email} ist jetzt Admin.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveAdminAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                Message = "Der letzte Admin kann nicht entfernt werden.";
                return RedirectToPage();
            }

            await _userManager.RemoveFromRoleAsync(user, "Admin");
            await _userManager.AddToRoleAsync(user, "User");

            Message = $"{user.Email} ist kein Admin mehr.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            // Serverseitiger Schutz, falls jemand die Anfrage manuell abschickt
            if (user.Id == _userManager.GetUserId(User))
            {
                Message = "Du kannst dich nicht selbst löschen.";
                return RedirectToPage();
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    Message = "Der letzte Admin kann nicht gelöscht werden.";
                    return RedirectToPage();
                }
            }

            var result = await _userManager.DeleteAsync(user);

            Message = result.Succeeded
                ? $"{user.Email} wurde gelöscht."
                : $"Löschen fehlgeschlagen: {string.Join(", ", result.Errors.Select(e => e.Description))}";

            return RedirectToPage();
        }

        private async Task LoadUsersAsync()
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            var adminIds = admins.Select(a => a.Id).ToHashSet();

            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            Users = users
                .Select(u => new UserRow(u.Id, u.Email ?? u.UserName ?? "-", adminIds.Contains(u.Id)))
                .ToList();
        }
    }
}