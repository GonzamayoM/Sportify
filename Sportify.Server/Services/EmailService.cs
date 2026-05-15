using MailKit.Net.Smtp;
using MimeKit;
using MailKit.Security;

namespace Sportify.Server.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration; // Guarda la config de mi appsettings.json para poder leer el email, contra, etc.

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task mandarMensajeBienvenida(string toEmail, string NombreCompleto)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); // El email del que se va a mandar el mensaje, lo lee del appsettings.json.
            email.To.Add(MailboxAddress.Parse(toEmail)); // El email al que se le va a mandar el mensaje, lo recibe como parámetro.
            email.Subject = "Bienvenido a Sportify!"; // El asunto del mensaje.

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) // El cuerpo del mensaje, se puede escribir en HTML.
            {
                Text = $"<h1>Hola {NombreCompleto}, bienvenido a Sportify!</h1><p>Gracias por registrarte en nuestra plataforma. Estamos emocionados de tenerte con nosotros.</p>"
            };
            //agregar logo.

            using var smtp = new SmtpClient();

            Console.WriteLine("Conectando..."); 
             
            await smtp.ConnectAsync(
                _configuration["EmailSettings:SmtpHost"],
                587,
                MailKit.Security.SecureSocketOptions.StartTls
            ); // El 587 es el puerto estándar para envío de mails.

            Console.WriteLine("Conectado");

            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:SenderEmail"],
                _configuration["EmailSettings:SenderPassword"]
            ); // Se autentica con uestro email y contra para poder mandar el mail.

            Console.WriteLine("Autenticado");

            await smtp.SendAsync(email); // Manda el mail

            Console.WriteLine("Mail enviado");

            await smtp.DisconnectAsync(true); // Cierra la conexión.
        }

    }
}