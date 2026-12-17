using System;
using System.Collections.Generic;
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Models;

namespace DanceStudioManager.Services
{
    public class ObecnosciService
    {
        private readonly AppDbContext _db;

        public ObecnosciService(AppDbContext db)
        {
            _db = db;
        }

        public bool ZapiszObecnosci(
            IEnumerable<Obecnosc> lista,
            int zajecieId,
            DateTime data)
        {
            if (lista == null || zajecieId <= 0)
                return false;

            data = data.Date;

            foreach (var osoba in lista)
            {
                if (osoba.TancerzId <= 0)
                    return false;

                var istniejaca = _db.Obecnosci.FirstOrDefault(o =>
                    o.TancerzId == osoba.TancerzId &&
                    o.ZajeciaId == zajecieId &&
                    o.Data == data);

                if (istniejaca == null)
                {
                    _db.Obecnosci.Add(new Obecnosc
                    {
                        TancerzId = osoba.TancerzId,
                        ZajeciaId = zajecieId,
                        Data = data,
                        CzyObecny = osoba.CzyObecny
                    });
                }
                else
                {
                    istniejaca.CzyObecny = osoba.CzyObecny;
                }
            }

            _db.SaveChanges();
            return true;
        }

        public bool EdytujObecnosc(int obecnoscId, bool czyObecny)
        {
            if (obecnoscId <= 0)
                return false;

            var obecnosc = _db.Obecnosci
                .FirstOrDefault(o => o.Id == obecnoscId);

            if (obecnosc == null)
                return false;

            obecnosc.CzyObecny = czyObecny;

            _db.SaveChanges();
            return true;
        }
    }
}
