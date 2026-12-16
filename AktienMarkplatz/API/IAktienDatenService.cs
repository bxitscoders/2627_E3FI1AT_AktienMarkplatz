using System.Threading.Tasks;
using AktienMarkplatz.Classes;

namespace AktienMarkplatz.API
{
    // Liefert Aktien samt aktuellem Kurs. Umgesetzt von FinnhubVerbindung.
    // Die Seiten kennen nur dieses Interface, nicht die konkrete API.
    public interface IAktienDatenService
    {
        // Sucht zu einem Firmennamen oder Tickersymbol die passende Aktie, null wenn nichts gefunden wurde.
        Task<Aktie?> AktieSuchen(string suchbegriff);

        // Laedt den aktuellen Kurs zu einem bekannten Ticker.
        Task<Aktie> AktieLaden(string ticker, string name);
    }
}
