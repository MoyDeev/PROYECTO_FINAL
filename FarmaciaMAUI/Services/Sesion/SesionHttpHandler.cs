namespace FarmaciaMAUI.Services;

// Envía a la API el usuario de la sesión para que pueda validar sus permisos.
public sealed class SesionHttpHandler(SesionActual sesionActual) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (sesionActual.EstaIniciada)
        {
            request.Headers.Remove("X-Usuario-Id");
            request.Headers.Add("X-Usuario-Id", sesionActual.IdUsuario.ToString());
        }

        return base.SendAsync(request, cancellationToken);
    }
}
