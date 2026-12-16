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

    [Fact]
    public void AddCompetition_ThrowsWhenNull_AndExposesSpanishAliasProperties()
    {
        var container = new InscripcionCompeticionStateContainer();

        Assert.Throws<ArgumentNullException>(() => container.AddCompetition(null!));

        container.AddCompeticion(new CompeticionParaInscribirseDTO { Id = 1, Price = 10.5 });
        container.AddCompeticion(new CompeticionParaInscribirseDTO { Id = 2, Price = 4.5 });

        Assert.Equal(2, container.CompeticionesSeleccionadas.Count);
        Assert.Equal(15.0, container.PrecioTotal);

        var itemToRemove = container.Inscripcion.CompeticionesInscritas.First(i => i.CompeticionId == 1);
        container.RemoveCompeticion(itemToRemove);

        Assert.Single(container.CompeticionesSeleccionadas);
        Assert.Equal(4.5, container.PrecioTotal);
    }

    [Fact]
    public void RemoveCompetition_WhenPostItemAlreadyMissing_StillRemovesSelectedCompetition()
    {
        var container = new InscripcionCompeticionStateContainer();
        var notificationCount = 0;
        container.OnChange += () => notificationCount++;

        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 7, Price = 12.5 });
        container.Inscripcion.CompeticionesInscritas.Clear();

        Assert.True(container.RemoveCompetition(7));
        Assert.Empty(container.SelectedCompetitions);
        Assert.Empty(container.Inscripcion.CompeticionesInscritas);
        Assert.Equal(2, notificationCount);
    }

    [Fact]
    public void ClearCompetitions_HandlesEmptySelectedOnlyPostItemsAndPopulatedCart()
    {
        var container = new InscripcionCompeticionStateContainer();
        var notificationCount = 0;
        container.OnChange += () => notificationCount++;

        // Ambas listas vacías: no notifica cambios
        container.ClearCompetitions();
        Assert.Equal(0, notificationCount);

        // Solo el DTO del POST tiene elementos (SelectedCompetitions vacía)
        container.Inscripcion.CompeticionesInscritas.Add(new CompeticionInscritaCreateItemDTO { CompeticionId = 99 });
        container.ClearCompetitions();
        Assert.Empty(container.Inscripcion.CompeticionesInscritas);
        Assert.Equal(1, notificationCount);

        // Carrito con competiciones seleccionadas
        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 10, Price = 20 });
        container.ClearCompetitions();
        Assert.Empty(container.SelectedCompetitions);
        Assert.Empty(container.Inscripcion.CompeticionesInscritas);
        Assert.Equal(3, notificationCount);
    }

    [Fact]
    public void ClearCart_AndInscripcionProcessed_ResetStateAndNotify()
    {
        var container = new InscripcionCompeticionStateContainer();
        var notificationCount = 0;
        container.OnChange += () => notificationCount++;

        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 3, Price = 18 });
        container.Inscripcion.DatosPago = "1234";

        container.ClearCart();
        Assert.Empty(container.SelectedCompetitions);
        Assert.Empty(container.Inscripcion.CompeticionesInscritas);
        Assert.Equal("1234", container.Inscripcion.DatosPago);
        Assert.Equal(2, notificationCount);

        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 4, Price = 22 });
        var previousInscription = container.Inscripcion;

        container.InscripcionProcessed();
        Assert.Empty(container.SelectedCompetitions);
        Assert.Empty(container.Inscripcion.CompeticionesInscritas);
        Assert.NotSame(previousInscription, container.Inscripcion);
        Assert.Null(container.Inscripcion.DatosPago);
        Assert.Equal(4, notificationCount);
    }
}
