namespace Proyecto_Instituto_MVC.DTOs.Auth
{
    public class LoginApiResponse
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Rol { get; set; } = "";
    }
}
