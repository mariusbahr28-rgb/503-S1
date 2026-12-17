using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class MinimumComparableTests
{
    [Fact]
    public void Avec_IComparable_il_faut_caster_le_resultat()
    {
        int minimum = (int)Outils.MinimumComparable(10, 1);

        minimum.Should().Be(1);
    }

    [Fact]
    public void Comparer_un_int_a_un_texte_plante_a_l_execution()
    {
        Action comparer = () => Outils.MinimumComparable(10, "Pedri");

        comparer.Should().Throw<ArgumentException>();
    }
}
