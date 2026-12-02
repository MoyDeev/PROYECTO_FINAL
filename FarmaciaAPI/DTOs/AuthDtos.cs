namespace FarmaciaAPI.DTOs;

// Datos que envía la pantalla de inicio de sesión.
public sealed record LoginDto(string? NombreUsuario, string? Password);

// Sesión que devuelve la API sin exponer la contraseña.
public sealed record SesionDto(
    int IdUsuario,
    int IdRol,
    string NombreRol,
    string Nombre,
    string Correo);
