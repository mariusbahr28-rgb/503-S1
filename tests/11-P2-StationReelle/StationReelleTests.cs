using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class StationReelleTests
{
    [Fact]
    public void La_station_applique_la_regle_de_chaque_capteur()
    {
        var huit = new DateTime(2026, 12, 17, 8, 0, 0);
        var temperature = new CapteurTemperature("T-01", "fenêtre", 5, 30);
        var humidite = new CapteurHumidite("H-01", "plafond", 3);
        var co2 = new CapteurCO2("C-01", "fond de la salle", 3);
        temperature.Enregistrer(3, huit);           // trop froid : alerte
        humidite.Enregistrer(78, huit);             // 78 + 3 = 81 : alerte
        co2.Enregistrer(600, huit);
        co2.Enregistrer(600, huit.AddHours(1));
        co2.Enregistrer(1500, huit.AddHours(2));    // moyenne 900 : non
        var station = new Station();
        station.Ajouter(temperature);
        station.Ajouter(humidite);
        station.Ajouter(co2);

        station.CapteursEnAlerte().Should().Equal(temperature, humidite);
    }
}
