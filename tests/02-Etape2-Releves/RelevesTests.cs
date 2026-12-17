using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class RelevesTests
{
    [Fact]
    public void Un_nouveau_capteur_n_a_aucun_releve()
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);

        capteur.Releves.Should().BeEmpty();
    }

    [Fact]
    public void La_liste_des_releves_ne_peut_pas_etre_modifiee_de_l_exterieur()
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);

        (capteur.Releves is List<Releve>).Should().BeFalse();
    }
}
