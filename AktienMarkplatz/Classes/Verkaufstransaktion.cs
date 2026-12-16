namespace AktienMarkplatz.Classes
{
    public class Verkaufstransaktion : Transaktion
    {
        // Fuer Entity Framework.
        private Verkaufstransaktion()
        {
        }

        public Verkaufstransaktion(string userId, Aktie aktie, int anzahl, decimal preisPro)
            : base(userId, aktie, anzahl, preisPro)
        {
        }

        public override string Art() => "Verkauf";
    }
}
