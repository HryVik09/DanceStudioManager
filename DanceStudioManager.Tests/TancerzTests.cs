using Xunit;
using DanceStudioManager.Models;

namespace DanceStudioManager.Tests
{
    public class TancerzTests
    {
        [Fact]
        public void Tancerz_PowinienMiecPoprawneDane()
        {
            // Arrange
            Tancerz tancerz = new Tancerz
            {
                Imie = "Anna",
                Nazwisko = "Kowalska",
                Telefon = "123456789"
            };

            // Assert
            Assert.Equal("Anna", tancerz.Imie);
            Assert.Equal("Kowalska", tancerz.Nazwisko);
            Assert.Equal("123456789", tancerz.Telefon);
        }
    }
}
