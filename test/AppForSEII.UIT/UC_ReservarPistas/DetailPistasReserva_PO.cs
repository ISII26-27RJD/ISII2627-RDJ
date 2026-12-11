using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_ReservarPistas
{
    public class DetailPistasReserva_PO : PageObject
    {
        // Localizadores exclusivos de DetailPistasParaReservar.razor
        private readonly By _tablaClienteDatosBy = By.Id("ReservaClienteDatos");
        private readonly By _tablaPistasReservadasBy = By.Id("PistasReservadas");

        private readonly By _clienteNombreBy = By.Id("ClienteNombre");
        private readonly By _clienteApellidosBy = By.Id("ClienteApellidos");
        private readonly By _clienteDniBy = By.Id("ClienteDNI");
        private readonly By _clienteEmailBy = By.Id("ClienteEmail");
        private readonly By _clienteTelefonoBy = By.Id("ClienteTelefono");
        private readonly By _fechaReservaBy = By.Id("FechaReserva");
        private readonly By _metodoPagoBy = By.Id("MetodoPago");
        private readonly By _totalPriceBy = By.Id("TotalPrice");
        private readonly By _errorsShownBy = By.Id("ErrorsShown");
    }//De la clase
}//Del namespace