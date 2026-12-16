using AktienMarkplatz.Models;

namespace AktienMarkplatz.Classes
{
    // Geldkonto eines Benutzers. Jeder Benutzer hat genau ein Verrechnungskonto,
    // von dem spaeter auch Aktienkaeufe bezahlt werden.
    public class Verrechnungskonto
    {
        public int Id { get; set; }

        // Id des Identity-Benutzers, dem das Konto gehoert.
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public decimal Kontostand { get; set; }

        // Geld aufs Konto. Gibt true zurueck, wenn der Betrag in die DB geschrieben wurde
        public bool Einzahlen(decimal betrag)
        {
            if (betrag <= 0) return false;
            Kontostand += betrag;
            return true;
        }

        // Ist genug Geld auf den Verrechnungskonto 
        public bool ReichtFuer(decimal betrag)
        {
            return Kontostand >= betrag;
        }

        // Gibt False wenn nicht genug Geld auf dem Konto ist oder Ungültg
        public bool Auszahlen(decimal betrag)
        {
            if (betrag <= 0) return false;
            if (!ReichtFuer(betrag)) return false;
            Kontostand -= betrag;
            return true;
        }
    }
}
