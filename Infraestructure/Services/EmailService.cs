using Application.Common.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Infraestructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            _configuration["Email:FromName"],
            _configuration["Email:FromAddress"]));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(
            _configuration["Email:SmtpServer"],
            int.Parse(_configuration["Email:Port"]!),
            SecureSocketOptions.StartTls);

        await client.AuthenticateAsync(
            _configuration["Email:Username"],
            _configuration["Email:Password"]);

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendEnrollmentApprovedEmailAsync(string email, string studentName)
    {
        var subject = "Matrícula Aprobada";
        var body = $@"
            <h2>¡Matrícula Aprobada!</h2>
            <p>Estimado padre/madre de familia,</p>
            <p>Nos complace informarle que la matrícula de <strong>{studentName}</strong> ha sido aprobada.</p>
            <p>Saludos cordiales,<br/>Sistema de Matrículas</p>";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPaymentConfirmationEmailAsync(string email, string studentName, decimal amount)
    {
        var subject = "Confirmación de Pago";
        var body = $@"
            <h2>Pago Confirmado</h2>
            <p>Estimado padre/madre de familia,</p>
            <p>Hemos recibido su pago de <strong>S/ {amount:F2}</strong> por la matrícula de <strong>{studentName}</strong>.</p>
            <p>Gracias por su pago puntual.</p>
            <p>Saludos cordiales,<br/>Sistema de Matrículas</p>";

        await SendEmailAsync(email, subject, body);
    }
}