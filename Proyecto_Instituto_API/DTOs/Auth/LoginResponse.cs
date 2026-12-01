namespace Proyecto_Instituto_API.DTOs.Auth
{
    public class LoginResponse
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Rol { get; set; } = "";
    }
}
