using System.Threading.Tasks;
using AktienMarkplatz.Classes;

namespace AktienMarkplatz.Services
{
    // Alles rund um das Geld und die Aktien eines Benutzers: Verrechnungskonto,
    // Kaufen und Verkaufen. Umgesetzt von DepotService (Datenbank).
    public interface IDepotService
    {
        // Holt das Verrechnungskonto des Benutzers und legt es beim ersten Mal an.
        Task<Verrechnungskonto> KontoLadenAsync(string userId);

        // Schreibt das Verrechnungskonto in die Datenbank.
        Task KontoSpeichernAsync(Verrechnungskonto konto);

        // Holt alle Positionen des Benutzers als Depot.
        Task<Depot> DepotLadenAsync(string userId);

        // Kauft Aktien zum Kurs von aktie.AktuellerKurs und bezahlt sie vom Verrechnungskonto.
        // Die Aktie vorher ueber IAktienDatenService laden, damit der Kurs aktuell ist. true = Kauf hat geklappt.
        Task<bool> KaufenAsync(string userId, Aktie aktie, int anzahl);

        // Verkauft Aktien und schreibt den Erloes dem Verrechnungskonto gut. true = Verkauf hat geklappt.
        Task<bool> VerkaufenAsync(string userId, Aktie aktie, int anzahl);
    }
}
