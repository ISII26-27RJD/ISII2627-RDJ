using AppForSEII.Web;
using AppForSEII.Web.API;

namespace AppForSEII.UT.InscripcionCompeticionStateContainer_test;

public class InscripcionCompeticionStateContainer_test
{
    [Fact]
    public void AddCompetition_PreventsDuplicatesAndUpdatesPostDataAndTotal()
    {
        var container = new InscripcionCompeticionStateContainer();
        var notificationCount = 0;
        container.OnChange += () => notificationCount++;
        var competition = new CompeticionParaInscribirseDTO { Id = 7, Price = 12.5 };

        Assert.True(container.AddCompetition(competition));
        Assert.False(container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 7, Price = 20 }));

        Assert.Single(container.SelectedCompetitions);
        Assert.Single(container.Inscripcion.CompeticionesInscritas);
        Assert.Equal(7, container.Inscripcion.CompeticionesInscritas.Single().CompeticionId);
        Assert.Equal(12.5m, container.TotalPrice);
        Assert.Equal(1, notificationCount);
    }

    [Fact]
    public void RemoveCompetition_UpdatesSelectedCompetitionsPostDataAndTotal()
    {
        var container = new InscripcionCompeticionStateContainer();
        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 7, Price = 12.5 });
        container.AddCompetition(new CompeticionParaInscribirseDTO { Id = 8, Price = 5 });

        Assert.True(container.RemoveCompetition(7));
        Assert.False(container.RemoveCompetition(7));

        Assert.Equal(8, Assert.Single(container.SelectedCompetitions).Id);
        Assert.Equal(8, Assert.Single(container.Inscripcion.CompeticionesInscritas).CompeticionId);
        Assert.Equal(5m, container.TotalPrice);
    }
}
