using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class HumiditeRegleTests
{
    [Theory]
    [InlineData(77, false)]
    [InlineData(78, true)]
    public void Le_decalage_deplace_la_frontiere_de_l_alerte(double valeur, bool attendu)
    {
        var capteur = new CapteurHumidite("H-01", "plafond", 3);
        capteur.Enregistrer(valeur, new DateTime(2026, 12, 17, 8, 0, 0));

        capteur.EstEnAlerte().Should().Be(attendu);
    }
}
