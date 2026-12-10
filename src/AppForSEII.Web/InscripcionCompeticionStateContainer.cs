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
    }
}
