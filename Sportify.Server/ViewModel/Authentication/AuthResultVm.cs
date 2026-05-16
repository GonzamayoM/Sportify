

namespace Sportify.Server.ViewModel.Authentication
{
    public class AuthResultVm
    {
        public string Token { get; set; } // The Access token.
        public string RefreshToken { get; set; }
        public  DateTime ExpiresAt { get; set; }
    }
}
