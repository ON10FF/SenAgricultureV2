namespace SenAgriculture.Views.Dashboard
{
    partial class frmDashboard
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitreForm = new System.Windows.Forms.Label();
            this.btnActualiser = new System.Windows.Forms.Button();
            // Cartes statistiques
            this.pnlClients      = new System.Windows.Forms.Panel();
            this.pnlAgriculteurs = new System.Windows.Forms.Panel();
            this.pnlProduits     = new System.Windows.Forms.Panel();
            this.pnlCommandes    = new System.Windows.Forms.Panel();
            this.pnlVentes       = new System.Windows.Forms.Panel();
            this.pnlStock        = new System.Windows.Forms.Panel();
            // Labels des cartes
            this.lblNbClients      = new System.Windows.Forms.Label();
            this.lblNbAgriculteurs = new System.Windows.Forms.Label();
            this.lblNbProduits     = new System.Windows.Forms.Label();
            this.lblNbCommandes    = new System.Windows.Forms.Label();
            this.lblTotalVentes    = new System.Windows.Forms.Label();
            this.lblStockBas       = new System.Windows.Forms.Label();
            // Grille dernières commandes
            this.dgDernieresCommandes = new System.Windows.Forms.DataGridView();
            this.lblDernieres = new System.Windows.Forms.Label();

            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTitre.Height = 55;
            this.lblTitreForm.Text = "📊  Tableau de Bord — SenAgriculture";
            this.lblTitreForm.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitreForm.ForeColor = System.Drawing.Color.White;
            this.lblTitreForm.Location = new System.Drawing.Point(20, 10); this.lblTitreForm.Size = new System.Drawing.Size(800, 35);
            this.btnActualiser.Text = "🔄 Actualiser"; this.btnActualiser.Location = new System.Drawing.Point(1080, 12); this.btnActualiser.Size = new System.Drawing.Size(120, 32);
            this.btnActualiser.BackColor = System.Drawing.Color.White; this.btnActualiser.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            this.pnlTitre.Controls.Add(this.lblTitreForm); this.pnlTitre.Controls.Add(this.btnActualiser);

            // Créer les 6 cartes de stats
            var cartes = new[] {
                new { Pnl = pnlClients,      Lbl = lblNbClients,      Titre = "👤 Clients",      Couleur = System.Drawing.Color.FromArgb(70, 130, 180),  X = 20,  Y = 75  },
                new { Pnl = pnlAgriculteurs, Lbl = lblNbAgriculteurs, Titre = "🧑‍🌾 Agriculteurs", Couleur = System.Drawing.Color.FromArgb(34, 139, 34),   X = 220, Y = 75  },
                new { Pnl = pnlProduits,     Lbl = lblNbProduits,     Titre = "🌾 Produits",     Couleur = System.Drawing.Color.FromArgb(218, 165, 32),  X = 420, Y = 75  },
                new { Pnl = pnlCommandes,    Lbl = lblNbCommandes,    Titre = "📋 Cmd Validées", Couleur = System.Drawing.Color.FromArgb(106, 90, 205),  X = 620, Y = 75  },
                new { Pnl = pnlVentes,       Lbl = lblTotalVentes,    Titre = "💰 Ventes totales",Couleur = System.Drawing.Color.FromArgb(34, 139, 34),   X = 820, Y = 75  },
                new { Pnl = pnlStock,        Lbl = lblStockBas,       Titre = "📦 Alertes stock", Couleur = System.Drawing.Color.FromArgb(200, 80, 80),   X = 1020,Y = 75  },
            };

            foreach (var c in cartes)
            {
                c.Pnl.BackColor = c.Couleur; c.Pnl.Location = new System.Drawing.Point(c.X, c.Y); c.Pnl.Size = new System.Drawing.Size(180, 100);
                var lblT = new System.Windows.Forms.Label { Text = c.Titre, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.White, Location = new System.Drawing.Point(10, 10), Size = new System.Drawing.Size(160, 20) };
                c.Lbl.Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold); c.Lbl.ForeColor = System.Drawing.Color.White;
                c.Lbl.Location = new System.Drawing.Point(10, 35); c.Lbl.Size = new System.Drawing.Size(160, 50); c.Lbl.Text = "...";
                c.Pnl.Controls.Add(lblT); c.Pnl.Controls.Add(c.Lbl);
                this.Controls.Add(c.Pnl);
            }

            // Grille dernières commandes
            this.lblDernieres.Text = "📋 Dernières commandes";
            this.lblDernieres.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            this.lblDernieres.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.lblDernieres.Location = new System.Drawing.Point(20, 195); this.lblDernieres.Size = new System.Drawing.Size(400, 30);

            ((System.ComponentModel.ISupportInitialize)(this.dgDernieresCommandes)).BeginInit();
            this.dgDernieresCommandes.Location = new System.Drawing.Point(20, 230);
            this.dgDernieresCommandes.Size = new System.Drawing.Size(1160, 350);
            this.dgDernieresCommandes.Name = "dgDernieresCommandes";
            this.dgDernieresCommandes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600); this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Controls.Add(this.pnlTitre); this.Controls.Add(this.lblDernieres); this.Controls.Add(this.dgDernieresCommandes);
            this.Name = "frmDashboard"; this.Text = "Tableau de bord";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDernieresCommandes)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTitre;
        private System.Windows.Forms.Label lblTitreForm, lblNbClients, lblNbAgriculteurs, lblNbProduits;
        private System.Windows.Forms.Label lblNbCommandes, lblTotalVentes, lblStockBas, lblDernieres;
        private System.Windows.Forms.Panel pnlClients, pnlAgriculteurs, pnlProduits, pnlCommandes, pnlVentes, pnlStock;
        private System.Windows.Forms.DataGridView dgDernieresCommandes;
        private System.Windows.Forms.Button btnActualiser;
    }
}
