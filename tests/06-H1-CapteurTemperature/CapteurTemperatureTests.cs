using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class CapteurTemperatureTests
{
    [Fact]
    public void Un_capteur_de_temperature_herite_et_ajoute_un_seuil_bas()
    {
        var capteur = new CapteurTemperature("T-01", "fenêtre", 5, 30);

        capteur.Enregistrer(19.5, new DateTime(2026, 12, 17, 8, 0, 0));

        capteur.Releves.Should().HaveCount(1);   // hérité de Capteur
        capteur.SeuilBas.Should().Be(5);         // ajouté par la fille
    }

    [Fact]
    public void Un_seuil_bas_au_dessus_du_seuil_est_refuse()
    {
        Action creer = () => new CapteurTemperature("T-01", "fenêtre", 30, 5);

        creer.Should().Throw<ArgumentException>();
    }
}
