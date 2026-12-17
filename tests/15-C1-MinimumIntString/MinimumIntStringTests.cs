using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class MinimumIntStringTests
{
    [Fact]
    public void MinimumInt_renvoie_le_plus_petit_des_deux()
    {
        Outils.MinimumInt(10, 1).Should().Be(1);
    }

    [Fact]
    public void MinimumString_renvoie_le_premier_dans_l_ordre_alphabetique()
    {
        Outils.MinimumString("Yamal", "Pedri").Should().Be("Pedri");
    }
}
