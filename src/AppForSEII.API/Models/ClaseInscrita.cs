using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Models
{
    // una clase dentro de una inscripcion: que clase, cuantas plazas, precio y observaciones
    // es la tabla que une Inscripcion con ClaseDeportiva
    public class ClaseInscrita
    {
        // 1. CONSTRUCTORES
        // el vacio lo necesita entity framework
        public ClaseInscrita()
        {
        }

        // el que tiene todo, para crearlas desde el codigo
        public ClaseInscrita(int claseDeportivaId, int inscripcionId, int plazasReservadas, decimal precio, string? observaciones = null)
        {
            ClaseDeportivaId = claseDeportivaId;
            InscripcionId    = inscripcionId;
            PlazasReservadas = plazasReservadas;
            Precio           = precio;
            Observaciones    = observaciones;
        }

        // 2. DATOS
        [Key]
        public int Id { get; set; }

        // las claves de la clase y de la inscripcion
        [Required]
        public int ClaseDeportivaId { get; set; }

        [Required]
        public int InscripcionId { get; set; }

        // observaciones opcionales, como mucho 250 letras
        [StringLength(250, ErrorMessage = "Las observaciones no pueden superar los 250 caracteres.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        // las plazas que coje, minimo 1
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Las plazas reservadas deben ser al menos 1.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Plazas Reservadas")]
        public int PlazasReservadas { get; set; }

        // lo que cuesta, se calcula al inscribirse
        [Required]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        [Precision(8, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
        [System.ComponentModel.DataAnnotations.Display(Name = "Precio")]
        public decimal Precio { get; set; }

        // 3. RELACIONES
        [ForeignKey(nameof(InscripcionId))]
        public Inscripcion Inscripcion { get; set; }

        [ForeignKey(nameof(ClaseDeportivaId))]
        public ClaseDeportiva ClaseDeportiva { get; set; }
    }
}
