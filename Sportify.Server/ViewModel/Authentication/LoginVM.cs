using System.ComponentModel.DataAnnotations;

namespace Sportify.Server.ViewModel.Authentication
{
    public class LoginVM
    {
        [Required(ErrorMessage = "El email es obligatorio.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Contrasenia { get; set; }
    }
}