using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class AlquilarMaterialStateContainer
    {

        public AlquilerMaterialPOSTDTO alquiler { get; private set; } = new AlquilerMaterialPOSTDTO()
        {
            MaterialesAlquilados = new List<ItemsMaterialDTO>()
        };

        public decimal TotalPrice
        {
            get
            {
                return Convert.ToDecimal(alquiler.MaterialesAlquilados.Sum(ri => ri.Precio * ri.Cantidad));
            }
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();



        public void AddAlquilerMaterial(MaterialAlquilarDTO material, int cantidad)
        {
            
            if (!alquiler.MaterialesAlquilados.Any(ri => ri.Nombre == material.Nombre))
                
                alquiler.MaterialesAlquilados.Add(new ItemsMaterialDTO()
                {
                    Nombre = material.Nombre,
                    Precio = material.Precio,
                    Cantidad = material.Cantidad,
                    TipoMaterial = material.TipoMaterial,
                    TipoDeporte = material.TipoDeporte
                });
        }

        public void RemoveItemMaterial(ItemsMaterialDTO item)
        {
            alquiler.MaterialesAlquilados.Remove(item);
        }

        public void LimpiarCompraBonos()
        {
            alquiler.MaterialesAlquilados.Clear();
        }

        public void CompraBonosProcesada()
        {
            //we have finished the rental process so we create a new object without data
            alquiler = new AlquilerMaterialPOSTDTO()
            {
                MaterialesAlquilados = new List<ItemsMaterialDTO>()
            };
        }
    }
}