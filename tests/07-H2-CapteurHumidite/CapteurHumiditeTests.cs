using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class CapteurHumiditeTests
{
    [Fact]
    public void Un_capteur_d_humidite_a_un_decalage_d_etalonnage()
    {
        var capteur = new CapteurHumidite("H-01", "plafond", 3);

        capteur.Unite.Should().Be("%");
        capteur.Decalage.Should().Be(3);
    }

    [Theory]
    [InlineData(-11)]
    [InlineData(11)]
    public void Un_decalage_au_dela_de_10_est_refuse(double decalage)
    {
        Action creer = () => new CapteurHumidite("H-01", "plafond", decalage);

        creer.Should().Throw<ArgumentOutOfRangeException>();
    }
}
