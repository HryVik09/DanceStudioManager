
using System;
using System.Linq;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using DanceStudioManager.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanceStudioManager.Tests
{
    public class ZajeciaServiceTests
    {
        private AppDbContext UtworzBaze()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void DodajZajecie_PoprawneDane_ZapisujeZajecie()
        {
            using var db = UtworzBaze();
            var service = new ZajeciaService(db);

            bool wynik = service.DodajZajecie(
                1, "Poniedziałek", new TimeSpan(18, 30, 0), "Sala 1");

            Assert.True(wynik);
            Assert.Single(db.Zajecia);
        }

        [Fact]
        public void DodajZajecie_NieprawidloweDane_NieZapisujeZajecia()
        {
            using var db = UtworzBaze();
            var service = new ZajeciaService(db);

            bool wynik = service.DodajZajecie(
                0, "Poniedziałek", new TimeSpan(18, 30, 0), "Sala 1");

            Assert.False(wynik);
            Assert.Empty(db.Zajecia);
        }

        [Fact]
        public void EdytujZajecie_IstniejaceZajecie_AktualizujeDane()
        {
            using var db = UtworzBaze();

            var zajecie = new Zajecie
            {
                GrupaTanecznaId = 1,
                DzienTygodnia = "Poniedziałek",
                Godzina = new TimeSpan(18, 0, 0),
                Sala = "Sala 1"
            };

            db.Zajecia.Add(zajecie);
            db.SaveChanges();

            var service = new ZajeciaService(db);

            bool wynik = service.EdytujZajecie(
                zajecie.Id, 2, "Środa", new TimeSpan(19, 30, 0), "Sala 2");

            Assert.True(wynik);
            Assert.Equal(2, zajecie.GrupaTanecznaId);
            Assert.Equal("Środa", zajecie.DzienTygodnia);
            Assert.Equal(new TimeSpan(19, 30, 0), zajecie.Godzina);
            Assert.Equal("Sala 2", zajecie.Sala);
        }

        [Fact]
        public void UsunZajecie_IstniejaceZajecie_UsuwaZBazy()
        {
            using var db = UtworzBaze();

            var zajecie = new Zajecie
            {
                GrupaTanecznaId = 1,
                DzienTygodnia = "Poniedziałek",
                Godzina = new TimeSpan(18, 0, 0)
            };

            db.Zajecia.Add(zajecie);
            db.SaveChanges();

            var service = new ZajeciaService(db);

            bool wynik = service.UsunZajecie(zajecie.Id);

            Assert.True(wynik);
            Assert.Empty(db.Zajecia);
        }

        [Fact]
        public void EdytujZajecie_NieistniejaceZajecie_ZwracaFalse()
        {
            using var db = UtworzBaze();
            var service = new ZajeciaService(db);

            bool wynik = service.EdytujZajecie(
                999, 1, "Poniedziałek", new TimeSpan(18, 30, 0), "Sala 1");

            Assert.False(wynik);
        }
    }
}

