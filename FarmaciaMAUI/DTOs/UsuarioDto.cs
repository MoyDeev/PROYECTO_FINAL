namespace FarmaciaMAUI.DTOs;

public class UsuarioDto
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? NombreUsuario { get; set; }
    public string Correo { get; set; } = "";
    public string Password { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime FechaRegistro { get; set; }
}
