using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Utils;
using Sportify.Server.Enums;
using Sportify.Server.Models;
using System.Globalization;

namespace Sportify.Server.Services;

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

         
        await smtp.ConnectAsync(
            _configuration["EmailSettings:SmtpHost"],
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        ); // El 587 es el puerto estándar para envío de mails.


        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:SenderEmail"],
            _configuration["EmailSettings:SenderPassword"]
        ); // Se autentica con uestro email y contra para poder mandar el mail.


        await smtp.SendAsync(email); // Manda el mail


        await smtp.DisconnectAsync(true); // Cierra la conexión.
    }
    
    public async Task mandarMensajeBienvenidaProfe(string toEmail, string Nombre, string Apellido, string contra)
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
            <p>Esta es tu contraseña: {contra}, podés cambiarla cuando quieras en tu perfil! Estamos emocionados de tenerte con nosotros.</p>
            <img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' />
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();

         
        await smtp.ConnectAsync(
            _configuration["EmailSettings:SmtpHost"],
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        ); // El 587 es el puerto estándar para envío de mails.


        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:SenderEmail"],
            _configuration["EmailSettings:SenderPassword"]
        ); // Se autentica con uestro email y contra para poder mandar el mail.


        await smtp.SendAsync(email); // Manda el mail


        await smtp.DisconnectAsync(true); // Cierra la conexión.
    }

    public async Task mandarMensajeClaseAsignada(string toEmail, string Nombre, string Apellido, Dia dia, TimeOnly hora)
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


        await smtp.ConnectAsync(
            _configuration["EmailSettings:SmtpHost"],
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        ); // El 587 es el puerto estándar para envío de mails.


        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:SenderEmail"],
            _configuration["EmailSettings:SenderPassword"]
        ); // Se autentica con uestro email y contra para poder mandar el mail.


        await smtp.SendAsync(email); // Manda el mail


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

             
            await smtp.ConnectAsync(
                _configuration["EmailSettings:SmtpHost"],
                587,
                MailKit.Security.SecureSocketOptions.StartTls
            ); // El 587 es el puerto estándar para envío de mails.


            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:SenderEmail"],
                _configuration["EmailSettings:SenderPassword"]
            ); // Se autentica con uestro email y contra para poder mandar el mail.


            await smtp.SendAsync(email); // Manda el mail


            await smtp.DisconnectAsync(true); // Cierra la conexión.
        }

    
    
    
    public async Task MandarMensajeTurnoConfirmadoConCupon(string toEmail, string nombre, string apellido, ClaseReal clase)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Te has inscripto correctamente a la clase de "+clase.NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Has utilizado un cupon para confirmar el turno de la clase de {clase.NombreActividad} del dia {clase.Fecha}.</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
        
    }
    
    public async Task MandarMensajeTurnoReservadoConCupon(string toEmail, string nombre, string apellido, ClaseReal clase)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Te has inscripto correctamente a la clase de "+clase.NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Has utilizado un cupon para comprar la clase de {clase.NombreActividad} del dia {clase.Fecha}.</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
        
    }
    
    public async Task MandarMensajeTurnoReservadoCompleto(string toEmail, string nombre, string apellido, ClaseReal clase)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Te has inscripto correctamente a la clase de "+clase.NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Realizaste la reserva completa para la clase de {clase.NombreActividad} del dia {clase.Fecha}.</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
        
    }

    public async Task MandarMensajeTurnoCancelado(string toEmail, string nombre, string apellido, ClaseReal clase)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Se ha cancelado tu turno a la clase de "+clase.NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Cancelaste tu turno a la clase de {clase.NombreActividad} del dia {clase.Fecha}.</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
        
    }
    
    public async Task MandarMensajeConfirmarLista(string toEmail, string nombre, string apellido, String actividad, DateTime fecha)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Confirmar turno en una clase de "+actividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>¡Puedes reservar la clase de {actividad} del dia {fecha}!</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
    
    public async Task MandarMensajeEnlistarse(string toEmail, string nombre, string apellido, int? posicion, ClaseReal clase)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Anotado en la lista de espera en una clase de "+clase.NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Fuiste anotado a la lista de espera para la clase de {clase.NombreActividad} del dia {clase.Fecha}.</p>
            <p>Tu posicion es {posicion}#</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
    
    public async Task MandarMensajeDesenlistarse(string toEmail, string nombre, string apellido, ClaseReal clase)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Ya no estas en la lista de espera en una clase de "+clase.NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Saliste de la lista de espera en la clase de {clase.NombreActividad} del dia {clase.Fecha}.</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
    
    
    
    
    public async Task mandarMensajeClaseEliminada(string toEmail, string Nombre, string Apellido, String actividad)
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
            <h1>Hola {Nombre} {Apellido}, tu clase fue Cancelada!</h1>
            <p>tu clase de {actividad} fue Cancelada, se le acredito un cupon valido por una clase!.</p>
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

    
    
    
    
    public async Task MandarMensajePagoSeniaCorrecto(string toEmail, string nombre, string apellido, List<ClaseReal> clases)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Te has inscripto correctamente a la clase "+clases.First().NombreActividad+"!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Has señado la clase {clases.First().NombreActividad} del dia {clases.First().Fecha}.</p>
            <p>Recuerda terminar de pagar la clase para completar la inscripcion!</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
    
    public async Task MandarMensajePagoRestoCorrecto(string toEmail, string nombre, string apellido, List<ClaseReal> clases)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Has terminado de pagar correctamente las clases";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        var listaHtml = string.Join("", clases.Select(c =>
        $"<li>{c.NombreActividad} - {c.Fecha:dd/MM/yyyy}</li>"));

        
        bodyBuilder.HtmlBody = $@"
        <h1>Hola {nombre} {apellido}!</h1>
        <p>Te has inscripto correctamente a las siguientes clases:</p>
        <ul>
            {listaHtml}
        </ul>
        <p>Este mensaje es automatico. Por favor no responder.</p>
        <center><img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
    ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
    
    
    
    
    public async Task mandarMensajeClaseAsignadaReal(string toEmail, string Nombre, string Apellido, DateTime fecha)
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
            <p>La fecha {fecha}, contamos contigo!.</p>
            <img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' />
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();

         
        await smtp.ConnectAsync(
            _configuration["EmailSettings:SmtpHost"],
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        ); // El 587 es el puerto estándar para envío de mails.


        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:SenderEmail"],
            _configuration["EmailSettings:SenderPassword"]
        ); // Se autentica con uestro email y contra para poder mandar el mail.


        await smtp.SendAsync(email); // Manda el mail


        await smtp.DisconnectAsync(true); // Cierra la conexión.
    }
    
    public async Task mandarMensajeClaseModificadaReal(string toEmail, string Nombre, string Apellido, String actividad, DateTime fecha)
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
            <p>tu clase de {actividad} el {fecha} fue modificada, entra para ver los cambios!.</p>
            <img src=""cid:{image.ContentId}"" alt='Sportify Logo' width='200' />
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();

         
        await smtp.ConnectAsync(
            _configuration["EmailSettings:SmtpHost"],
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        ); // El 587 es el puerto estándar para envío de mails.


        await smtp.AuthenticateAsync(
            _configuration["EmailSettings:SenderEmail"],
            _configuration["EmailSettings:SenderPassword"]
        ); // Se autentica con uestro email y contra para poder mandar el mail.


        await smtp.SendAsync(email); // Manda el mail


        await smtp.DisconnectAsync(true); // Cierra la conexión.
    }
    
    public async Task mandarMensajeClaseEliminadaReal(string toEmail, string Nombre, string Apellido, String actividad, DateTime fecha)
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
            <h1>Hola {Nombre} {Apellido}, tu clase fue Cancelada!</h1>
            <p>tu clase de {actividad} la fecha de {fecha} fue Cancelada, se le acredito un cupon valido por una clase!.</p>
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
    
    public async Task mandarMensajeClaseEliminadaReal2(string toEmail, string Nombre, string Apellido, String actividad, DateTime fecha)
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
            <h1>Hola {Nombre} {Apellido}, tu clase fue Cancelada!</h1>
            <p>tu clase de {actividad} la fecha de {fecha} fue Cancelada, se le devolvera el dinero correspondiente a la clase, por favor pase por la sucursal!.</p>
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

    public async Task MandarMensajeMembresiaComprada(string toEmail, string nombre, string apellido, List<ClaseReal> clases, Membresia membresia)
    {
        Console.WriteLine("entre a membresia comprada");
        var diaEnEspañol = clases.First().Fecha.ToString("dddd", new CultureInfo("es-ES"));
        var mesEnEspañol = clases.First().Fecha.ToString("MMMM", new CultureInfo("es-ES"));
        Console.WriteLine("pase lo de las fechas");
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Has comprado correctamente la membresia para los dias: " + diaEnEspañol + " en el horario: " + clases.First().Fecha.Hour + "!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        Console.WriteLine("llegue al body esto deberia estar en el body: {membresia.Vencimiento}");
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Has comprado la membresia exitosamente.</p>
            <p>Tu membresia sera vigente durante el mes: {mesEnEspañol} en los dias: {diaEnEspañol} y para el horario: {clases.First().Fecha.Hour} </p>
            <p>Tu membresia vencera en la siguiente fecha: {membresia.Vencimiento}</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";
        Console.WriteLine("pase el body");
        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
        Console.WriteLine("termine");
    }
    public async Task MandarMensajeMembresiaRenovada(string toEmail, string nombre, string apellido, List<ClaseReal> clases, Membresia membresia, bool reservoSigMes)
    {
        var diaEnEspañol = clases.First().Fecha.ToString("dddd", new CultureInfo("es-ES"));
        var mesEnEspañol = clases.First().Fecha.ToString("MMMM", new CultureInfo("es-ES"));

        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Has renovado correctamente tu membresia para los dias: " + diaEnEspañol + " en el horario: " + clases.First().Fecha.Hour + "!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        var mesEnEspañolVenci = membresia.Vencimiento.ToString("MMMM", new CultureInfo("es-ES"));
        string mensaje = "No se han reservado las clases del siguiente mes pues Solo se puede reservar 1 mes por delante del mes actual";
        if (reservoSigMes)
        {
            mensaje = "Se han reservado las clases del mes: " + mesEnEspañolVenci;
        }
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Has renovado la membresia exitosamente.</p>
            <p>Tu membresia ahora sera vigente en el mes actual y durante el mes: {mesEnEspañol} en los dias: {diaEnEspañol} y para el horario: {clases.First().Fecha.Hour} </p>
            <p>Tu membresia ahora vencera en la siguiente fecha: {membresia.Vencimiento}</p>
            <p>{mensaje}</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
    public async Task MandarMensajeAsistenciaMarcada(string toEmail, string nombre, string apellido, ClaseReal claseReal)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:SenderEmail"])); 
        email.To.Add(MailboxAddress.Parse(toEmail)); 
        email.Subject = "Has pasado asistencia correctamente para la clase de la fecha: " + claseReal.Fecha + "!";

        var bodyBuilder = new BodyBuilder();
        var rutaLogo = Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "logoSportify.png");
        var image = bodyBuilder.LinkedResources.Add(rutaLogo);
        image.ContentId = MimeUtils.GenerateMessageId();

        
        bodyBuilder.HtmlBody = $@"
            <h1>Hola {nombre} {apellido}!</h1>
            <p>Has pasado asistencia para la clase de la fecha: {claseReal.Fecha}.</p>
            <p>Este mensaje es automatico. Por favor no responder.</p>
            <center><img src="" cid:{image.ContentId}"" alt='Sportify Logo' width='200' ></center>
        ";

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();
        
        await smtp.ConnectAsync(_configuration["EmailSettings:SmtpHost"], 587, MailKit.Security.SecureSocketOptions.StartTls); 
        
        await smtp.AuthenticateAsync(_configuration["EmailSettings:SenderEmail"], _configuration["EmailSettings:SenderPassword"]);
        
        await smtp.SendAsync(email);
        
        await smtp.DisconnectAsync(true);
    }
}
