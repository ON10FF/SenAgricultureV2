using System.Net;
using System.Net.Mail;

namespace SenAgriculture.Services
{
    public static class EmailService
    {
        // ⚠️ À externaliser dans App.config en production
        private const string SMTP_HOST = "smtp.gmail.com";
        private const int SMTP_PORT = 587;
        private const string EMAIL_FROM = "tonapp@gmail.com";
        private const string EMAIL_PASSWORD = "xxxx xxxx xxxx xxxx"; // App Password Gmail

        /// <summary>
        /// Envoie un mot de passe temporaire par email
        /// </summary>
        public static void EnvoyerMotDePasseTemp(string emailDest, string mdpTemp)
        {
            using (var client = new SmtpClient(SMTP_HOST, SMTP_PORT))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(EMAIL_FROM, EMAIL_PASSWORD);

                string corps = $@"
Bonjour,

Vous avez demandé la réinitialisation de votre mot de passe sur SenAgriculture.

Votre mot de passe temporaire est : {mdpTemp}

Connectez-vous et changez-le immédiatement.

Cordialement,
L'équipe SenAgriculture
";
                var message = new MailMessage(
                    from: EMAIL_FROM,
                    to: emailDest,
                    subject: "🌾 SenAgriculture — Mot de passe temporaire",
                    body: corps
                );

                client.Send(message);
            }
        }
    }
}
