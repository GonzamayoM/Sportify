using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Sportify.Server.Enums;

namespace Sportify.Server.ViewModel.Authentication
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "El email es obligatorio.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "La planilla es obligatoria.")]
        public IFormFile Planilla { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Contrasenia { get; set; }

        [Required(ErrorMessage = "La confirmación de la contraseña es obligatoria.")]
        public string ContraseniaConfirmada { get; set; }

        [Required(ErrorMessage = "El género es obligatorio.")]
        public Genero genero { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateTime Nacimiento { get; set; }
    }
}