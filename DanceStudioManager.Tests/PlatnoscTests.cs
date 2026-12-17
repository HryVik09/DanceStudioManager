using Xunit;
using DanceStudioManager.Models;
using System;
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Services;
using Microsoft.EntityFrameworkCore;

namespace DanceStudioManager.Tests
{
    public class PlatnoscTests
    {
        [Fact]
        public void Platnosc_PowinnaMiecPoprawneDane()
        {
            // Arrange
            Platnosc platnosc = new Platnosc
            {
                Miesiac = "Grudzień",
                Kwota = 150,
                CzyOplacono = true
            };

            // Assert
            Assert.Equal("Grudzień", platnosc.Miesiac);
            Assert.Equal(150, platnosc.Kwota);
            Assert.True(platnosc.CzyOplacono);
        }

        private AppDbContext UtworzBaze()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void DodajPlatnosc_PoprawneDane_ZapisujePlatnosc()
        {
            using var db = UtworzBaze();
            var service = new PlatnosciService(db);

            bool wynik = service.DodajPlatnosc(1, "Grudzień", 150, true);

            Assert.True(wynik);
            Assert.Single(db.Platnosci);
            Assert.Equal(150, db.Platnosci.First().Kwota);
            Assert.True(db.Platnosci.First().CzyOplacono);
        }

        [Fact]
        public void DodajPlatnosc_NieprawidlowaKwota_NieZapisujePlatnosci()
        {
            using var db = UtworzBaze();
            var service = new PlatnosciService(db);

            bool wynik = service.DodajPlatnosc(1, "Grudzień", 0, false);

            Assert.False(wynik);
            Assert.Empty(db.Platnosci);
        }

        [Fact]
        public void EdytujPlatnosc_IstniejacaPlatnosc_AktualizujeDane()
        {
            using var db = UtworzBaze();

            var platnosc = new Platnosc
            {
                TancerzId = 1,
                Miesiac = "Listopad",
                Kwota = 100,
                CzyOplacono = false
            };

            db.Platnosci.Add(platnosc);
            db.SaveChanges();

            var service = new PlatnosciService(db);

            bool wynik = service.EdytujPlatnosc(
                platnosc.Id, 2, "Grudzień", 150, true);

            Assert.True(wynik);
            Assert.Equal(2, platnosc.TancerzId);
            Assert.Equal("Grudzień", platnosc.Miesiac);
            Assert.Equal(150, platnosc.Kwota);
            Assert.True(platnosc.CzyOplacono);
        }
    }
   
}
