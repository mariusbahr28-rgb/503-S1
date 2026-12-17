using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class ConstructeursParDefautTests
{
    [Fact]
    public void Un_capteur_de_temperature_a_des_seuils_par_defaut()
    {
        var capteur = new CapteurTemperature("T-01", "fenêtre");

        capteur.SeuilBas.Should().Be(5);
        capteur.Seuil.Should().Be(30);
    }

    [Fact]
    public void Un_capteur_d_humidite_n_a_pas_de_decalage_par_defaut()
    {
        new CapteurHumidite("H-01", "plafond").Decalage.Should().Be(0);
    }

    [Fact]
    public void Un_capteur_de_CO2_a_une_fenetre_de_3_releves_par_defaut()
    {
        new CapteurCO2("C-01", "fond de la salle").TailleFenetre.Should().Be(3);
    }
}
