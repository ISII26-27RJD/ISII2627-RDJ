using AppForSEII.Shared.CompetitionDTOs;

namespace AppForSEII.UT.CompeticionParaInscribirseDTO_test;

public class CompeticionParaInscribirseDTO_test
{
    [Fact]
    public void EqualsAndGetHashCode_CompareAllProperties()
    {
        var date = new DateTime(2026, 6, 15);
        var competition = new CompeticionParaInscribirseDTO(1, "Carrera", "Running", date, "Albacete", 20.0);
        var equalCompetition = new CompeticionParaInscribirseDTO(1, "Carrera", "Running", date, "Albacete", 20.0);

        Assert.Equal(1, competition.Id);
        Assert.Equal("Carrera", competition.Name);
        Assert.Equal("Running", competition.SportType);
        Assert.Equal(date, competition.Date);
        Assert.Equal("Albacete", competition.Location);
        Assert.Equal(20.0, competition.Price);
        Assert.True(competition.Equals(equalCompetition));
        Assert.Equal(competition.GetHashCode(), equalCompetition.GetHashCode());
        Assert.False(competition.Equals(null));
        Assert.False(competition.Equals(new object()));

        Assert.False(competition.Equals(new CompeticionParaInscribirseDTO(2, "Carrera", "Running", date, "Albacete", 20.0)));
        Assert.False(competition.Equals(new CompeticionParaInscribirseDTO(1, "Maraton", "Running", date, "Albacete", 20.0)));
        Assert.False(competition.Equals(new CompeticionParaInscribirseDTO(1, "Carrera", "Ciclismo", date, "Albacete", 20.0)));
        Assert.False(competition.Equals(new CompeticionParaInscribirseDTO(1, "Carrera", "Running", date.AddDays(1), "Albacete", 20.0)));
        Assert.False(competition.Equals(new CompeticionParaInscribirseDTO(1, "Carrera", "Running", date, "Toledo", 20.0)));
        Assert.False(competition.Equals(new CompeticionParaInscribirseDTO(1, "Carrera", "Running", date, "Albacete", 25.0)));
    }
}
