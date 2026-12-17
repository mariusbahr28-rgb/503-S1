using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class MinimumGeneriqueTests
{
    [Fact]
    public void Le_meme_Minimum_marche_pour_les_entiers()
    {
        Outils.Minimum(10, 1).Should().Be(1);
    }

    [Fact]
    public void Le_meme_Minimum_marche_pour_les_textes()
    {
        Outils.Minimum("Yamal", "Pedri").Should().Be("Pedri");
    }

    [Fact]
    public void Le_meme_Minimum_marche_pour_les_dates()
    {
        var noel = new DateTime(2026, 12, 25);
        var cours = new DateTime(2026, 12, 17);

        Outils.Minimum(noel, cours).Should().Be(cours);
    }
}
