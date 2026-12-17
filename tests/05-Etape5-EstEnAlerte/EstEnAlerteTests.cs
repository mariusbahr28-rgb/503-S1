using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class EstEnAlerteTests
{
    [Theory]
    [InlineData(30, false)]
    [InlineData(31, true)]
    public void En_alerte_au_dessus_du_seuil(double valeur, bool attendu)
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);
        capteur.Enregistrer(valeur, new DateTime(2026, 12, 17, 8, 0, 0));

        capteur.EstEnAlerte().Should().Be(attendu);
    }

    [Fact]
    public void Sans_releve_un_capteur_n_est_pas_en_alerte()
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);

        capteur.EstEnAlerte().Should().BeFalse();
    }
}
