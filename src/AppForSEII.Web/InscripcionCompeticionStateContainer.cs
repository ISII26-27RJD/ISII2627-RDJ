using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class InscripcionCompeticionStateContainer
    {
        public CompeticionInscripcionForCreateDTO Inscripcion { get; private set; } =
            new CompeticionInscripcionForCreateDTO
            {
                CompeticionesInscritas = new List<CompeticionInscritaCreateItemDTO>()
            };

        public List<CompeticionParaInscribirseDTO> CompeticionesSeleccionadas { get; private set; } =
            new List<CompeticionParaInscribirseDTO>();

        public double PrecioTotal =>
            CompeticionesSeleccionadas.Sum(c =>
                Inscripcion.CompeticionesInscritas.Any(ci => ci.CompeticionId == c.Id) ? c.Price : 0);

        public event Action? OnChange;

        public void AddCompeticion(CompeticionParaInscribirseDTO competicion)
        {
            if (Inscripcion.CompeticionesInscritas.Any(ci => ci.CompeticionId == competicion.Id))
                return;

            Inscripcion.CompeticionesInscritas.Add(new CompeticionInscritaCreateItemDTO
            {
                CompeticionId = competicion.Id
            });
            CompeticionesSeleccionadas.Add(competicion);
            NotifyStateChanged();
        }

        public void RemoveCompeticion(CompeticionInscritaCreateItemDTO item)
        {
            Inscripcion.CompeticionesInscritas.Remove(item);
            CompeticionesSeleccionadas.RemoveAll(c => c.Id == item.CompeticionId);
            NotifyStateChanged();
        }

        public void ClearCart()
        {
            Inscripcion.CompeticionesInscritas.Clear();
            CompeticionesSeleccionadas.Clear();
            NotifyStateChanged();
        }

        public void InscripcionProcessed()
        {
            Inscripcion = new CompeticionInscripcionForCreateDTO
            {
                CompeticionesInscritas = new List<CompeticionInscritaCreateItemDTO>()
            };
            CompeticionesSeleccionadas.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
namespace AppForSEII.Web;

public class InscripcionCompeticionStateContainer
{
    // el DTO del GET conserva los datos que mostramos en el carrito
    private readonly List<CompeticionParaInscribirseDTO> _selectedCompetitions = new();

    // este es el objeto que se enviara en el POST al confirmar la inscripcion
    public CompeticionInscripcionForCreateDTO Inscripcion { get; private set; } = CreateEmptyInscription();

    public IReadOnlyList<CompeticionParaInscribirseDTO> SelectedCompetitions => _selectedCompetitions;

    // el precio se calcula a partir de las competiciones seleccionadas
    public decimal TotalPrice => _selectedCompetitions.Sum(competition => Convert.ToDecimal(competition.Price));

    public event Action? OnChange;

    // avisamos a los componentes suscritos cuando cambia el carrito
    private void NotifyStateChanged() => OnChange?.Invoke();

    // la lista vacia evita errores al añadir la primera competicion al DTO
    private static CompeticionInscripcionForCreateDTO CreateEmptyInscription() => new()
    {
        CompeticionesInscritas = new List<CompeticionInscritaCreateItemDTO>()
    };

    public bool AddCompetition(CompeticionParaInscribirseDTO competition)
    {
        ArgumentNullException.ThrowIfNull(competition);

        // no añadimos la misma competicion dos veces
        if (_selectedCompetitions.Any(selected => selected.Id == competition.Id))
            return false;

        _selectedCompetitions.Add(competition);
        // el POST solo necesita el id y los problemas fisicos de cada competicion
        Inscripcion.CompeticionesInscritas.Add(new CompeticionInscritaCreateItemDTO
        {
            CompeticionId = competition.Id
        });

        NotifyStateChanged();
        return true;
    }

    public bool RemoveCompetition(int competitionId)
    {
        var competition = _selectedCompetitions.FirstOrDefault(selected => selected.Id == competitionId);
        if (competition is null)
            return false;

        _selectedCompetitions.Remove(competition);

        // mantenemos sincronizado el carrito con el DTO que se enviara al POST
        var inscriptionItem = Inscripcion.CompeticionesInscritas
            .FirstOrDefault(item => item.CompeticionId == competitionId);
        if (inscriptionItem is not null)
            Inscripcion.CompeticionesInscritas.Remove(inscriptionItem);

        NotifyStateChanged();
        return true;
    }

    public void ClearCompetitions()
    {
        if (_selectedCompetitions.Count == 0 && Inscripcion.CompeticionesInscritas.Count == 0)
            return;

        _selectedCompetitions.Clear();
        Inscripcion.CompeticionesInscritas.Clear();
        NotifyStateChanged();
    }

    public void InscriptionProcessed()
    {
        _selectedCompetitions.Clear();
        Inscripcion = CreateEmptyInscription();
        NotifyStateChanged();
    }
}
