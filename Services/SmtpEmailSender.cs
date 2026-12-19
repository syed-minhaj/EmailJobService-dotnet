using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
namespace EmailJobService.Email;

public class SmtpEmailSender
{
    public async Task SendAsync(
        string recipient,
        string subject,
        string body)
    {
        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress("EmailDotnet", "minhajsulmuneeb@gmail.com")
        );

        message.To.Add(MailboxAddress.Parse(recipient));

        message.Subject = subject;

        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            "smtp.gmail.com",
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        );

        await smtp.AuthenticateAsync(
            "minhajsulmuneeb@gmail.com",
            Environment.GetEnvironmentVariable("APP_Password") ?? ""
        );

        await smtp.SendAsync(message);

        await smtp.DisconnectAsync(true);
    }
}