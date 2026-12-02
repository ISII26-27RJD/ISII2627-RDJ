using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class ReservaStateContainer
{
    //Vamos a guardar directamete un ReservaForCreateDTO.
    //Esto es lo que espera CreatePistareservaAsync en POST
    public ReservaForCreateDTO Reserva { get; private set; } = CrearReservaVacia();
    //El set es private porque quiero evitar que el mirar reemplaze el DTO por completo

    //OnChange es un evento al que los componentes Razon se subscriben para enterarse de cambios en el carrito la compra.
    public event Action? OnChange;

    //ESTE MÉTODO ES AUXILIAR PARA CENTRALIZAR EL NACIMIENTO DE UNA NUEVA RESERVA
    //Usarlo tras crear el contenedor, y vaciarlo cuando acabe una reserva
    private static ReservaForCreateDTO CrearReservaVacia() => new()
    {
        //"muestra una lista con las pistas en el día actual" esto es requisito
        FechaReserva = DateTimeOffset.Now.Date, 
        PistasReservadas = new List<PistaReservadaForCreateItemDTO>()
        //Con esta lista vacía garantizamos que nunca sea null trash hcaer .add(), .any() o por cada reserva, etc etc etc.
    };

    //Onchange?.Invoke() dispara aviso a todos los subscriptores si hay alguno.
    // Meter un .? evita NullRefferenceException si onchange resulta ser null
    private void NotifyStateChanged() => OnChange?.Invoke(); 

    public bool AddPistaToReserva(PistaParaReservarDTO pista)
    {
        //Transformo un DTO de lectura, a un DTO de creación (SELECT -> POST)

        if (Reserva.PistasReservadas.Any(p => p.IdPista == pista.IdPista))
            return false; //Recorro duplicados, evito pistas con mísmo id.
            //Falso si ya estoy adentro, nada si no es el caso,

        Reserva.PistasReservadas.Add(new PistaReservadaForCreateItemDTO
        {
            IdPista = pista.IdPista,
            NombrePista = pista.NombrePista,
            TipoDeporte = pista.NombreDeporte,
            NPersonas = pista.NPersonas,
            Precio = pista.Precio
            //OBSERVACIONES NO SE ASIGNA, POR LO QUE SE DEJA NULL
        }); 
        

        ActualizarPrecioTotal(); //recalculamos precio total
        NotifyStateChanged(); //Avisamos a los componentes subscritos
        return true;
    }

    //Damos soporte al FA3, busco con ID para no depender de una referencia exacta del objeto
    public bool RemovePistaFromReserva(int idPista)
    {
        //Vamos a obtener el primer elemento que coincida con el primer id que tenga, teniendo una comparación comparable.
        var pista = Reserva.PistasReservadas.FirstOrDefault(p => p.IdPista == idPista); 
        if (pista is null)
            return false;

        Reserva.PistasReservadas.Remove(pista);
        ActualizarPrecioTotal(); //recalcula precio total
        NotifyStateChanged(); //Notifica
        return true;
    }//Del método.

    //¿Y si quiero vaciar del todo el carro de la compra?
    //OJO, vaciar lista, no resetear la reserva completa.
    public void ClearPistas()
    {
        if (Reserva.PistasReservadas.Count == 0)
            return; //No hagas nada si no tienes nada, porque, uhhhhhhhhhhhhhhhhhh, 0-0 = 0.

        Reserva.PistasReservadas.Clear();
        ActualizarPrecioTotal();
        NotifyStateChanged();
    }//Del método

    private void ActualizarPrecioTotal()
    {
        //Math.Round para evitar residuos insignificantes...
        Reserva.PrecioTotal = Math.Round(Reserva.PistasReservadas.Sum(p => p.Precio), 2);

        //La idea detras de que esto es la encapsulación y la consistencia.
        //Si lo llaman Add, Remove o Clear, el precio total nunca queda desincronizado, ni es necesario repetir formulas en varias páginas Razor
    }

    public void ReservaProcessed()
    {
        Reserva = CrearReservaVacia();
        NotifyStateChanged();

        //Me aseguro que cuando el POST acabe, sustituimos nuestra Reserva por una vacía.
        //Si el usuario vuelve a entrar para otra reserva, no volverá a ver las pistas de la sesión anterior
    }

    public void SetFechaReserva(DateTimeOffset? fechaReserva)
    {
        // Llega null? (usuario borra el input date), normalizamos a hoy
        // fecha pasada? la rechazamos sin vaciar el carrito.
        var nuevaFecha = (fechaReserva ?? DateTimeOffset.Now).Date;

        if (nuevaFecha < DateTime.Today)
            return;

        if (Reserva.FechaReserva?.Date == nuevaFecha)
            return;

        Reserva.FechaReserva = nuevaFecha; //Actualizamos fecha
        Reserva.PistasReservadas.Clear(); //vaciamos la lista
        ActualizarPrecioTotal(); //Ponemos el precio a cero
        NotifyStateChanged(); //Notificamos al resto de subscriptores
    }//Del método

}// De la clase