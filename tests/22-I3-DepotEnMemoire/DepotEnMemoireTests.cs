using AwesomeAssertions;
using Capteurs.Infrastructure;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class DepotEnMemoireTests
{
    [Fact]
    public void Un_capteur_ajoute_se_retrouve_par_son_identifiant()
    {
        var depot = new DepotEnMemoire<Capteur>();
        var capteur = new CapteurCO2("C-01", "fond de la salle");

        depot.Ajouter(capteur);

        depot.TrouverParId("c-01").Should().BeSameAs(capteur);
    }

    [Fact]
    public void Un_identifiant_inconnu_renvoie_null()
    {
        new DepotEnMemoire<Capteur>().TrouverParId("X-99").Should().BeNull();
    }

    [Fact]
    public void Un_doublon_est_refuse()
    {
        var depot = new DepotEnMemoire<Capteur>();
        depot.Ajouter(new CapteurCO2("C-01", "fond de la salle"));

        Action doublon = () => depot.Ajouter(new CapteurTemperature("c-01", "fenêtre"));

        doublon.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Tous_respecte_l_ordre_d_ajout()
    {
        var depot = new DepotEnMemoire<Capteur>();
        var t01 = new CapteurTemperature("T-01", "fenêtre");
        var c01 = new CapteurCO2("C-01", "fond de la salle");
        depot.Ajouter(t01);
        depot.Ajouter(c01);

        depot.Tous().Should().Equal(t01, c01);
    }
}
