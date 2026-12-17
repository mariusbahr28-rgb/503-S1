using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class ReglesPropresTests
{
    [Fact]
    public void Trop_froid_est_aussi_une_alerte()
    {
        var capteur = new CapteurTemperature("T-01", "fenêtre", 5, 30);

        capteur.Enregistrer(3, new DateTime(2026, 12, 17, 8, 0, 0));

        capteur.EstEnAlerte().Should().BeTrue();
    }

    [Fact]
    public void Le_decalage_est_applique_avant_de_comparer()
    {
        var capteur = new CapteurHumidite("H-01", "plafond", 3);

        capteur.Enregistrer(78, new DateTime(2026, 12, 17, 8, 0, 0));   // corrigé : 81

        capteur.EstEnAlerte().Should().BeTrue();
    }

    [Fact]
    public void Un_pic_isole_de_CO2_n_est_pas_une_alerte()
    {
        var capteur = new CapteurCO2("C-01", "fond de la salle", 3);
        var huit = new DateTime(2026, 12, 17, 8, 0, 0);

        capteur.Enregistrer(600, huit);
        capteur.Enregistrer(600, huit.AddHours(1));
        capteur.Enregistrer(1500, huit.AddHours(2));   // moyenne : 900

        capteur.EstEnAlerte().Should().BeFalse();
    }
}
