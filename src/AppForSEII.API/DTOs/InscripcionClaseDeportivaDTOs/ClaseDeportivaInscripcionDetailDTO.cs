using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.Shared.ClassDTOs
{
    // DTO con el detalle de una inscripcion, lo devuelve el GET del detalle y tambien el POST
    public class ClaseDeportivaInscripcionDetailDTO
    {
        // 1. CONSTRUCTOR
        public ClaseDeportivaInscripcionDetailDTO(int id, DateTime fechaInscripcion, string nombreUsuario, string apellidosUsuario, string dni, string telefono, string datosPago, MetodoPagoTypes metodoPago, decimal precioTotal, IList<ClassInscriptionItemDTO> clasesInscritas)
        {
            Id = id;
            FechaInscripcion = fechaInscripcion;
            NombreUsuario = nombreUsuario;
            ApellidosUsuario = apellidosUsuario;
            Dni = dni;
            Telefono = telefono;
            DatosPago = datosPago;
            MetodoPago = metodoPago;
            PrecioTotal = precioTotal;
            ClasesInscritas = clasesInscritas;
        }

        // 2. DATOS DE LA INSCRIPCION
        public int Id { get; set; }
        public DateTime FechaInscripcion { get; set; }
        // datos del cliente
        public string NombreUsuario { get; set; }
        public string ApellidosUsuario { get; set; }
        public string Dni { get; set; }
        public string Telefono { get; set; }
        // datos del pago y precio total
        public string DatosPago { get; set; }
        public MetodoPagoTypes MetodoPago { get; set; }
        public decimal PrecioTotal { get; set; }
        // las clases a las que se ha apuntado
        public IList<ClassInscriptionItemDTO> ClasesInscritas { get; set; }

        // 3. COMPARAR
        // Equals compara dos DTO por sus datos, lo uso en los Assert.Equal de las pruebas
        // las clases las compara una a una con SequenceEqual
        public override bool Equals(object? obj)
        {
            return obj is ClaseDeportivaInscripcionDetailDTO other &&
                   Id == other.Id &&
                   NombreUsuario == other.NombreUsuario &&
                   ApellidosUsuario == other.ApellidosUsuario &&
                   Dni == other.Dni &&
                   Telefono == other.Telefono &&
                   DatosPago == other.DatosPago &&
                   MetodoPago == other.MetodoPago &&
                   PrecioTotal == other.PrecioTotal &&
                   (ClasesInscritas == null && other.ClasesInscritas == null ||
                    ClasesInscritas != null && other.ClasesInscritas != null && ClasesInscritas.SequenceEqual(other.ClasesInscritas));
        }

        // si se cambia Equals hay que cambiar tambien GetHashCode
        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(Id);
            hash.Add(NombreUsuario);
            hash.Add(ApellidosUsuario);
            hash.Add(Dni);
            hash.Add(Telefono);
            hash.Add(DatosPago);
            hash.Add(MetodoPago);
            hash.Add(PrecioTotal);
            return hash.ToHashCode();
        }
    }

    // DTO de cada clase dentro del detalle (como una linea de un ticket)
    public class ClassInscriptionItemDTO
    {
        // 1. CONSTRUCTOR
        public ClassInscriptionItemDTO(int claseDeportivaId, string descripcion, string tipoDeporte, DateTime fechaHora, int plazasReservadas, decimal precio, string? observaciones)
        {
            ClaseDeportivaId = claseDeportivaId;
            Descripcion = descripcion;
            TipoDeporte = tipoDeporte;
            FechaHora = fechaHora;
            PlazasReservadas = plazasReservadas;
            Precio = precio;
            Observaciones = observaciones;
        }

        // 2. DATOS DE LA CLASE INSCRITA
        public int ClaseDeportivaId { get; set; }
        public string Descripcion { get; set; }
        public string TipoDeporte { get; set; }
        public DateTime FechaHora { get; set; }
        public int PlazasReservadas { get; set; }
        // el precio es lo que vale una plaza por las plazas que coje
        public decimal Precio { get; set; }
        public string? Observaciones { get; set; }

        // 3. COMPARAR
        // la fecha se compara solo por el dia, sin la hora
        public override bool Equals(object? obj)
        {
            return obj is ClassInscriptionItemDTO other &&
                   ClaseDeportivaId == other.ClaseDeportivaId &&
                   Descripcion == other.Descripcion &&
                   TipoDeporte == other.TipoDeporte &&
                   FechaHora.Date == other.FechaHora.Date &&
                   PlazasReservadas == other.PlazasReservadas &&
                   Precio == other.Precio &&
                   Observaciones == other.Observaciones;
        }

        // si se cambia Equals hay que cambiar tambien GetHashCode
        public override int GetHashCode()
        {
            return HashCode.Combine(ClaseDeportivaId, Descripcion, TipoDeporte, FechaHora.Date, PlazasReservadas, Precio, Observaciones);
        }
    }

    // los metodos de pago que hay. es igual que el MetodoPago del modelo
    // pero este es el que se usa en los DTO
    public enum MetodoPagoTypes
    {
        Bizum,
        Efectivo,
        Tarjeta,
        Transferencia,
        Metálico
    }
}
