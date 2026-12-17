using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Models;

namespace DanceStudioManager.Services
{
    public class PlatnosciService
    {
        private readonly AppDbContext _db;

        public PlatnosciService(AppDbContext db)
        {
            _db = db;
        }

        public bool DodajPlatnosc(int tancerzId, string miesiac, decimal kwota, bool czyOplacono)
        {
            if (tancerzId <= 0 ||
                string.IsNullOrWhiteSpace(miesiac) ||
                kwota <= 0)
            {
                return false;
            }

            var platnosc = new Platnosc
            {
                TancerzId = tancerzId,
                Miesiac = miesiac.Trim(),
                Kwota = kwota,
                CzyOplacono = czyOplacono
            };

            _db.Platnosci.Add(platnosc);
            _db.SaveChanges();

            return true;
        }

        public bool EdytujPlatnosc(int platnoscId, int tancerzId, string miesiac, decimal kwota, bool czyOplacono)
        {
            if (platnoscId <= 0 ||
                tancerzId <= 0 ||
                string.IsNullOrWhiteSpace(miesiac) ||
                kwota <= 0)
            {
                return false;
            }

            var platnosc = _db.Platnosci.Find(platnoscId);

            if (platnosc == null)
                return false;

            platnosc.TancerzId = tancerzId;
            platnosc.Miesiac = miesiac.Trim();
            platnosc.Kwota = kwota;
            platnosc.CzyOplacono = czyOplacono;

            _db.SaveChanges();

            return true;
        }
    }
}
