namespace AktienMarkplatz.Classes
{
    // Alle Aktien eines Benutzers. Enthaelt die Logik fuer Kaufen und Verkaufen.
    // Laden und Speichern uebernimmt der DepotService, diese Klasse kennt keine Datenbank.
    public class Depot
    {
        public string UserId { get; }
        public List<Position> Positionen { get; }

        public Depot(string userId, List<Position> positionen)
        {
            UserId = userId;
            Positionen = positionen;
        }

        // Sucht die Position zu einer Aktie, null wenn der Benutzer sie nicht besitzt.
        public Position? PositionSuchen(string symbol)
        {
            return Positionen.FirstOrDefault(p => p.Symbol == symbol);
        }

        // Kauft Aktien zum aktuellen Kurs und bezahlt sie vom Verrechnungskonto.
        // Gibt null zurueck, wenn die Anzahl ungueltig ist, kein Kurs vorliegt
        // oder das Geld auf dem Konto nicht reicht.
        public Kauftransaktion? Kaufen(Verrechnungskonto konto, Aktie aktie, int anzahl)
        {
            decimal kurs = (decimal)aktie.AktuellerKurs;

            if (anzahl <= 0 || kurs <= 0)
                return null;

            if (!konto.Auszahlen(anzahl * kurs))
                return null;

            Position? position = PositionSuchen(aktie.Symbol);
            if (position == null)
            {
                position = new Position(UserId, aktie.Symbol, aktie.Name);
                Positionen.Add(position);
            }
            position.AnzahlErhoehen(anzahl, kurs);

            return new Kauftransaktion(UserId, aktie, anzahl, kurs);
        }

        // Verkauft Aktien zum aktuellen Kurs und schreibt den Erloes dem Verrechnungskonto gut.
        // Gibt null zurueck, wenn die Anzahl ungueltig ist, kein Kurs vorliegt
        // oder der Benutzer nicht genug Aktien besitzt.
        public Verkaufstransaktion? Verkaufen(Verrechnungskonto konto, Aktie aktie, int anzahl)
        {
            decimal kurs = (decimal)aktie.AktuellerKurs;

            if (anzahl <= 0 || kurs <= 0)
                return null;

            Position? position = PositionSuchen(aktie.Symbol);
            if (position == null || !position.AnzahlVerringern(anzahl))
                return null;

            konto.Einzahlen(anzahl * kurs);

            // Alles verkauft: Position verschwindet aus dem Depot.
            if (position.IstLeer())
                Positionen.Remove(position);

            return new Verkaufstransaktion(UserId, aktie, anzahl, kurs);
        }

        // Summe aller Kaufpreise, also wie viel Geld im Depot steckt.
        public decimal Einstandswert()
        {
            return Positionen.Sum(p => p.Anzahl * p.DurchschnittlicherKaufpreis);
        }
    }
}
