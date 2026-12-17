using AppForSEII.API.Data;
using AppForSEII.API.Models;
using AppForSEII.Shared.ClassDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AppForSEII.API.Controllers
{
    // controlador del caso de uso inscribirse a clases deportivas
    // tiene 3 metodos: el get de las clases (select), el get del detalle de una
    // inscripcion (details) y el post para crear la inscripcion (create)
    [Route("api/[controller]")]
    [ApiController]
    public class GETClaseDeportivaParaInscribirse : ControllerBase
    {
        // 1. LO QUE NECESITA EL CONTROLADOR
        // la base de datos y el logger para apuntar los errores
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GETClaseDeportivaParaInscribirse> _logger;

        // 2. CONSTRUCTOR
        // el programa le pasa solo la base de datos y el logger
        public GETClaseDeportivaParaInscribirse(ApplicationDbContext context, ILogger<GETClaseDeportivaParaInscribirse> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 3. GET DE LAS CLASES PARA INSCRIBIRSE (select y FA1)
        // devuelve las clases que tienen plazas libres y se pueden filtrar por
        // tipo de deporte, monitor y fechas. si un filtro viene vacio no se filtra por el
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ClaseDeportivaParaInscribirseDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult> GetClasesDeportivasParaInscribirse(
            string? filtroTipoDeporte,
            string? filtroMonitor,
            DateTime? fromDate,
            DateTime? toDate)
        {
            // si la fecha desde es despues de la fecha hasta da error 400
            if (fromDate != null && toDate != null && fromDate.Value > toDate.Value)
            {
                ModelState.AddModelError("fromDate", "fromDate must be earlier than toDate");
                _logger.LogError($"{DateTime.Now} Error: fromDate must be earlier than toDate");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // busco las clases con su tipo de deporte aplicando los filtros que vengan,
            // solo las que tienen alguna plaza libre y ordenadas por la descripcion
            var query = _context.ClasesDeportivas
                .Include(c => c.TipoDeporte)
                .Where(c => 
                    (filtroTipoDeporte == null || c.TipoDeporte.Nombre.Equals(filtroTipoDeporte))
                    // el monitor lo busco sin mirar mayusculas, asi vale "carlos" o "Carlos"
                    && (filtroMonitor == null || c.Monitor.ToLower().Contains(filtroMonitor.ToLower()))
                    && (fromDate == null || c.FechaHora.Date >= fromDate.Value.Date)
                    && (toDate == null || c.FechaHora.Date <= toDate.Value.Date)
                    && (c.PlazasDisponibles > 0)
                )
                .OrderBy(c => c.Descripcion);

            // paso cada clase al DTO que se le manda a la web
            var selectClasses = await query
                .Select(c => new ClaseDeportivaParaInscribirseDTO(
                    c.Id,
                    c.Descripcion,
                    c.TipoDeporte.Nombre,
                    c.Monitor,
                    c.Nivel,
                    c.FechaHora,
                    c.Lugar,
                    c.PlazasDisponibles,
                    c.PrecioUnitario
                ))
                .ToListAsync();

            return Ok(selectClasses);
        }

        // 4. GET DEL DETALLE DE UNA INSCRIPCION (details)
        // devuelve todos los datos de una inscripcion con sus clases
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(ClaseDeportivaInscripcionDetailDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetInscripcionClaseDeportiva(int id)
        {
            // busco la inscripcion por su id con sus clases, cada clase con su deporte,
            // y lo paso todo al DTO del detalle
            var inscription = await _context.Inscripciones
                .Where(i => i.Id == id)
                .Include(i => i.ClasesInscritas)
                    .ThenInclude(ci => ci.ClaseDeportiva)
                        .ThenInclude(cd => cd.TipoDeporte)
                .Select(i => new ClaseDeportivaInscripcionDetailDTO(
                    i.Id,
                    i.FechaInscripcion,
                    i.NombreUsuario,
                    i.ApellidosUsuario,
                    i.DNI,
                    i.Telefono,
                    (MetodoPagoTypes)i.MetodoPago,
                    i.PrecioTotal,
                    i.ClasesInscritas.Select(ci => new ClassInscriptionItemDTO(
                        ci.ClaseDeportiva.Id,
                        ci.ClaseDeportiva.Descripcion,
                        ci.ClaseDeportiva.TipoDeporte.Nombre,
                        ci.ClaseDeportiva.FechaHora,
                        ci.PlazasReservadas,
                        ci.Precio,
                        ci.Observaciones
                    )).ToList()
                ))
                .FirstOrDefaultAsync();

            // si no existe esa inscripcion devuelvo 404
            if (inscription == null)
            {
                _logger.LogError($"Error: Inscripcion con id {id} no existe");
                return NotFound();
            }

            return Ok(inscription);
        }

        // 5. POST PARA CREAR LA INSCRIPCION (create)
        // comprueba los datos, guarda la inscripcion, quita las plazas que se han cojido
        // y devuelve el detalle de lo que se ha guardado
        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(ClaseDeportivaInscripcionDetailDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CreateInscripcionClaseDeportiva(ClaseDeportivaInscripcionForCreateDTO inscripcionForCreate)
        {
            // tiene que haber por lo menos una clase
            if (inscripcionForCreate.ClasesInscritas == null || inscripcionForCreate.ClasesInscritas.Count == 0)
            {
                ModelState.AddModelError("ClasesInscritas", "Error! Debes incluir al menos una clase deportiva para inscribirte");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // busco el usuario por su nombre de usuario o por su dni
            var user = await _context.Users
                .OfType<ApplicationUser>()
                .FirstOrDefaultAsync(u => u.UserName == inscripcionForCreate.NombreUsuario || u.DNI == inscripcionForCreate.Dni);

            // si no esta lo apunto como error pero sigo, asi salen todos los errores juntos
            if (user == null)
            {
                ModelState.AddModelError("NombreUsuario", "Error! El nombre de usuario no esta registrado");
            }

            // cojo de la base de datos todas las clases que ha elegido de una vez
            var claseIds = inscripcionForCreate.ClasesInscritas.Select(ci => ci.ClaseDeportivaId).ToList();
            var classes = await _context.ClasesDeportivas
                .Include(c => c.TipoDeporte)
                .Where(c => claseIds.Contains(c.Id))
                .ToListAsync();

            // creo la inscripcion con los datos que llegan, el precio total empieza en 0
            var inscription = new Inscripcion(
                inscripcionForCreate.NombreUsuario,
                inscripcionForCreate.ApellidosUsuario,
                inscripcionForCreate.Dni,
                inscripcionForCreate.Telefono,
                DateTime.Now,
                (MetodoPago)(int)inscripcionForCreate.MetodoPago,
                0,
                inscripcionForCreate.DatosPago
            );

            // si el usuario existe lo enlazo con la inscripcion
            if (user != null)
            {
                inscription.Cliente = user;
            }

            // ahora voy clase por clase: si no existe o no tiene plazas suficientes es un error,
            // y si esta bien la añado, le quito las plazas y sumo su precio al total
            inscription.ClasesInscritas = new List<ClaseInscrita>();
            decimal totalPrice = 0;

            foreach (var item in inscripcionForCreate.ClasesInscritas)
            {
                var sportClass = classes.FirstOrDefault(c => c.Id == item.ClaseDeportivaId);

                if (sportClass == null || sportClass.PlazasDisponibles < item.PlazasReservadas)
                {
                    ModelState.AddModelError("ClasesInscritas", $"Error! La clase deportiva '{item.ClaseDeportivaId}' no esta disponible para inscribirse");
                }
                else if (sportClass.Descripcion.Contains("Remota") || sportClass.Descripcion.Contains("Online"))
                {
                    ModelState.AddModelError("Descripcion", "Error: el tipo de clase deportiva seleccionado no esta disponible en el sistema");                    
                }
                else
                {
                    // el precio de esta clase es lo que vale una plaza por las plazas que coje
                    decimal itemTotal = sportClass.PrecioUnitario * item.PlazasReservadas;
                    
                    inscription.ClasesInscritas.Add(new ClaseInscrita(
                        sportClass.Id, 
                        inscription.Id, 
                        item.PlazasReservadas, 
                        itemTotal, 
                        item.Observaciones
                    ));

                    // le quito las plazas a la clase y sumo el precio al total
                    sportClass.PlazasDisponibles -= item.PlazasReservadas;
                    totalPrice += itemTotal;
                }
            }

            // pongo el precio total que ha salido
            inscription.PrecioTotal = totalPrice;

            // si ha habido algun error no guardo nada y devuelvo 400 con los errores
            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            // guardo la inscripcion (y con ella sus clases inscritas)
            _context.Add(inscription);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // si falla la base de datos al guardar no se guarda nada y devuelvo 409
                _logger.LogError(ex.Message);
                ModelState.AddModelError("Inscripcion", "Error! Ha habido un error al guardar tu inscripcion, por favor, intentalo mas tarde");
                return Conflict("Error" + ex.Message);
            }

            // preparo el detalle de lo que se ha guardado para devolverlo
            var resultDetail = new ClaseDeportivaInscripcionDetailDTO(
                inscription.Id,
                inscription.FechaInscripcion,
                inscription.NombreUsuario,
                inscription.ApellidosUsuario,
                inscription.DNI,
                inscription.Telefono,
                inscripcionForCreate.MetodoPago,
                inscription.PrecioTotal,
                inscription.ClasesInscritas.Select(ci => {
                    var sc = classes.First(c => c.Id == ci.ClaseDeportivaId);
                    return new ClassInscriptionItemDTO(
                        sc.Id,
                        sc.Descripcion,
                        sc.TipoDeporte.Nombre,
                        sc.FechaHora,
                        ci.PlazasReservadas,
                        ci.Precio,
                        ci.Observaciones
                    );
                }).ToList()
            );

            // devuelvo 201 con el detalle
            return CreatedAtAction(nameof(GetInscripcionClaseDeportiva), new { id = inscription.Id }, resultDetail);
        }
    }
}
