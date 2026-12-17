
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Models;

namespace DanceStudioManager.Services
{
    public class ZajeciaService
    {
        private readonly AppDbContext _db;

        public ZajeciaService(AppDbContext db)
        {
            _db = db;
        }

        public bool DodajZajecie(int grupaId, string dzien, TimeSpan godzina, string? sala)
        {
            if (grupaId <= 0 || string.IsNullOrWhiteSpace(dzien))
                return false;

            var zajecie = new Zajecie
            {
                GrupaTanecznaId = grupaId,
                DzienTygodnia = dzien.Trim(),
                Godzina = godzina,
                Sala = string.IsNullOrWhiteSpace(sala) ? null : sala.Trim()
            };

            _db.Zajecia.Add(zajecie);
            _db.SaveChanges();

            return true;
        }

        public bool EdytujZajecie(int id, int grupaId, string dzien, TimeSpan godzina, string? sala)
        {
            if (id <= 0 || grupaId <= 0 || string.IsNullOrWhiteSpace(dzien))
                return false;

            var zajecie = _db.Zajecia.Find(id);

            if (zajecie == null)
                return false;

            zajecie.GrupaTanecznaId = grupaId;
            zajecie.DzienTygodnia = dzien.Trim();
            zajecie.Godzina = godzina;
            zajecie.Sala = string.IsNullOrWhiteSpace(sala) ? null : sala.Trim();

            _db.SaveChanges();

            return true;
        }

        public bool UsunZajecie(int id)
        {
            if (id <= 0)
                return false;

            var zajecie = _db.Zajecia.Find(id);

            if (zajecie == null)
                return false;

            _db.Zajecia.Remove(zajecie);
            _db.SaveChanges();

            return true;
        }
    }
}
