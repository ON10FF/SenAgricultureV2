using System;
using System.IO;
using System.Windows.Forms;

namespace SenAgriculture.Helpers
{
    public static class Logger
    {
        private static readonly string DossierLogs = "logs";

        private static string CheminFichier =>
            Path.Combine(DossierLogs, $"log_{DateTime.Now:yyyyMMdd}.txt");

        /// <summary>
        /// Enregistre une erreur dans le fichier de log du jour
        /// </summary>
        public static void LogErreur(string contexte, Exception ex)
        {
            try
            {
                if (!Directory.Exists(DossierLogs))
                    Directory.CreateDirectory(DossierLogs);

                string contenu = $@"
=== ERREUR [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ===
Contexte    : {contexte}
Type        : {ex.GetType().FullName}
Message     : {ex.Message}
Stack trace :
{ex.StackTrace}
================================================
";
                File.AppendAllText(CheminFichier, contenu);
            }
            catch
            {
                // Ne pas planter si le logging échoue
            }
        }

        /// <summary>
        /// Enregistre un message d'information
        /// </summary>
        public static void LogInfo(string contexte, string message)
        {
            try
            {
                if (!Directory.Exists(DossierLogs))
                    Directory.CreateDirectory(DossierLogs);

                string contenu = $"[INFO]  [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {contexte} : {message}{Environment.NewLine}";
                File.AppendAllText(CheminFichier, contenu);
            }
            catch { }
        }

        /// <summary>
        /// Ouvre le dossier logs dans l'explorateur Windows
        /// </summary>
        public static void OuvrirDossierLogs()
        {
            try
            {
                if (!Directory.Exists(DossierLogs))
                    Directory.CreateDirectory(DossierLogs);

                System.Diagnostics.Process.Start("explorer.exe",
                    Path.GetFullPath(DossierLogs));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'ouvrir le dossier logs : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
