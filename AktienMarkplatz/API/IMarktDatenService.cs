using System.Threading.Tasks;
using AktienMarkplatz.API.Massive;
using AktienMarkplatz.Classes;

namespace AktienMarkplatz.API
{
    // Liefert Marktdaten: Kursverlauf einer Aktie und aktuelle Boersen-News.
    // Umgesetzt von MassiveVerbindung. Die Seiten kennen nur dieses Interface.
    public interface IMarktDatenService
    {
        // Laedt die Tageskurse fuer einen Zeitraum ("1W", "1M", "6M", "1J").
        Task<Kursverlauf> KursverlaufLadenAsync(string ticker, string? zeitraum);

        // order: "desc" = neueste zuerst, "asc" = aelteste zuerst.
        Task<MassiveNewsAntwort?> NewsLadenAsync(int limit = 10, string order = "desc");
    }
}
