using AwesomeAssertions;
using Capteurs.Application;
using Capteurs.Infrastructure;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class ServiceDeSupervisionTests
{
    private static readonly DateTime Huit = new DateTime(2026, 12, 17, 8, 0, 0);

    [Fact]
    public void Les_alertes_decrivent_les_capteurs_en_alerte()
    {
        // On remplit le dépôt À LA MAIN : le test choisit ses données.
        var depot = new DepotEnMemoire<Capteur>();
        var t01 = new CapteurTemperature("T-01", "fenêtre");
        var c01 = new CapteurCO2("C-01", "fond");
        t01.Enregistrer(21, Huit);
        c01.Enregistrer(1250, Huit);
        depot.Ajouter(t01);
        depot.Ajouter(c01);
        var service = new ServiceDeSupervision(depot);

        service.Alertes().Should().Equal("C-01 (fond) : 1250 ppm");
    }

    [Fact]
    public void Installer_range_le_capteur_dans_le_depot()
    {
        var depot = new DepotEnMemoire<Capteur>();
        var service = new ServiceDeSupervision(depot);
        var c01 = new CapteurCO2("C-01", "fond");

        service.Installer(c01);

        depot.TrouverParId("C-01").Should().BeSameAs(c01);
    }

    [Fact]
    public void Relever_enregistre_dans_le_bon_capteur()
    {
        var depot = new DepotEnMemoire<Capteur>();
        var t01 = new CapteurTemperature("T-01", "fenêtre");
        depot.Ajouter(t01);
        var service = new ServiceDeSupervision(depot);

        service.Relever("T-01", 3, Huit);

        t01.Releves.Count.Should().Be(1);
        t01.EstEnAlerte().Should().BeTrue();
    }

    [Fact]
    public void Un_capteur_inconnu_est_signale()
    {
        var service = new ServiceDeSupervision(new DepotEnMemoire<Capteur>());

        Action relever = () => service.Relever("X-99", 10, Huit);

        relever.Should().Throw<InvalidOperationException>();
    }
}
