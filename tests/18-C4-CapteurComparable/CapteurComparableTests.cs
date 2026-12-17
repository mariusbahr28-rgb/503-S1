using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class CapteurComparableTests
{
    private static readonly DateTime Huit = new DateTime(2026, 12, 17, 8, 0, 0);

    [Fact]
    public void Le_plus_petit_capteur_est_celui_qui_a_le_moins_de_releves()
    {
        Capteur t01 = new CapteurTemperature("T-01", "fenêtre", 5, 30);
        Capteur c01 = new CapteurCO2("C-01", "fond", 3);
        t01.Enregistrer(21, Huit);
        t01.Enregistrer(22, Huit.AddHours(1));
        c01.Enregistrer(800, Huit);

        Outils.Minimum(t01, c01).Should().BeSameAs(c01);
    }

    [Fact]
    public void Une_liste_de_capteurs_sait_se_trier()
    {
        Capteur t01 = new CapteurTemperature("T-01", "fenêtre", 5, 30);
        Capteur c01 = new CapteurCO2("C-01", "fond", 3);
        t01.Enregistrer(21, Huit);
        var capteurs = new List<Capteur>();
        capteurs.Add(t01);
        capteurs.Add(c01);

        capteurs.Sort();

        capteurs.Should().Equal(c01, t01);
    }
}
