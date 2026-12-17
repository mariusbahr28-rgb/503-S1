using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class CO2RegleTests
{
    [Fact]
    public void Une_moyenne_elevee_alerte_meme_si_le_dernier_releve_est_bas()
    {
        var capteur = new CapteurCO2("C-01", "fond de la salle", 3);
        var huit = new DateTime(2026, 12, 17, 8, 0, 0);

        capteur.Enregistrer(1500, huit);
        capteur.Enregistrer(1500, huit.AddHours(1));
        capteur.Enregistrer(600, huit.AddHours(2));    // moyenne : 1200

        capteur.EstEnAlerte().Should().BeTrue();
    }

    [Fact]
    public void Avec_un_seul_releve_la_moyenne_est_ce_releve()
    {
        var capteur = new CapteurCO2("C-01", "fond de la salle", 3);
        capteur.Enregistrer(1200, new DateTime(2026, 12, 17, 8, 0, 0));

        capteur.EstEnAlerte().Should().BeTrue();
    }
}
