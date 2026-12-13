using System;
using System.Configuration;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using GymReservas.Entities;

namespace GymReservas.BL
{
    public class CorreoBL
    {
        /// <summary>Envia el correo de la reserva. Devuelve null si salio bien, o el motivo del fallo.</summary>
        public string EnviarReserva(Reserva r, string accion)
        {
            try
            {
                string host = ConfigurationManager.AppSettings["SmtpHost"];
                if (string.IsNullOrWhiteSpace(host)) return "SMTP no configurado en App.config.";

                int puerto = int.Parse(ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
                string user = ConfigurationManager.AppSettings["SmtpUser"];
                string pass = ConfigurationManager.AppSettings["SmtpPass"];
                string from = ConfigurationManager.AppSettings["SmtpFrom"] ?? user;
                bool ssl = (ConfigurationManager.AppSettings["SmtpSsl"] ?? "true").ToLower() == "true";

                var cultura = new CultureInfo("es-DO");
                string cuerpo =
                    "Hola " + r.Cliente + ",\r\n\r\n" +
                    "Tu reserva ha sido " + accion + ".\r\n\r\n" +
                    "Servicio : " + r.Servicio + "\r\n" +
                    "Fecha    : " + r.FechaHora.ToString("dddd dd 'de' MMMM yyyy", cultura) + "\r\n" +
                    "Hora     : " + r.FechaHora.ToString("hh:mm tt", cultura) + " - " + r.FechaFin.ToString("hh:mm tt", cultura) + "\r\n" +
                    "Duracion : " + r.Duracion + " minutos\r\n" +
                    "Precio   : " + r.Precio.ToString("C2", cultura) + "\r\n" +
                    "Estado   : " + r.Estado + "\r\n\r\n" +
                    "Gracias por preferirnos.\r\nGimnasio";

                using (var msg = new MailMessage(from, r.Correo, "Reserva " + accion + " - " + r.Servicio, cuerpo))
                using (var smtp = new SmtpClient(host, puerto))
                {
                    smtp.EnableSsl = ssl;
                    smtp.Credentials = string.IsNullOrEmpty(user) ? null : new NetworkCredential(user, pass);
                    smtp.Timeout = 10000;
                    smtp.Send(msg);
                }
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
