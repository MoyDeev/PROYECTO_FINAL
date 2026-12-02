namespace FarmaciaMAUI.Services;

// Guarda los datos del usuario autenticado mientras la app está abierta.
public sealed class SesionActual
{
    public int IdUsuario { get; private set; }
    public int IdRol { get; private set; }
    public string NombreRol { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string Correo { get; private set; } = string.Empty;

    public bool EstaIniciada => IdUsuario > 0;

    // Solo el rol Administrador puede gestionar el catálogo y los usuarios.
    public bool EsAdministrador =>
        string.Equals(NombreRol, "Administrador", StringComparison.OrdinalIgnoreCase);

    public void Establecer(int idUsuario, int idRol, string nombreRol, string nombre, string correo)
    {
        IdUsuario = idUsuario;
        IdRol = idRol;
        NombreRol = nombreRol ?? string.Empty;
        Nombre = nombre ?? string.Empty;
        Correo = correo ?? string.Empty;
    }

    // Refresca los datos editables desde "Mi cuenta".
    public void ActualizarDatos(string nombre, string correo)
    {
        Nombre = nombre ?? string.Empty;
        Correo = correo ?? string.Empty;
    }

    public void Limpiar()
    {
        IdUsuario = 0;
        IdRol = 0;
        NombreRol = string.Empty;
        Nombre = string.Empty;
        Correo = string.Empty;
    }
}
