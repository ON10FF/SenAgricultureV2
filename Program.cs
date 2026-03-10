using SenAgriculture.Helpers;
using SenAgriculture.Migrations;
using System;
using System.Data.Entity.Migrations;
using System.Windows.Forms;

namespace SenAgriculture
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Gestionnaires globaux d'exceptions non gérées
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                Logger.LogErreur("Exception non gérée (UI Thread)", e.Exception);
                MessageBox.Show("Erreur inattendue :\n" + e.Exception.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Logger.LogErreur("UnhandledException",
                    e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString()));
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Migrations EF6 automatiques au démarrage
            try
            {
                var migrator = new DbMigrator(new Configuration());
                migrator.Update();
                Logger.LogInfo("Démarrage", "Migrations appliquées avec succès.");
            }
            catch (Exception ex)
            {
                Logger.LogErreur("Migrations au démarrage", ex);
                var rep = MessageBox.Show(
                    "⚠️ Impossible de se connecter à la base de données.\n\n" +
                    ex.Message + "\n\n" +
                    "Vérifiez que PostgreSQL est démarré.\n\n" +
                    "Voulez-vous continuer quand même ?",
                    "Erreur de connexion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rep == DialogResult.No) return;
            }

            Application.Run(new frmConnexion());
        }
    }
}
