using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class CapteurCO2Tests
{
    [Fact]
    public void Un_capteur_de_CO2_a_une_fenetre_de_releves()
    {
        var capteur = new CapteurCO2("C-01", "fond de la salle", 3);

        capteur.Unite.Should().Be("ppm");
        capteur.TailleFenetre.Should().Be(3);
    }

    [Fact]
    public void Une_fenetre_sans_releve_est_refusee()
    {
        Action creer = () => new CapteurCO2("C-01", "fond de la salle", 0);

        creer.Should().Throw<ArgumentOutOfRangeException>();
    }
}
