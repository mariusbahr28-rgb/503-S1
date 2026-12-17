using AwesomeAssertions;
using Capteurs.Application;
using Capteurs.Infrastructure;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class CapteurBruitTests
{
    [Theory]
    [InlineData(80, 14, false)]
    [InlineData(90, 14, true)]
    [InlineData(50, 23, false)]
    [InlineData(60, 23, true)]
    public void La_nuit_le_seuil_baisse(double valeur, int heure, bool attendu)
    {
        var capteur = new CapteurBruit("B-01", "couloir", 55);
        capteur.Enregistrer(valeur, new DateTime(2026, 12, 17, heure, 0, 0));

        capteur.EstEnAlerte().Should().Be(attendu);
    }

    [Fact]
    public void Un_seuil_de_nuit_au_dessus_du_seuil_est_refuse()
    {
        Action creer = () => new CapteurBruit("B-01", "couloir", 90);

        creer.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Un_capteur_de_bruit_s_ajoute_sans_modifier_la_station()
    {
        var bruit = new CapteurBruit("B-01", "couloir", 55);
        bruit.Enregistrer(60, new DateTime(2026, 12, 17, 23, 0, 0));
        var station = new Station();
        station.Ajouter(bruit);

        station.CapteursEnAlerte().Should().Equal(bruit);
    }

    [Fact]
    public void Un_capteur_de_bruit_s_installe_sans_modifier_le_service()
    {
        var service = new ServiceDeSupervision(new DepotEnMemoire<Capteur>());
        service.Installer(new CapteurBruit("B-01", "couloir", 55));

        service.Relever("B-01", 60, new DateTime(2026, 12, 17, 23, 0, 0));

        service.Alertes().Should().Equal("B-01 (couloir) : 60 dB");
    }
}
