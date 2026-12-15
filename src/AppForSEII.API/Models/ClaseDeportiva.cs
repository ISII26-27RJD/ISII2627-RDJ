using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Models
{
    
    // una clase deportiva del pabellon (la tabla ClasesDeportivas)
    public class ClaseDeportiva
    {
        // 1. CONSTRUCTORES
        // el vacio lo necesita entity framework
        public ClaseDeportiva()
        {
        }

        // el que tiene todo, para crearlas desde el codigo (SeedData y pruebas)
        public ClaseDeportiva(string descripcion, DateTime fechaHora, string monitor,
                              string nivel, int plazasDisponibles, decimal precioUnitario,
                              int tipoDeporteId, string? lugar = null)
        {
            Descripcion       = descripcion;
            FechaHora         = fechaHora;
            Monitor           = monitor;
            Nivel             = nivel;
            PlazasDisponibles = plazasDisponibles;
            PrecioUnitario    = precioUnitario;
            TipoDeporteId     = tipoDeporteId;
            Lugar             = lugar;
        }

        // 2. DATOS DE LA CLASE
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [DataType(System.ComponentModel.DataAnnotations.DataType.DateTime)]
        [System.ComponentModel.DataAnnotations.Display(Name = "Fecha y Hora")]
        public DateTime FechaHora { get; set; }

        // el lugar puede estar sin poner
        [StringLength(100, ErrorMessage = "El lugar no puede superar los 100 caracteres.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Lugar")]
        public string? Lugar { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "El nombre del monitor no puede superar los 100 caracteres.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Monitor")]
        public string Monitor { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "El nivel no puede superar los 50 caracteres.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Nivel")]
        public string Nivel { get; set; }

        // las plazas libres van de 0 a 30 (el caso de uso dice 30 como maximo)
        [Required]
        [Range(0, 30, ErrorMessage = "Las plazas disponibles tienen que estar entre 0 y 30.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Plazas Disponibles")]
        public int PlazasDisponibles { get; set; }

        // lo que vale una plaza, mayor que 0 y con 2 decimales
        [Required] 
        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        [Precision(8, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor que 0.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Precio Unitario")] 
        public decimal PrecioUnitario { get; set; } 

        // 3. RELACIONES
        // el deporte de la clase y las veces que se ha inscrito alguien en ella
        [Required]
        public int TipoDeporteId { get; set; }

        public TipoDeporte TipoDeporte { get; set; }

        public IList<ClaseInscrita> ClasesInscritas { get; set; }
    }
}
