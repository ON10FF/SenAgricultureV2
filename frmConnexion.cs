using SenAgriculture.Helpers;
using SenAgriculture.Models;
using SenAgriculture.Services;
using SenAgriculture.Views.Auth;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SenAgriculture
{
    public partial class frmConnexion : Form
    {
        public frmConnexion()
        {
            InitializeComponent();
            StyleForm();
        }

        private void StyleForm()
        {
            this.BackColor = Color.FromArgb(245, 250, 245);
            pnlGauche.BackColor = Color.FromArgb(34, 139, 34);
            lblTitre.ForeColor = Color.White;
            lblSousTitre.ForeColor = Color.FromArgb(200, 255, 200);

            btnConnecter.BackColor = Color.FromArgb(34, 139, 34);
            btnConnecter.ForeColor = Color.White;
            btnConnecter.FlatStyle = FlatStyle.Flat;
            btnConnecter.FlatAppearance.BorderSize = 0;
            btnConnecter.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnConnecter.Cursor = Cursors.Hand;

            btnQuitter.BackColor = Color.FromArgb(200, 50, 50);
            btnQuitter.ForeColor = Color.White;
            btnQuitter.FlatStyle = FlatStyle.Flat;
            btnQuitter.FlatAppearance.BorderSize = 0;
            btnQuitter.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnQuitter.Cursor = Cursors.Hand;
        }

        private void btnConnecter_Click(object sender, EventArgs e)
        {
            string identifiant = txtIdentifiant.Text.Trim();
            string motDePasse = txtMotDePasse.Text;

            if (string.IsNullOrEmpty(identifiant) || string.IsNullOrEmpty(motDePasse))
            {
                AfficherErreur("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                btnConnecter.Enabled = false;

                using (var db = new AgricultureContext())
                {
                    // Créer admin par défaut si table vide
                    if (!db.Clients.Any())
                    {
                        db.Clients.Add(new Client
                        {
                            NomCompletPersonne = "Administrateur",
                            IdentifiantPersonne = "admin",
                            MotDePassePersonne = PasswordSecurity.Hasher("Admin@2025"),
                            EmailPersonne = "admin@agriculture.sn",
                            TelPersonne = "771234567",
                            AddressePersonne = "Dakar",
                            ProfessionClient = "Administrateur",
                            DoitChangerMotDePasse = true
                        });
                        db.SaveChanges();
                        Logger.LogInfo("Connexion", "Admin par défaut créé.");
                    }

                    var personne = db.Personnes
                        .FirstOrDefault(p => p.IdentifiantPersonne == identifiant);

                    if (personne == null)
                    {
                        AfficherErreur("Identifiant ou mot de passe incorrect.");
                        txtMotDePasse.Clear();
                        return;
                    }

                    if (!PasswordSecurity.Verifier(motDePasse, personne.MotDePassePersonne))
                    {
                        AfficherErreur("Identifiant ou mot de passe incorrect.");
                        txtMotDePasse.Clear();
                        return;
                    }

                    // Migrer ancien format vers PBKDF2
                    if (PasswordSecurity.NecessiteMigration(personne.MotDePassePersonne))
                    {
                        personne.MotDePassePersonne = PasswordSecurity.Hasher(motDePasse);
                        db.SaveChanges();
                        Logger.LogInfo("Connexion", $"MDP migré PBKDF2 : {identifiant}");
                    }

                    // Changement de mot de passe forcé
                    if (personne.DoitChangerMotDePasse)
                    {
                        var client = db.Clients.Find(personne.IdPersonne);
                        if (client != null)
                        {
                            var frm = new frmChangerMotDePasse(client);
                            frm.Show();
                            this.Hide();
                            return;
                        }
                    }

                    Logger.LogInfo("Connexion", $"Connexion réussie : {identifiant}");
                    var mdi = new frmMDI(personne.NomCompletPersonne);
                    mdi.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                Logger.LogErreur("Connexion", ex);
                AfficherErreur("Erreur de connexion à la base de données.");
            }
            finally
            {
                btnConnecter.Enabled = true;
            }
        }

        private void AfficherErreur(string message)
        {
            lblErreur.Text = message;
            lblErreur.ForeColor = Color.Red;
        }

        private void lnkMotDePasseOublie_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frmMotDePasseOublie().Show();
            this.Hide();
        }

        private void btnQuitter_Click(object sender, EventArgs e) => Application.Exit();

        private void txtMotDePasse_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnConnecter.PerformClick();
        }
    }
}
