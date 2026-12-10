namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    //blazor vuelve a pintar la pagina cuando termina de cargar, y si selenium tenia cojido un
    //elemento de antes salta StaleElementReferenceException. con esto lo intento otra vez
    public static class Reintentar
    {
        public static T Hacer<T>(Func<T> accion)
        {
            for (int i = 0; i < 20; i++)
            {
                try
                {
                    return accion();
                }
                catch (Exception ex) when (ex is StaleElementReferenceException
                                        || ex is NoSuchElementException
                                        || ex is ElementClickInterceptedException
                                        || ex is InvalidOperationException)
                {
                    Thread.Sleep(500);
                }
            }
            //la ultima vez si falla que salte el error de verdad
            return accion();
        }

        public static void Hacer(Action accion)
        {
            Hacer(() => { accion(); return true; });
        }
    }
}
