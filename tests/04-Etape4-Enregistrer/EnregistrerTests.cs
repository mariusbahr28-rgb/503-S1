using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class EnregistrerTests
{
    [Fact]
    public void Enregistrer_ajoute_un_releve_qui_devient_le_dernier()
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);
        var huit = new DateTime(2026, 12, 17, 8, 0, 0);

        capteur.Enregistrer(19.5, huit);
        capteur.Enregistrer(21.0, huit.AddHours(1));

        capteur.Releves.Should().HaveCount(2);
        capteur.Releves[1].Valeur.Should().Be(21.0);
        capteur.DernierReleve.Should().BeSameAs(capteur.Releves[1]);
    }

    [Theory]
    [InlineData(-41)]
    [InlineData(86)]
    public void Une_valeur_hors_plage_est_refusee_sans_trace(double valeur)
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);
        var huit = new DateTime(2026, 12, 17, 8, 0, 0);

        Action enregistrer = () => capteur.Enregistrer(valeur, huit);

        enregistrer.Should().Throw<ArgumentOutOfRangeException>();
        capteur.Releves.Should().BeEmpty();
    }
}
