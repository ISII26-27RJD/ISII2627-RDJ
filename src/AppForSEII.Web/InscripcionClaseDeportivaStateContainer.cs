using AppForSEII.Web.API;

namespace AppForSEII.Web {
    public class InscripcionClaseDeportivaStateContainer {

        //aqui se guarda la inscripcion que vamos rellenando, empieza vacia
        public ClaseDeportivaInscripcionForCreateDTO Inscripcion { get; private set; } = new ClaseDeportivaInscripcionForCreateDTO() {
            ClasesInscritas = new List<ClassInscriptionCreateItemDTO>()
        };

        //la lista de clases que va eligiendo el usuario, la guardo entera porque
        //en ClasesInscritas solo esta el id y asi puedo enseñar el nombre, el monitor y el precio
        public List<ClaseDeportivaParaInscribirseDTO> ClasesSeleccionadas { get; private set; } = new List<ClaseDeportivaParaInscribirseDTO>();

        //el precio total, que es el precio de cada clase por las plazas que coje
        public decimal PrecioTotal {
            get {
                return Convert.ToDecimal(Inscripcion.ClasesInscritas.Sum(ci =>
                    (ClasesSeleccionadas.FirstOrDefault(c => c.Id == ci.ClaseDeportivaId)?.PrecioUnitario ?? 0) * ci.PlazasReservadas));
            }
        }

        public event Action? OnChange;

        //esto avisa a las paginas de que algo a cambiado para que se actualizen
        private void NotifyStateChanged() => OnChange?.Invoke();



        //las plazas que puede cojer como mucho en cada clase (el y 2 acompañantes)
        public const int MaxPlazas = 3;

        public void AddClaseToInscripcion(ClaseDeportivaParaInscribirseDTO clase, int plazas = 1) {
            //si me pasan menos de 1 o mas de las que se pueden lo arreglo
            if (plazas < 1) plazas = 1;
            if (plazas > MaxPlazas) plazas = MaxPlazas;
            if (plazas > clase.PlazasDisponibles) plazas = clase.PlazasDisponibles;

            //miro primero si la clase ya estaba puesta para no meterla dos veces
            if (!Inscripcion.ClasesInscritas.Any(ci => ci.ClaseDeportivaId == clase.Id)) {
                //si no estaba la añado
                Inscripcion.ClasesInscritas.Add(new ClassInscriptionCreateItemDTO() {
                    ClaseDeportivaId = clase.Id,
                    PlazasReservadas = plazas,
                });
                ClasesSeleccionadas.Add(clase);
                NotifyStateChanged();
            }
        }

        //para quitar una clase de las que ha elejido
        public void RemoveClaseInscritaToInscripcion(ClassInscriptionCreateItemDTO item) {
            Inscripcion.ClasesInscritas.Remove(item);
            ClasesSeleccionadas.RemoveAll(c => c.Id == item.ClaseDeportivaId);
            NotifyStateChanged();
        }

        //borra todas las clases de golpe
        public void ClearInscripcionCart() {
            Inscripcion.ClasesInscritas.Clear();
            ClasesSeleccionadas.Clear();
            NotifyStateChanged();
        }

        //cuando ya se ha echo la inscripcion se vacia todo para poder empezar otra
        public void InscripcionProcessed() {
            Inscripcion = new ClaseDeportivaInscripcionForCreateDTO() {
                ClasesInscritas = new List<ClassInscriptionCreateItemDTO>()
            };
            ClasesSeleccionadas.Clear();
            NotifyStateChanged();
        }
    }
}