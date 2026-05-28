using MailKit.Net.Smtp;
using MimeKit;
using MailKit.Security;
using MimeKit.Utils;
using Sportify.Server.Enums;

namespace Sportify.Server.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration; // Guarda la config de mi appsettings.json para poder leer el email, contra, etc.

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task mandarMensajeBienvenida(string toEmail, string Nombre, string Apellido)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); // El email del que se va a mandar el mensaje, lo lee del appsettings.json.
            email.To.Add(MailboxAddress.Parse(toEmail)); // El email al que se le va a mandar el mensaje, lo recibe como parámetro.
            email.Subject = "Bienvenido a Sportify!"; // El asunto del mensaje.

            var bodyBuilder = new BodyBuilder();
            var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
            var image = bodyBuilder.LinkedResources.Add(rutaLogo);
            image.ContentId = MimeUtils.GenerateMessageId();

            
            bodyBuilder.HtmlBody = $@"
                <h1>Hola {Nombre} {Apellido}, te damos la bienvenida a Sportify!</h1>
                <p>Gracias por registrarte en nuestra plataforma. Estamos emocionados de tenerte con nosotros.</p>
                <img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' />
            ";

            email.Body = bodyBuilder.ToMessageBody();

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

         public async Task mandarMensajeClaseAsignada(string toEmail, string Nombre, string Apellido,Dia dia, TimeOnly hora)
                {
                    var email = new MimeMessage();
                    email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); // El email del que se va a mandar el mensaje, lo lee del appsettings.json.
                    email.To.Add(MailboxAddress.Parse(toEmail)); // El email al que se le va a mandar el mensaje, lo recibe como parámetro.
                    email.Subject = "Fuiste Asignado a una Clase"; // El asunto del mensaje.
        
                    var bodyBuilder = new BodyBuilder();
                    var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
                    var image = bodyBuilder.LinkedResources.Add(rutaLogo);
                    image.ContentId = MimeUtils.GenerateMessageId();
        
                    
                    bodyBuilder.HtmlBody = $@"
                        <h1>Hola {Nombre} {Apellido}, fuiste asignado como profesor a una clase!</h1>
                        <p>El dia {dia} a las {hora}, contamos contigo!.</p>
                        <img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' />
                    ";
        
                    email.Body = bodyBuilder.ToMessageBody();
        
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
        public async Task mandarMensajeClaseModificada(string toEmail, string Nombre, string Apellido, String actividad)
                {
                    var email = new MimeMessage();
                    email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); // El email del que se va a mandar el mensaje, lo lee del appsettings.json.
                    email.To.Add(MailboxAddress.Parse(toEmail)); // El email al que se le va a mandar el mensaje, lo recibe como parámetro.
                    email.Subject = "Clase modificada!"; // El asunto del mensaje.
        
                    var bodyBuilder = new BodyBuilder();
                    var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
                    var image = bodyBuilder.LinkedResources.Add(rutaLogo);
                    image.ContentId = MimeUtils.GenerateMessageId();
        
                    
                    bodyBuilder.HtmlBody = $@"
                        <h1>Hola {Nombre} {Apellido}, tu clase fue modificada!</h1>
                        <p>tu clase de {actividad} fue modificada, entra para ver los cambios!.</p>
                        <img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' />
                    ";
        
                    email.Body = bodyBuilder.ToMessageBody();
        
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