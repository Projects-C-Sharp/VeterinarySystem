using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using VeterinarySystem.Core.Entities;

namespace VeterinarySystem.Application.Services
{
    public class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string FromName { get; set; } = "VetSystem";
        public bool EnableSsl { get; set; } = true;
    }

    public class EmailService
    {
        private readonly SmtpSettings _smtp;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<SmtpSettings> smtpOptions, ILogger<EmailService> logger)
        {
            _smtp = smtpOptions.Value;
            _logger = logger;
        }

        public async Task SendAppointmentCreatedAsync(Appointment appointment)
        {
            var subject = $"Appointment Confirmed - {appointment.Pet?.Name ?? "your pet"}";
            var body = $"""
                <h2>Appointment Confirmed</h2>
                <p>Dear {appointment.Owner?.Name},</p>
                <p>Your appointment has been successfully scheduled.</p>
                <ul>
                    <li><strong>Pet:</strong> {appointment.Pet?.Name}</li>
                    <li><strong>Veterinarian:</strong> {appointment.Veterinarian?.Name}</li>
                    <li><strong>Date:</strong> {appointment.Date:dd/MM/yyyy}</li>
                    <li><strong>Time:</strong> {appointment.StartTime:hh\\:mm} - {appointment.EndTime:hh\\:mm}</li>
                </ul>
                <p>Please arrive 10 minutes early.</p>
                """;

            await SendAsync(appointment.Owner?.Email ?? "", subject, body);
        }

        public async Task SendAppointmentCancelledAsync(Appointment appointment)
        {
            var subject = $"Appointment Cancelled - {appointment.Pet?.Name ?? "your pet"}";
            var body = $"""
                <h2>Appointment Cancelled</h2>
                <p>Dear {appointment.Owner?.Name},</p>
                <p>Your appointment on <strong>{appointment.Date:dd/MM/yyyy}</strong> at 
                   <strong>{appointment.StartTime:hh\\:mm}</strong> has been cancelled.</p>
                <p>Please contact us to reschedule.</p>
                """;

            await SendAsync(appointment.Owner?.Email ?? "", subject, body);
        }

        public async Task SendTreatmentAssignedAsync(Appointment appointment, Treatment treatment)
        {
            var subject = $"Treatment Registered - {appointment.Pet?.Name}";
            var body = $"""
                <h2>Treatment Registered</h2>
                <p>Dear {appointment.Owner?.Name},</p>
                <p>A treatment has been registered for <strong>{appointment.Pet?.Name}</strong>.</p>
                <p><strong>Diagnosis:</strong> {treatment.Diagnosis}</p>
                <p><strong>Observations:</strong> {treatment.Observations}</p>
                <p>Please follow the veterinarian's instructions carefully.</p>
                """;

            await SendAsync(appointment.Owner?.Email ?? "", subject, body);
        }

        private async Task SendAsync(string to, string subject, string htmlBody)
        {
            if (string.IsNullOrEmpty(to))
            {
                _logger.LogWarning("Email not sent: recipient address is empty.");
                return;
            }

            try
            {
                using var client = new SmtpClient(_smtp.Host, _smtp.Port)
                {
                    Credentials = new NetworkCredential(_smtp.Username, _smtp.Password),
                    EnableSsl = _smtp.EnableSsl
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_smtp.FromAddress, _smtp.FromName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                message.To.Add(to);

                await client.SendMailAsync(message);
                _logger.LogInformation("Email sent to {To}: {Subject}", to, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", to);
                // Non-critical: log and continue
            }
        }
    }
}
