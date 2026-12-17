using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class TemperatureRegleTests
{
    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    [InlineData(30, false)]
    [InlineData(31, true)]
    public void En_alerte_hors_de_l_intervalle_de_confort(double valeur, bool attendu)
    {
        var capteur = new CapteurTemperature("T-01", "fenêtre", 5, 30);
        capteur.Enregistrer(valeur, new DateTime(2026, 12, 17, 8, 0, 0));

        capteur.EstEnAlerte().Should().Be(attendu);
    }
}
