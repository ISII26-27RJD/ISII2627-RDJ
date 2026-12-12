using System.ComponentModel.DataAnnotations;

namespace AppForSEII.Shared.ClassDTOs
{
    // DTO que le llega al api en el POST con los datos para crear la inscripcion
    public class ClaseDeportivaInscripcionForCreateDTO
    {
        // 1. CONSTRUCTORES
        // el vacio lo necesita el api para leer el json que le llega
        public ClaseDeportivaInscripcionForCreateDTO()
        {
        }

        // el que tiene todo, es el que uso en las pruebas
        public ClaseDeportivaInscripcionForCreateDTO(string nombreUsuario, string apellidosUsuario, string dni, string telefono, string datosPago, MetodoPagoTypes metodoPago, IList<ClassInscriptionCreateItemDTO> clasesInscritas)
        {
            NombreUsuario = nombreUsuario;
            ApellidosUsuario = apellidosUsuario;
            Dni = dni;
            Telefono = telefono;
            DatosPago = datosPago;
            MetodoPago = metodoPago;
            ClasesInscritas = clasesInscritas;
        }

        // 2. DATOS DEL CLIENTE (todos obligatorios)
        [Required]
        public string NombreUsuario { get; set; }

        [Required]
        public string ApellidosUsuario { get; set; }

        [Required]
        public string Dni { get; set; }

        [Required]
        public string Telefono { get; set; }

        // 3. DATOS DEL PAGO (obligatorios)
        [Required]
        public string DatosPago { get; set; }

        [Required]
        public MetodoPagoTypes MetodoPago { get; set; }

        // 4. LAS CLASES A LAS QUE SE APUNTA
        // empieza vacia para que no sea null
        public IList<ClassInscriptionCreateItemDTO> ClasesInscritas { get; set; } = new List<ClassInscriptionCreateItemDTO>();
    }

    // DTO de cada clase que va dentro del POST: que clase, cuantas plazas y las observaciones
    public class ClassInscriptionCreateItemDTO
    {
        // 1. CONSTRUCTORES
        // el vacio lo necesita el api para leer el json que le llega
        public ClassInscriptionCreateItemDTO()
        {
        }

        // el que tiene todo, es el que uso en las pruebas
        public ClassInscriptionCreateItemDTO(int claseDeportivaId, int plazasReservadas, string? observaciones)
        {
            ClaseDeportivaId = claseDeportivaId;
            PlazasReservadas = plazasReservadas;
            Observaciones = observaciones;
        }

        // 2. DATOS
        // el id de la clase (obligatorio)
        [Required]
        public int ClaseDeportivaId { get; set; }

        // las plazas que coje, minimo 1
        [Required]
        [Range(1, int.MaxValue)]
        public int PlazasReservadas { get; set; }

        // las observaciones son opcionales
        public string? Observaciones { get; set; }
    }
}
