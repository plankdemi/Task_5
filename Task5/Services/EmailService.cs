using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Task5.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendRegistrationEmailAsync(string toEmail, string userName)
        {
            var emailSettings = _config.GetSection("EmailSettings");

            var senderName = emailSettings["SenderName"];
            var senderEmail = emailSettings["SenderEmail"];
            var smtpServer = emailSettings["SmtpServer"];
            var port = emailSettings["Port"];
            var password = emailSettings["Password"];

            Console.WriteLine("[DEBUG] SenderEmail = " + senderEmail);
            Console.WriteLine("[DEBUG] SenderName = " + senderName);

            if (string.IsNullOrWhiteSpace(senderEmail))
                throw new InvalidOperationException("Sender email missing from configuration.");
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Recipient email cannot be null or empty.", nameof(toEmail));

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress(userName, toEmail));
            message.Subject = "Welcome to Task5";

            message.Body = new TextPart("html")
            {
                Text = $@"
                    <h2>Hello, {userName}!</h2>
                    <p>Thank you for registering at Task5.</p>
                    <p><a href='http://task5.runasp.net/Register/VerifyEmail?email={toEmail}'>Click here to verify your email</a></p>
                "
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpServer, int.Parse(port), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
