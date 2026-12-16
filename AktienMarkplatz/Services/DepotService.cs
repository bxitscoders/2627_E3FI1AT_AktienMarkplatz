using System.Threading.Tasks;
using AktienMarkplatz.Classes;
using AktienMarkplatz.Data;
using Microsoft.EntityFrameworkCore;

namespace AktienMarkplatz.Services
{
    // Datenbank-Umsetzung von IDepotService. Laedt und speichert nur,
    // die Kauf-/Verkaufslogik steckt in der Klasse Depot.
    public class DepotService : IDepotService
    {
        private readonly ApplicationDbContext _db;

        public DepotService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Verrechnungskonto> KontoLadenAsync(string userId)
        {
            Verrechnungskonto? konto = await _db.Verrechnungskonten.FirstOrDefaultAsync(k => k.UserId == userId);
            if (konto == null)
            {
                konto = new Verrechnungskonto { UserId = userId };
                await KontoSpeichernAsync(konto);
            }
            return konto;
        }

        // Neue Konten (Id 0) werden dabei angelegt.
        public async Task KontoSpeichernAsync(Verrechnungskonto konto)
        {
            if (konto.Id == 0)
            {
                _db.Verrechnungskonten.Add(konto);
            }
            await _db.SaveChangesAsync();
        }

        public async Task<Depot> DepotLadenAsync(string userId)
        {
            List<Position> positionen = await _db.Positionen
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Symbol)
                .ToListAsync();

            return new Depot(userId, positionen);
        }

        public async Task<bool> KaufenAsync(string userId, Aktie aktie, int anzahl)
        {
            Verrechnungskonto konto = await KontoLadenAsync(userId);
            Depot depot = await DepotLadenAsync(userId);

            Kauftransaktion? kauf = depot.Kaufen(konto, aktie, anzahl);
            if (kauf == null)
            {
                return false;
            }

            // Neue Position (Id 0) in die Datenbank aufnehmen, bestehende sind schon bekannt.
            Position position = depot.PositionSuchen(aktie.Symbol)!;
            if (position.Id == 0)
            {
                _db.Positionen.Add(position);
            }
            _db.Transaktionen.Add(kauf);

            // Ein SaveChanges = Konto, Position und Transaktion werden zusammen gespeichert.
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerkaufenAsync(string userId, Aktie aktie, int anzahl)
        {
            Verrechnungskonto konto = await KontoLadenAsync(userId);
            Depot depot = await DepotLadenAsync(userId);
            Position? position = depot.PositionSuchen(aktie.Symbol);

            Verkaufstransaktion? verkauf = depot.Verkaufen(konto, aktie, anzahl);
            if (verkauf == null)
            {
                return false;
            }

            // Alles verkauft: Position auch aus der Datenbank loeschen.
            if (position!.IstLeer())
            {
                _db.Positionen.Remove(position);
            }
            _db.Transaktionen.Add(verkauf);

            await _db.SaveChangesAsync();
            return true;
        }
    }
}
