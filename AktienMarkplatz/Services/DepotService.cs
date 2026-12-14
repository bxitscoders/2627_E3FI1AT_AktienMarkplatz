using System;
using System.Threading.Tasks;
using AktienMarkplatz.Classes;
using AktienMarkplatz.Data;
using Microsoft.EntityFrameworkCore;

namespace AktienMarkplatz.Services
{
    // Datenbank-Umsetzung von IDepotService.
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

        public Task<bool> KaufenAsync(string userId, Aktie aktie, int anzahl)
        {
            // TODO: Kauf umsetzen (Konto belasten, Position im Depot anlegen/erhoehen, Kauftransaktion speichern).
            throw new NotImplementedException();
        }

        public Task<bool> VerkaufenAsync(string userId, Aktie aktie, int anzahl)
        {
            // TODO: Verkauf umsetzen (Position verringern, Erloes aufs Konto, Verkaufstransaktion speichern).
            throw new NotImplementedException();
        }
    }
}
