using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.AlquilarMaterialUIT
{
    
    public class CU_AlquilarMaterial_UIT : UC_UIT
    {
        public CU_AlquilarMaterial_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listMateriales = new SelectMaterial_PO(_driver, _output);
        }

        private SelectMaterial_PO listMateriales;

        private const string nombreM1 = "guante";
        private const string precioM1 = "2";
        private const string tipoMaterialM1 = "proteccion";
        private const string tipoDeporteM1 = "Pádel";

        private const string nombreM2 = "raqueta";
        private const string precioM2 = "4";
        private const string tipoMaterialM2 = "esencial";
        private const string tipoDeporteM2 = "Tenis";

        private const string nombreU = "Elena";
        private const string apellidoU = "Navarro Martínez";
        private const string dniU = "11111111A";
        private const string telefonoU = "12345678";
        private const string fecha = "10/10/2099";
        private const string metodopago = "Bizum";


        private void InitialStepsAlquilarMaterial_UIT()
        {

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            listMateriales.WaitForBeingClickable(By.Id("AlquilarMaterial"));
            _driver.FindElement(By.Id("AlquilarMaterial")).Click();

            Thread.Sleep(1000);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void examenSprint3()
        {
            var createAlquiler = new CreateAlquiler_PO(_driver, _output);
            var detailAlquiler = new DetailAlquiler_PO(_driver, _output);

            //Act
            InitialStepsAlquilarMaterial_UIT();
            
            Thread.Sleep(1000);
            listMateriales.FiltroMaterial("", tipoMaterialM2);
            Thread.Sleep(1000);
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM2, 1 } });
            
            Thread.Sleep(1000);
            listMateriales.FiltroMaterial(precioM1, "");
            Thread.Sleep(1000);
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM1, 1 } });

            Thread.Sleep(1000);
            listMateriales.ModificarAlquilerCart(nombreM2);
            Thread.Sleep(1000);
            listMateriales.AlquilarMaterial();

            Thread.Sleep(1000);
            createAlquiler.rellenarAlquiler(nombreU,apellidoU,dniU,telefonoU,fecha,metodopago);
            createAlquiler.botonAlquilar();
            createAlquiler.PressOkModalDialog();
            
            //Assert
            //the expected error is shown in the view
            Assert.True(detailAlquiler.CheckAlquilerDetail(nombreU,apellidoU,fecha,metodopago,precioM1),
                "Error: detail alquiler no coincide");

            var expectedMateriales = new List<string[]> { new string[] { nombreM1,"1", precioM1, tipoMaterialM1, "Deporte de Pádel" }, };

            Assert.True(detailAlquiler.CheckAlquilerMateriales(expectedMateriales),
                "Error: los items alquilados no coinciden");


        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void FlujoBasico() {
            //Arrange

            var createAlquiler = new CreateAlquiler_PO(_driver, _output);
            var detailAlquiler = new DetailAlquiler_PO(_driver, _output);

            //Act
            InitialStepsAlquilarMaterial_UIT();

            listMateriales.FiltroMaterial("", "");
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM1, 1 } });
            listMateriales.AlquilarMaterial();

            createAlquiler.rellenarAlquiler(nombreU,apellidoU,dniU,telefonoU,fecha,metodopago);
            createAlquiler.botonAlquilar();
            createAlquiler.PressOkModalDialog();
            
            //Assert
            //the expected error is shown in the view
            Assert.True(detailAlquiler.CheckAlquilerDetail(nombreU,apellidoU,fecha,metodopago,precioM1),
                "Error: detail alquiler no coincide");

            var expectedMateriales = new List<string[]> { new string[] { nombreM1,"1", precioM1, tipoMaterialM1, "Deporte de Pádel" }, };

            Assert.True(detailAlquiler.CheckAlquilerMateriales(expectedMateriales),
                "Error: los items alquilados no coinciden");

        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void noHayMateriales()
        {
            var expectedError = "No hay Materiales";

            InitialStepsAlquilarMaterial_UIT();
            listMateriales.FiltroMaterial("noExiste", "noExiste");

            Thread.Sleep(1000);
            Assert.True(listMateriales.CheckMessageErrorMaterialesNoDisponibles(expectedError));
            
        }

        [Theory]
        [InlineData(nombreM2, precioM2, tipoMaterialM2, tipoDeporteM2,"" , tipoMaterialM2)]
        [InlineData(nombreM1, precioM1, tipoMaterialM1, tipoDeporteM1,"3" , "")]
        public void filtros(string material, string precio, string tipoMaterial, string tipoDeporte, string filtroPrecio, string filtroMaterial)
        {
            var expectedMateriales = new List<string[]> { new string[] {material, precio, tipoMaterial, tipoDeporte, "Add"}, };

            InitialStepsAlquilarMaterial_UIT();
            Thread.Sleep(1000);
            listMateriales.FiltroMaterial(filtroPrecio, filtroMaterial);

            Thread.Sleep(1000);
            Assert.True(listMateriales.CheckListaMateriales(expectedMateriales));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void ModificarCarrito()
        {
            
            InitialStepsAlquilarMaterial_UIT();

            listMateriales.FiltroMaterial("", "");
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM1, 1 }, { nombreM2, 1 } });
            listMateriales.ModificarAlquilerCart(nombreM2);

            Thread.Sleep(1000);
            Assert.True(listMateriales.CheckAlquilerCart(precioM1));
            
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void BotonAlquilarNoDisponibles()
        {

            InitialStepsAlquilarMaterial_UIT();

            listMateriales.FiltroMaterial("", "");
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM1, 1 } });
            listMateriales.ModificarAlquilerCart(nombreM1);

            Thread.Sleep(1000);

            Assert.True(listMateriales.ChekAlquilerDisabled(), "Rent button should be disabled");

        }

        
        

        [Theory]
        [InlineData("", apellidoU, dniU, telefonoU, fecha, metodopago, "The NombreUsuario field is required.")]
        [InlineData(nombreU, "", dniU, telefonoU, fecha, metodopago, "The ApellidosUsuario field is required.")]
        [InlineData(nombreU, apellidoU, "", telefonoU, fecha, metodopago, "The Dni field is required.")]
        [InlineData(nombreU, apellidoU, dniU, "", fecha, metodopago, "The NumeroTelefono field is required.")]
        public void datosObligatorios(string nombre, string apellido, string DNI, string telefono, string fecha, string metodopago, string expectedError)
        {

            var createAlquiler = new CreateAlquiler_PO(_driver, _output);

            InitialStepsAlquilarMaterial_UIT();

            listMateriales.FiltroMaterial("", "");
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM1, 1 } });
            listMateriales.AlquilarMaterial();

            Thread.Sleep(1000);
            createAlquiler.rellenarAlquiler(nombre,apellido,DNI,telefono,fecha,metodopago);

            Thread.Sleep(1000);
            createAlquiler.botonAlquilar();

            Thread.Sleep(1000);
            Assert.True(createAlquiler.CheckValidationError(expectedError), $"Expected error message: {expectedError}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void ModificarAlquiler()
        {

            var createAlquiler = new CreateAlquiler_PO(_driver, _output);

            InitialStepsAlquilarMaterial_UIT();

            
            listMateriales.FiltroMaterial("", "");
            listMateriales.SelectMateriales(new Dictionary<string, int> { { nombreM1, 1 }, { nombreM2, 1 } });
            
            Thread.Sleep(1000);
            listMateriales.AlquilarMaterial();
            createAlquiler.botonModificar();

            Thread.Sleep(1000);
            listMateriales.ModificarAlquilerCart(nombreM2);
            listMateriales.AlquilarMaterial();

            var expectecAlquilerItems = new List<string[]> { new string[] { nombreM1,tipoMaterialM1 ,tipoDeporteM1 ,precioM1, "1"}, };
            Assert.True(createAlquiler.CheckListAlquilerItems(expectecAlquilerItems));

        }

    }
}