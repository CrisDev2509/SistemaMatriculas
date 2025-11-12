namespace Application.Common.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendEnrollmentApprovedEmailAsync(string email, string studentName);
    Task SendPaymentConfirmationEmailAsync(string email, string studentName, decimal amount);
}