namespace AktienMarkplatz.Classes
{
    // Eine Aktie im Depot eines Benutzers, z. B. "10 Stueck Apple zu durchschnittlich 180 $".
    // Pro Benutzer und Aktie gibt es genau eine Position.
    public class Position
    {
        public int Id { get; set; }

        // Id des Identity-Benutzers, dem die Position gehoert.
        public string UserId { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Anzahl { get; set; }

        // Durchschnittlicher Preis pro Aktie ueber alle Kaeufe.
        public decimal DurchschnittlicherKaufpreis { get; set; }

        // Fuer Entity Framework.
        private Position()
        {
        }

        public Position(string userId, string symbol, string name)
        {
            UserId = userId;
            Symbol = symbol;
            Name = name;
        }

        // Nachkauf: Anzahl erhoehen und Durchschnittspreis neu berechnen.
        public void AnzahlErhoehen(int menge, decimal kaufpreis)
        {
            decimal gesamtwertAlt = Anzahl * DurchschnittlicherKaufpreis;
            decimal gesamtwertNeu = menge * kaufpreis;

            Anzahl += menge;
            DurchschnittlicherKaufpreis = (gesamtwertAlt + gesamtwertNeu) / Anzahl;
        }

        // Verkauf: false, wenn mehr verkauft werden soll als vorhanden ist.
        public bool AnzahlVerringern(int menge)
        {
            if (menge > Anzahl)
                return false;

            Anzahl -= menge;
            return true;
        }

        public bool IstLeer() => Anzahl == 0;

        // Aktueller Wert der Position zum uebergebenen Kurs.
        public decimal AktuellerWert(decimal aktuellerKurs) => Anzahl * aktuellerKurs;

        // Gewinn (positiv) oder Verlust (negativ) gegenueber dem Kaufpreis.
        public decimal GewinnVerlust(decimal aktuellerKurs) => AktuellerWert(aktuellerKurs) - Anzahl * DurchschnittlicherKaufpreis;
    }
}
