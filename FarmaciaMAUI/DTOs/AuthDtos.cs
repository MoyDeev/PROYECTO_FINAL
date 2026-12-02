namespace FarmaciaMAUI.DTOs;

// Credenciales que se envían a la API al iniciar sesión.
public sealed record LoginDto(string NombreUsuario, string Password);

// Datos de la sesión; la API nunca devuelve la contraseña.
public sealed record SesionDto(
    int IdUsuario,
    int IdRol,
    string NombreRol,
    string Nombre,
    string Correo);
