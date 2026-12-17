using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class HistoriqueTests
{
    [Fact]
    public void Un_historique_neuf_est_vide()
    {
        var historique = new Historique<int>();

        historique.Nombre.Should().Be(0);
    }

    [Fact]
    public void Le_dernier_est_le_dernier_ajoute()
    {
        var historique = new Historique<int>();
        historique.Ajouter(3);
        historique.Ajouter(5);

        historique.Nombre.Should().Be(2);
        historique.Dernier().Should().Be(5);
    }

    [Fact]
    public void La_meme_classe_range_des_textes()
    {
        var historique = new Historique<string>();
        historique.Ajouter("allumé");
        historique.Ajouter("éteint");

        historique.Tous().Should().Equal("allumé", "éteint");
    }

    [Fact]
    public void La_meme_classe_range_des_releves()
    {
        var historique = new Historique<Releve>();
        historique.Ajouter(new Releve(21, new DateTime(2026, 12, 17, 8, 0, 0)));

        historique.Dernier().Valeur.Should().Be(21);
    }

    [Fact]
    public void Le_dernier_d_un_historique_vide_est_refuse()
    {
        var historique = new Historique<string>();

        Action dernier = () => historique.Dernier();

        dernier.Should().Throw<InvalidOperationException>();
    }
}
