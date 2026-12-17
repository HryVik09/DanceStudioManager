using Xunit;
using DanceStudioManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Services;
using Microsoft.EntityFrameworkCore;

namespace DanceStudioManager.Tests
{
    public class ObecnoscTests
    {
        [Fact]
        public void Obecnosc_PowinnaMiecPoprawneDane()
        {
            // Arrange
            Obecnosc obecnosc = new Obecnosc
            {
                TancerzId = 1,
                ZajeciaId = 2,
                Data = new DateTime(2026, 12, 10),
                CzyObecny = true
            };

            // Assert
            Assert.Equal(1, obecnosc.TancerzId);
            Assert.Equal(2, obecnosc.ZajeciaId);
            Assert.Equal(new DateTime(2026, 12, 10), obecnosc.Data);
            Assert.True(obecnosc.CzyObecny);
        }
        private AppDbContext UtworzBaze()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void ZapiszObecnosci_PoprawneDane_ZapisujeObecnosc()
        {
            using var db = UtworzBaze();
            var service = new ObecnosciService(db);

            var lista = new List<Obecnosc>
    {
        new Obecnosc
        {
            TancerzId = 1,
            CzyObecny = true
        }
    };

            bool wynik = service.ZapiszObecnosci(
                lista, 2, new DateTime(2026, 12, 17));

            Assert.True(wynik);
            Assert.Single(db.Obecnosci);
            Assert.True(db.Obecnosci.First().CzyObecny);
        }

        [Fact]
        public void ZapiszObecnosci_IstniejacaObecnosc_AktualizujeStatus()
        {
            using var db = UtworzBaze();

            db.Obecnosci.Add(new Obecnosc
            {
                TancerzId = 1,
                ZajeciaId = 2,
                Data = new DateTime(2026, 12, 17),
                CzyObecny = false
            });

            db.SaveChanges();

            var service = new ObecnosciService(db);

            var lista = new List<Obecnosc>
    {
        new Obecnosc
        {
            TancerzId = 1,
            CzyObecny = true
        }
    };

            bool wynik = service.ZapiszObecnosci(
                lista, 2, new DateTime(2026, 12, 17));

            Assert.True(wynik);
            Assert.Single(db.Obecnosci);
            Assert.True(db.Obecnosci.First().CzyObecny);
        }

        [Fact]
        public void ZapiszObecnosci_NieprawidloweIdTancerza_NieZapisuje()
        {
            using var db = UtworzBaze();
            var service = new ObecnosciService(db);

            var lista = new List<Obecnosc>
    {
        new Obecnosc
        {
            TancerzId = 0,
            CzyObecny = true
        }
    };

            bool wynik = service.ZapiszObecnosci(
                lista, 2, DateTime.Today);

            Assert.False(wynik);
            Assert.Empty(db.Obecnosci);
        }

        [Fact]
        public void EdytujObecnosc_IstniejacaObecnosc_ZmieniaStatus()
        {
            using var db = UtworzBaze();

            var obecnosc = new Obecnosc
            {
                TancerzId = 1,
                ZajeciaId = 2,
                Data = DateTime.Today,
                CzyObecny = false
            };

            db.Obecnosci.Add(obecnosc);
            db.SaveChanges();

            var service = new ObecnosciService(db);

            bool wynik = service.EdytujObecnosc(obecnosc.Id, true);

            Assert.True(wynik);
            Assert.True(obecnosc.CzyObecny);
        }

        [Fact]
        public void EdytujObecnosc_NieistniejaceId_ZwracaFalse()
        {
            using var db = UtworzBaze();
            var service = new ObecnosciService(db);

            bool wynik = service.EdytujObecnosc(999, true);

            Assert.False(wynik);
            Assert.Empty(db.Obecnosci);
        }
    }
}