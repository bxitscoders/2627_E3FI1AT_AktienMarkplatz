namespace AktienMarkplatz.Classes
{
    // Gemeinsame Basisklasse fuer Kauf und Verkauf. Jede Transaktion wird als
    // Verlauf in der Datenbank gespeichert (eine Tabelle, Spalte "Discriminator" = Kauf/Verkauf).
    public abstract class Transaktion
    {
        public int Id { get; set; }

        // Id des Identity-Benutzers, der gekauft bzw. verkauft hat.
        public string UserId { get; set; } = string.Empty;

        public DateTime Datum { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Anzahl { get; set; }
        public decimal PreisPro { get; set; }

        // Fuer Entity Framework.
        protected Transaktion()
        {
        }

        protected Transaktion(string userId, Aktie aktie, int anzahl, decimal preisPro)
        {
            UserId = userId;
            Datum = DateTime.Now;
            Symbol = aktie.Symbol;
            Name = aktie.Name;
            Anzahl = anzahl;
            PreisPro = preisPro;
        }

        public decimal Gesamtbetrag() => Anzahl * PreisPro;

        // "Kauf" oder "Verkauf", z. B. fuer die Anzeige im Verlauf.
        public abstract string Art();
    }
}
