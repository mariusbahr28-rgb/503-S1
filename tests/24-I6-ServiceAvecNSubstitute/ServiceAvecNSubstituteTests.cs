using AwesomeAssertions;
using NSubstitute;
using Capteurs.Application;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class ServiceAvecNSubstituteTests
{
    private static readonly DateTime Huit = new DateTime(2026, 12, 17, 8, 0, 0);

    [Fact]
    public void Les_alertes_viennent_de_ce_que_renvoie_le_depot()
    {
        // Un faux dépôt fabriqué par NSubstitute : aucune classe à écrire.
        IDepot<Capteur> depot = Substitute.For<IDepot<Capteur>>();
        var c01 = new CapteurCO2("C-01", "fond");
        c01.Enregistrer(1250, Huit);
        depot.Tous().Returns(new List<Capteur> { c01 });
        var service = new ServiceDeSupervision(depot);

        service.Alertes().Should().Equal("C-01 (fond) : 1250 ppm");
    }

    [Fact]
    public void Installer_demande_au_depot_d_ajouter_le_capteur()
    {
        IDepot<Capteur> depot = Substitute.For<IDepot<Capteur>>();
        var service = new ServiceDeSupervision(depot);
        var c01 = new CapteurCO2("C-01", "fond");

        service.Installer(c01);

        depot.Received(1).Ajouter(c01);
    }

    [Fact]
    public void Relever_cherche_le_capteur_dans_le_depot()
    {
        IDepot<Capteur> depot = Substitute.For<IDepot<Capteur>>();
        var t01 = new CapteurTemperature("T-01", "fenêtre");
        depot.TrouverParId("T-01").Returns(t01);
        var service = new ServiceDeSupervision(depot);

        service.Relever("T-01", 3, Huit);

        t01.Releves.Count.Should().Be(1);
    }

    [Fact]
    public void Un_capteur_inconnu_est_signale()
    {
        // Non configuré, le faux dépôt répond null : le capteur est inconnu.
        IDepot<Capteur> depot = Substitute.For<IDepot<Capteur>>();
        var service = new ServiceDeSupervision(depot);

        Action relever = () => service.Relever("X-99", 10, Huit);

        relever.Should().Throw<InvalidOperationException>();
    }
}
