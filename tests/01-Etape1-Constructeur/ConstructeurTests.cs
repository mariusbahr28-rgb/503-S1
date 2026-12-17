using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class ConstructeurTests
{
    [Fact]
    public void L_identifiant_est_range_en_majuscules_sans_espaces()
    {
        var capteur = new Capteur("  t-01 ", "fenêtre", "°C", -40, 85, 30);

        capteur.Id.Should().Be("T-01");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Un_capteur_sans_identifiant_est_refuse(string id)
    {
        Action creer = () => new Capteur(id, "fenêtre", "°C", -40, 85, 30);

        creer.Should().Throw<ArgumentException>();
    }
}
