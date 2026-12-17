using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class EntiteTests
{
    [Fact]
    public void Un_capteur_est_une_entite_identifiee()
    {
        IEntite entite = new Capteur("t-01", "fenêtre", "°C", -40, 85, 30);

        entite.Id.Should().Be("T-01");
    }
}
