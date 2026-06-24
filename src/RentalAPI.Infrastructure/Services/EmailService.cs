using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace RentalAPI.Infrastructure.Services;

public interface IEmailService
{
    Task SendAsync(string toEmail, string toName, string subject, string htmlBody);
}

public class SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task SendAsync(string toEmail, string toName, string subject, string htmlBody)
    {
        var host     = config["Smtp:Host"]     ?? "smtp.gmail.com";
        var port     = int.Parse(config["Smtp:Port"] ?? "587");
        var user     = config["Smtp:User"]     ?? "";
        var pass     = config["Smtp:Password"] ?? "";
        var fromName = config["Smtp:FromName"] ?? "RentaKey";

        try
        {
            using var client = new SmtpClient(host, port)
            {
                EnableSsl   = true,
                Credentials = new NetworkCredential(user, pass)
            };
            var msg = new MailMessage
            {
                From       = new MailAddress(user, fromName),
                Subject    = subject,
                Body       = htmlBody,
                IsBodyHtml = true
            };
            msg.To.Add(new MailAddress(toEmail, toName));
            await client.SendMailAsync(msg);
            logger.LogInformation("Email sent to {Email} | Subject: {Subject}", toEmail, subject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {Email}", toEmail);
        }
    }
}
