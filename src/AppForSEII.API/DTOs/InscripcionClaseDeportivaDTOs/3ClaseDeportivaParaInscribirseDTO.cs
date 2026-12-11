namespace AppForSEII.Shared.ClassDTOs
{
    // DTO de cada clase que sale en la lista del select, solo con lo que se enseña
    public class ClaseDeportivaParaInscribirseDTO
    {
        // 1. CONSTRUCTOR
        public ClaseDeportivaParaInscribirseDTO(int id, string descripcion, string tipoDeporte, string monitor, string nivel, DateTime fechaHora, string? lugar, int plazasDisponibles, decimal precioUnitario)
        {
            Id = id;
            Descripcion = descripcion;
            TipoDeporte = tipoDeporte;
            Monitor = monitor;
            Nivel = nivel;
            FechaHora = fechaHora;
            Lugar = lugar;
            PlazasDisponibles = plazasDisponibles;
            PrecioUnitario = precioUnitario;
        }

        // 2. DATOS DE LA CLASE
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string TipoDeporte { get; set; }
        public string Monitor { get; set; }
        public string Nivel { get; set; }
        public DateTime FechaHora { get; set; }
        // el lugar puede no estar puesto
        public string? Lugar { get; set; }
        // las plazas que quedan libres
        public int PlazasDisponibles { get; set; }
        // lo que vale una plaza
        public decimal PrecioUnitario { get; set; }

        // 3. COMPARAR
        // Equals compara dos DTO por sus datos, lo uso en los Assert.Equal de las pruebas
        public override bool Equals(object? obj)
        {
            return obj is ClaseDeportivaParaInscribirseDTO other &&
                   Id == other.Id &&
                   Descripcion == other.Descripcion &&
                   TipoDeporte == other.TipoDeporte &&
                   Monitor == other.Monitor &&
                   Nivel == other.Nivel &&
                   FechaHora == other.FechaHora &&
                   Lugar == other.Lugar &&
                   PlazasDisponibles == other.PlazasDisponibles &&
                   PrecioUnitario == other.PrecioUnitario;
        }

        // si se cambia Equals hay que cambiar tambien GetHashCode
        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(Id);
            hash.Add(Descripcion);
            hash.Add(TipoDeporte);
            hash.Add(Monitor);
            hash.Add(Nivel);
            hash.Add(FechaHora);
            hash.Add(Lugar);
            hash.Add(PlazasDisponibles);
            hash.Add(PrecioUnitario);
            return hash.ToHashCode();
        }
    }
}
