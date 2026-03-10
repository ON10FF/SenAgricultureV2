using SenAgriculture.Views;
using SenAgriculture.Views.Dashboard;
using SenAgriculture.Views.Personnes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SenAgriculture
{
    public partial class frmMDI : Form
    {
        private string _nomUtilisateur;

        public frmMDI(string nomUtilisateur = "Administrateur")
        {
            InitializeComponent();
            _nomUtilisateur = nomUtilisateur;
            StyleForm();
        }

        private void StyleForm()
        {
            this.Text = $"SenAgriculture V2 — {_nomUtilisateur}";
            menuStrip1.BackColor = Color.FromArgb(34, 139, 34);
            menuStrip1.ForeColor = Color.White;
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.ForeColor = Color.White;
                item.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            statusBar.BackColor = Color.FromArgb(34, 139, 34);
            statusBar.ForeColor = Color.White;
            lblStatut.Text = $"  Connecté : {_nomUtilisateur}   |   {DateTime.Now:dd/MM/yyyy HH:mm}";
        }

        // Ouvre un formulaire en MDI maximisé (singleton : ferme l'ancien)
        private void OuvrirForm(Form f)
        {
            foreach (Form child in this.MdiChildren) child.Close();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        // ─── Menus ────────────────────────────────────────────────────────

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmDashboard());

        private void categorieToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmCategorie());

        private void produitToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmProduit());

        private void clientToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmClient());

        private void agriculteurToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmAgriculteur());

        private void facilitateurToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmFacilitateur());

        private void cultivateurToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmCultivateur());

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmStock());

        private void commandeToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmCommande());

        private void lieuxToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmLieu());

        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmConnexion().Show();
            this.Close();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
            => Application.Exit();
    }
}
