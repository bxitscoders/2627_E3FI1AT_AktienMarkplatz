namespace AktienMarkplatz.Classes
{
    public class Kauftransaktion : Transaktion
    {
        // Fuer Entity Framework.
        private Kauftransaktion()
        {
        }

        public Kauftransaktion(string userId, Aktie aktie, int anzahl, decimal preisPro)
            : base(userId, aktie, anzahl, preisPro)
        {
        }

        public override string Art() => "Kauf";
    }
}
