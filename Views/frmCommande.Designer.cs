namespace SenAgriculture.Views
{
    partial class frmCommande
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.pnlDroite = new System.Windows.Forms.Panel();
            this.dgCommande = new System.Windows.Forms.DataGridView();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.cmbProduit = new System.Windows.Forms.ComboBox();
            this.txtQte = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnNouvelleCommande = new System.Windows.Forms.Button();
            this.btnAjouterProduit = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();

            // Titre
            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTitre.Height = 55;
            this.lblTitre.Text = "🛒  Gestion des Commandes"; this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White; this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            // Panneau gauche (formulaire)
            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55); this.pnlGauche.Size = new System.Drawing.Size(280, 545);

            var lblClient = new System.Windows.Forms.Label { Text = "Client", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 20), Size = new System.Drawing.Size(250, 20) };
            this.cmbClient.Location = new System.Drawing.Point(15, 42); this.cmbClient.Size = new System.Drawing.Size(250, 28); this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.btnNouvelleCommande.Text = "➕ Nouvelle commande"; this.btnNouvelleCommande.Location = new System.Drawing.Point(15, 80); this.btnNouvelleCommande.Size = new System.Drawing.Size(250, 38); this.btnNouvelleCommande.Click += new System.EventHandler(this.btnNouvelleCommande_Click);

            var sep = new System.Windows.Forms.Label { Text = "── Ajouter un produit ──", Location = new System.Drawing.Point(15, 135), Size = new System.Drawing.Size(250, 20), ForeColor = System.Drawing.Color.Gray, Font = new System.Drawing.Font("Segoe UI", 8) };
            var lblProd = new System.Windows.Forms.Label { Text = "Produit", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 160), Size = new System.Drawing.Size(250, 20) };
            this.cmbProduit.Location = new System.Drawing.Point(15, 182); this.cmbProduit.Size = new System.Drawing.Size(250, 28); this.cmbProduit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            var lblQte = new System.Windows.Forms.Label { Text = "Quantité", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(15, 220), Size = new System.Drawing.Size(250, 20) };
            this.txtQte.Location = new System.Drawing.Point(15, 242); this.txtQte.Size = new System.Drawing.Size(250, 28);
            this.btnAjouterProduit.Text = "➕ Ajouter produit"; this.btnAjouterProduit.Location = new System.Drawing.Point(15, 280); this.btnAjouterProduit.Size = new System.Drawing.Size(250, 38); this.btnAjouterProduit.Click += new System.EventHandler(this.btnAjouterProduit_Click);
            this.btnValider.Text = "✅ Valider commande"; this.btnValider.Location = new System.Drawing.Point(15, 335); this.btnValider.Size = new System.Drawing.Size(250, 38); this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            this.btnSupprimer.Text = "🗑️ Supprimer"; this.btnSupprimer.Location = new System.Drawing.Point(15, 385); this.btnSupprimer.Size = new System.Drawing.Size(250, 38); this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            foreach (var c in new System.Windows.Forms.Control[] { lblClient, cmbClient, btnNouvelleCommande, sep, lblProd, cmbProduit, lblQte, txtQte, btnAjouterProduit, btnValider, btnSupprimer })
                this.pnlGauche.Controls.Add(c);

            // Panneau droite (grilles)
            this.pnlDroite.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlDroite.Location = new System.Drawing.Point(285, 55); this.pnlDroite.Size = new System.Drawing.Size(915, 545);
            this.pnlDroite.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            var lblCmd = new System.Windows.Forms.Label { Text = "Commandes", Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(5, 5), Size = new System.Drawing.Size(200, 25) };
            this.dgCommande.Location = new System.Drawing.Point(5, 30); this.dgCommande.Size = new System.Drawing.Size(900, 220); this.dgCommande.Name = "dgCommande"; this.dgCommande.SelectionChanged += new System.EventHandler(this.dgCommande_SelectionChanged);
            var lblDet = new System.Windows.Forms.Label { Text = "Détails de la commande", Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(5, 260), Size = new System.Drawing.Size(300, 25) };
            this.dgDetails.Location = new System.Drawing.Point(5, 285); this.dgDetails.Size = new System.Drawing.Size(900, 200); this.dgDetails.Name = "dgDetails";
            this.lblTotal.Text = "Total : 0 FCFA"; this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold); this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34); this.lblTotal.Location = new System.Drawing.Point(5, 495); this.lblTotal.Size = new System.Drawing.Size(300, 30);
            foreach (var c in new System.Windows.Forms.Control[] { lblCmd, dgCommande, lblDet, dgDetails, lblTotal })
                this.pnlDroite.Controls.Add(c);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlTitre); this.Controls.Add(this.pnlGauche); this.Controls.Add(this.pnlDroite);
            this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmCommande"; this.Text = "Commandes";
            this.Load += new System.EventHandler(this.frmCommande_Load);
        }

        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche, pnlDroite;
        private System.Windows.Forms.ComboBox cmbClient, cmbProduit;
        private System.Windows.Forms.TextBox txtQte;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnNouvelleCommande, btnAjouterProduit, btnValider, btnSupprimer;
        private System.Windows.Forms.DataGridView dgCommande, dgDetails;
    }
}
