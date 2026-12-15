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

        // Geld aufs Konto. Gibt true zurueck, wenn der Betrag gutgeschrieben wurde.
        public bool Einzahlen(decimal betrag)
        {
            if (betrag <= 0) return false;
            Kontostand += betrag;
            return true;
        }

        // Prueft, ob genug Geld fuer den Betrag auf dem Konto ist.
        public bool ReichtFuer(decimal betrag)
        {
            return Kontostand >= betrag;
        }

        // Geld vom Konto. Gibt false zurueck, wenn der Betrag ungueltig ist oder das Konto ins Minus ginge.
        public bool Auszahlen(decimal betrag)
        {
            if (betrag <= 0) return false;
            if (!ReichtFuer(betrag)) return false;
            Kontostand -= betrag;
            return true;
        }
    }
}
