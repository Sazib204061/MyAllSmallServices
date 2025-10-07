using System.Net;
using System.Net.Mail;
using EmailServices.Interface;

namespace EmailServices.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string body)
        {
            var mail = "your gmail";
            var pw = "your 16 digit password";

            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(mail, pw)
            };

            return client.SendMailAsync(
                new MailMessage(from: mail,
                    to: email,
                    subject: subject,
                    body: body
                    )
            );
        }
    }
}

/*

Instruction:
Solution 1: Enable 2FA and Use App Password (Recommended)
Step 1: Enable 2-Factor Authentication
Go to your Google Account

Navigate to Security

Under "How you sign in to Google," enable 2-Step Verification

Step 2: Generate an App Password
After enabling 2FA, go back to Security

Find App passwords (search for it if not visible)

Select Mail as the app and give it a name like "My App"

Google will generate a 16-character password

Use this password instead of your regular password

*/
