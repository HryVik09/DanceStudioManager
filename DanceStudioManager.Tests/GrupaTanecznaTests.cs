using Xunit;
using DanceStudioManager.Models;

namespace DanceStudioManager.Tests
{
    public class GrupaTanecznaTests
    {
        [Fact]
        public void Grupa_PowinnaMiecPoprawneDane()
        {
            // Arrange
            GrupaTanczna grupa = new GrupaTanczna
            {
                Nazwa = "Hip-Hop",
                Poziom = "Średniozaawansowany"
            };

            // Assert
            Assert.Equal("Hip-Hop", grupa.Nazwa);
            Assert.Equal("Średniozaawansowany", grupa.Poziom);
        }
    }
}