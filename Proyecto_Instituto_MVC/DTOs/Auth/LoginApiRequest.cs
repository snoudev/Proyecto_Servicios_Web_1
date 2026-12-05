using System.ComponentModel.DataAnnotations;

namespace Proyecto_Instituto_MVC.DTOs.Auth;

public class LoginApiRequest
{
    [Required(ErrorMessage = "Ingrese su correo.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = "";
}
