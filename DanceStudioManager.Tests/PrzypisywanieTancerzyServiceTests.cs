using System;
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using DanceStudioManager.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanceStudioManager.Tests
{
    public class PrzypisywanieTancerzyServiceTests
    {
        private AppDbContext UtworzBaze()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void PrzypiszTancerza_PoprawneDane_ZapisujePrzypisanie()
        {
            using var db = UtworzBaze();
            var service = new PrzypisywanieTancerzyService(db);

            bool wynik = service.PrzypiszTancerza(1, 2);

            Assert.True(wynik);
            Assert.Single(db.ZapisyDoGrup);
            Assert.Equal(1, db.ZapisyDoGrup.First().TancerzId);
            Assert.Equal(2, db.ZapisyDoGrup.First().GrupaTanecznaId);
            Assert.Equal(DateTime.Today, db.ZapisyDoGrup.First().DataZapisu);
        }

        [Fact]
        public void PrzypiszTancerza_Duplikat_NieZapisujePonownie()
        {
            using var db = UtworzBaze();

            db.ZapisyDoGrup.Add(new ZapisDoGrupy
            {
                TancerzId = 1,
                GrupaTanecznaId = 2,
                DataZapisu = DateTime.Today
            });

            db.SaveChanges();

            var service = new PrzypisywanieTancerzyService(db);

            bool wynik = service.PrzypiszTancerza(1, 2);

            Assert.False(wynik);
            Assert.Single(db.ZapisyDoGrup);
        }

        [Fact]
        public void PrzypiszTancerza_NieprawidloweId_NieZapisuje()
        {
            using var db = UtworzBaze();
            var service = new PrzypisywanieTancerzyService(db);

            bool wynik = service.PrzypiszTancerza(0, 2);

            Assert.False(wynik);
            Assert.Empty(db.ZapisyDoGrup);
        }

        [Fact]

        public void PrzypiszTancerza_RozneGrupy_PozwalaNaPrzypisanie()
        {
            using var db = UtworzBaze();
            var service = new PrzypisywanieTancerzyService(db);

            bool pierwszePrzypisanie = service.PrzypiszTancerza(1, 2);
            bool drugiePrzypisanie = service.PrzypiszTancerza(1, 3);

            Assert.True(pierwszePrzypisanie);
            Assert.True(drugiePrzypisanie);
            Assert.Equal(2, db.ZapisyDoGrup.Count());
        }
    }
}