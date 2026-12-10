using AppForSEII.Web;
using AppForSEII.Web.API;

namespace AppForSEII.UT.InscripcionCompeticionStateContainer_test;

public class InscripcionCompeticionStateContainer_test
{
    // comprueba que al añadir competiciones se evitan duplicados y se actualizan el DTO del POST y el total
    [Fact]
    public void AddCompetition_PreventsDuplicatesAndUpdatesPostDataAndTotal()
    {
        // preparamos el carrito y contamos sus avisos de cambio
        var container = new InscripcionCompeticionStateContainer();
        var notificationCount = 0;
        container.OnChange += () => notificationCount++;
        var competition = new CompeticionParaInscribirseDTO { Id = 7, Price = 12.5 };

        // añadimos la competicion una vez e intentamos repetirla
        Assert.True(container.AddCompetition(competition));
        Assert.False(container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 7, Price = 20 }));

        // el carrito, el DTO del POST y el precio quedan sincronizados
        Assert.Single(container.SelectedCompetitions);
        Assert.Single(container.Inscripcion.CompeticionesInscritas);
        Assert.Equal(7, container.Inscripcion.CompeticionesInscritas.Single().CompeticionId);
        Assert.Equal(12.5m, container.TotalPrice);
        Assert.Equal(1, notificationCount);
    }

    // comprueba que al retirar una competicion se sincronizan el DTO del POST y el total
    [Fact]
    public void RemoveCompetition_UpdatesSelectedCompetitionsPostDataAndTotal()
    {
        // añadimos dos competiciones para quitar una del carrito
        var container = new InscripcionCompeticionStateContainer();
        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 7, Price = 12.5 });
        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 8, Price = 5 });

        // comprobamos que no se puede quitar dos veces la misma competicion
        Assert.True(container.RemoveCompetition(7));
        Assert.False(container.RemoveCompetition(7));

        // solo queda la otra competicion y el total se actualiza
        Assert.Equal(8, Assert.Single(container.SelectedCompetitions).Id);
        Assert.Equal(8, Assert.Single(container.Inscripcion.CompeticionesInscritas).CompeticionId);
        Assert.Equal(5m, container.TotalPrice);
    }
}
