using System;

namespace AppForSEII.API.DTOs.PistasDTOs
{
    // DTO de solo lectura para mostrar el perfil del cliente en CREATE sin exponer ApplicationUser
    public class ClientePerfilDTO
    {
        public ClientePerfilDTO()
        {
        } //Asegura que serializador / deserializador JSON  instancie DTO sin fricciones.

        public ClientePerfilDTO(string dni, string nombre, string apellidos, string email, string telefono)
        {
            DNI = dni;
            Nombre = nombre;
            Apellidos = apellidos;
            Email = email;
            Telefono = telefono;
        }

        public string DNI { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        public override bool Equals(object? obj)
        {
            return obj is ClientePerfilDTO dto &&
                   DNI == dto.DNI &&
                   Nombre == dto.Nombre &&
                   Apellidos == dto.Apellidos &&
                   Email == dto.Email &&
                   Telefono == dto.Telefono;
        }
        //Sobreescribimos Equals y HashCode porque en test unitarios de xUnit usamos 
        // "Assert.Equal(expected, actual)". Sin sobreescritura, C# mira si es la misma referencia
        // en memoria, y el test podría fallar incluso si los campos son identicos.

        public override int GetHashCode()
        {
            return HashCode.Combine(DNI, Nombre, Apellidos, Email, Telefono);
        }
    }

    //POR QUE DTO EN VEZ DE DEVOLVER EL APPLICATION USER ENTERO

    //1) Seguridad: heredamos de IdentityUser (contiene columnas como PaswordHash), y serializar todo envía info sensible.
    //2) Desacoplamiento de contrato: mi cliente en Nswag solo depende de este DTO. Futuros cambios en ApplicationUser hace que mi caso de uso no se rompa, siempre y cuando ajuste controlador.
    //3) Rendimiento: no es lo mismo solo tener que traducir cinco columnas, a lo que sea que haya en AspNetUsers
}