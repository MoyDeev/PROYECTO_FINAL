namespace FarmaciaMAUI.DTOs;

// Perfil del usuario autenticado; la API nunca devuelve la contraseña.
public sealed class CuentaDto
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? NombreUsuario { get; set; }
    public string Correo { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime FechaRegistro { get; set; }
}

// Datos que el propio usuario puede modificar desde "Mi cuenta".
public sealed class ActualizarCuentaDto
{
    public string Nombre { get; set; } = "";
    public string NombreUsuario { get; set; } = "";
    public string Correo { get; set; } = "";
}

// Contraseña actual y nueva para el cambio desde "Cambiar contraseña".
public sealed class CambiarContrasenaDto
{
    public string Actual { get; set; } = "";
    public string Nueva { get; set; } = "";
}
