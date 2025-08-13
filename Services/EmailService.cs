using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace SmartParking.API.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY")
                      ?? _config["SendGrid:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("SendGrid API key is missing. Please set it as environment variable or in configuration.");
            }

            var client = new SendGridClient(apiKey);

            var from = new EmailAddress("pruthviraj_raut_it@moderncoe.edu.in", "UrbanSpot");
            var to = new EmailAddress(toEmail);

            var plainTextContent = body.Replace("<p>", "").Replace("</p>", "").Replace("<b>", "").Replace("</b>", "");
            var htmlContent = body;

            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

            var response = await client.SendEmailAsync(msg);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Body.ReadAsStringAsync();
                throw new Exception($"Failed to send email. StatusCode: {response.StatusCode}, ResponseBody: {responseBody}");
            }
        }


    }

}