using Sportify.Server.Enums;

namespace Sportify.Server.ViewModel.User
{
    public class UserReadVM
    {
        public string Email { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }
        
        public string Planilla { get; set; }
                
        public DateTime Nacimiento { get; set; }
        
        public string Genero { get; set; }

        public string Rol { get; set; }
    }
}
