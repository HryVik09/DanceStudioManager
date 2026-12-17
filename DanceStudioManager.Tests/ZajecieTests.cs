using Xunit;
using DanceStudioManager.Models;

namespace DanceStudioManager.Tests
{
    public class ZajecieTests
    {
        [Fact]
        public void Zajecie_PowinnoMiecPoprawneDane()
        {
            // Arrange
            Zajecie zajecie = new Zajecie
            {
                GrupaTanecznaId = 1,
                DzienTygodnia = "Poniedziałek",
                Godzina = new TimeSpan(18, 30, 0),
                Sala = "Sala 1"
            };

            // Assert
            Assert.Equal(1, zajecie.GrupaTanecznaId);
            Assert.Equal("Poniedziałek", zajecie.DzienTygodnia);
            Assert.Equal(new TimeSpan(18, 30, 0), zajecie.Godzina);
            Assert.Equal("Sala 1", zajecie.Sala);
        }
    }
}
