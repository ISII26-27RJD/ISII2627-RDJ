using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_ReservarPistas
{
    // Localizadores exactos de ListPistasParaReservar.razor
    private readonly By _inputDeporteBy = By.Id("inputDeporte");
    private readonly By _inputFechaBy = By.Id("inputFecha");
    private readonly By _searchPistasBy = By.Id("searchPistas");

    private readonly By _tableOfPistasBy = By.Id("TablaOfPistas");
    private readonly By _reserveButtonBy = By.Id("reservePistasButton");
    private readonly By _totalPriceBy = By.Id("TotalPrice");

    private readonly By _errorsShownBy = By.Id("ErrorsShown");
    private readonly By _noPistasWarningBy = By.Id("NoPistasWarning");

    private IWebElement _inputDeporte() => _driver.FindElement(_inputDeporteBy);
    private IWebElement _searchPistasButton() => _driver.FindElement(_searchPistasBy);
    private IWebElement _reserveButton() => _driver.FindElement(_reserveButtonBy);
}//Del namespace