using AwesomeAssertions;
using Capteurs.Domaine;

namespace Capteurs.Domaine.Tests;

public class DernierReleveTests
{
    [Fact]
    public void Sans_releve_il_n_y_a_pas_de_dernier_releve()
    {
        var capteur = new Capteur("T-01", "fenêtre", "°C", -40, 85, 30);

        capteur.DernierReleve.Should().BeNull();
    }

    // Le cas « plusieurs relevés » ne peut pas encore se tester :
    // il faut d'abord savoir en ajouter. Il viendra avec Enregistrer.
}
