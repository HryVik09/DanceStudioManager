using System;
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Models;

namespace DanceStudioManager.Services
{
    public class PrzypisywanieTancerzyService
    {
        private readonly AppDbContext _db;

        public PrzypisywanieTancerzyService(AppDbContext db)
        {
            _db = db;
        }

        public bool PrzypiszTancerza(int tancerzId, int grupaId)
        {
            if (tancerzId <= 0 || grupaId <= 0)
                return false;

            bool juzPrzypisany = _db.ZapisyDoGrup.Any(z =>
                z.TancerzId == tancerzId &&
                z.GrupaTanecznaId == grupaId);

            if (juzPrzypisany)
                return false;

            var zapis = new ZapisDoGrupy
            {
                TancerzId = tancerzId,
                GrupaTanecznaId = grupaId,
                DataZapisu = DateTime.Today
            };

            _db.ZapisyDoGrup.Add(zapis);
            _db.SaveChanges();

            return true;
        }
    }
}