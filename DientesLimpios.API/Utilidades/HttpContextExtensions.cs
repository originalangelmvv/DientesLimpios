namespace DientesLimpios.API.Utilidades
{
    public static class HttpContextExtensions
    {
        public static void InsertPaginacionEnCabecera(this HttpContext httpContext, int cantidadTotalRegistros)
        {
            httpContext.Response.Headers.Append("cantidad-total-registro", cantidadTotalRegistros.ToString());
        }
    }
}
