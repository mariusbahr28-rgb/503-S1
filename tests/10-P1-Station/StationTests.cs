using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class StationTests
{
    [Fact]
    public void Une_station_vide_n_a_aucun_capteur_en_alerte()
    {
        var station = new Station();

        station.CapteursEnAlerte().Should().BeEmpty();
    }

    [Fact]
    public void La_station_signale_seulement_les_capteurs_en_alerte()
    {
        var chaud = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);
        var normal = new Capteur("T-02", "porte", "°C", -40, 85, 30);
        chaud.Enregistrer(31, new DateTime(2026, 12, 17, 8, 0, 0));
        normal.Enregistrer(20, new DateTime(2026, 12, 17, 8, 0, 0));
        var station = new Station();
        station.Ajouter(chaud);
        station.Ajouter(normal);

        station.CapteursEnAlerte().Should().Equal(chaud);
    }
}
