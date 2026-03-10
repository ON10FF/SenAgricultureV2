namespace SenAgriculture.Views
{
    partial class frmStock
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.pnlGauche = new System.Windows.Forms.Panel();
            this.dgStock = new System.Windows.Forms.DataGridView();
            this.cmbProduit = new System.Windows.Forms.ComboBox();
            this.txtQuantite = new System.Windows.Forms.TextBox();
            this.txtPu = new System.Windows.Forms.TextBox();
            this.dtpDateDispo = new System.Windows.Forms.DateTimePicker();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnEffacer = new System.Windows.Forms.Button();

            this.pnlTitre.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Height = 55;
            this.lblTitre.Text = "📦  Gestion du Stock";
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitre.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

            this.pnlGauche.BackColor = System.Drawing.Color.White;
            this.pnlGauche.Location = new System.Drawing.Point(0, 55);
            this.pnlGauche.Size = new System.Drawing.Size(300, 545);

            var lblProd = new System.Windows.Forms.Label { Text = "Produit *", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(260, 20) };
            this.cmbProduit.Location = new System.Drawing.Point(20, 42); this.cmbProduit.Size = new System.Drawing.Size(260, 28); this.cmbProduit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbProduit.Name = "cmbProduit";

            var lblQte = new System.Windows.Forms.Label { Text = "Quantité *", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(20, 90), Size = new System.Drawing.Size(260, 20) };
            this.txtQuantite.Location = new System.Drawing.Point(20, 112); this.txtQuantite.Size = new System.Drawing.Size(260, 28); this.txtQuantite.Name = "txtQuantite";

            var lblPu = new System.Windows.Forms.Label { Text = "Prix unitaire (FCFA) *", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(20, 160), Size = new System.Drawing.Size(260, 20) };
            this.txtPu.Location = new System.Drawing.Point(20, 182); this.txtPu.Size = new System.Drawing.Size(260, 28); this.txtPu.Name = "txtPu";

            var lblDate = new System.Windows.Forms.Label { Text = "Date disponibilité", Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.FromArgb(34, 139, 34), Location = new System.Drawing.Point(20, 230), Size = new System.Drawing.Size(260, 20) };
            this.dtpDateDispo.Location = new System.Drawing.Point(20, 252); this.dtpDateDispo.Size = new System.Drawing.Size(260, 28); this.dtpDateDispo.Name = "dtpDateDispo";

            this.btnAjouter.Text = "➕ Approvisionner"; this.btnAjouter.Location = new System.Drawing.Point(20, 310); this.btnAjouter.Size = new System.Drawing.Size(260, 38); this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            this.btnSupprimer.Text = "🗑️ Supprimer"; this.btnSupprimer.Location = new System.Drawing.Point(20, 360); this.btnSupprimer.Size = new System.Drawing.Size(260, 38); this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            this.btnEffacer.Text = "🔄 Effacer"; this.btnEffacer.Location = new System.Drawing.Point(20, 410); this.btnEffacer.Size = new System.Drawing.Size(260, 38); this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);

            foreach (var c in new System.Windows.Forms.Control[] { lblProd, cmbProduit, lblQte, txtQuantite, lblPu, txtPu, lblDate, dtpDateDispo, btnAjouter, btnSupprimer, btnEffacer })
                this.pnlGauche.Controls.Add(c);

            this.dgStock.Location = new System.Drawing.Point(310, 65); this.dgStock.Size = new System.Drawing.Size(880, 535); this.dgStock.Name = "dgStock";
            this.dgStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlTitre); this.Controls.Add(this.pnlGauche); this.Controls.Add(this.dgStock);
            this.ControlBox = false; this.Font = new System.Drawing.Font("Segoe UI", 9);
            this.Name = "frmStock"; this.Text = "Stock";
            this.Load += new System.EventHandler(this.frmStock_Load);
        }

        private System.Windows.Forms.Panel pnlTitre; private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel pnlGauche;
        private System.Windows.Forms.ComboBox cmbProduit;
        private System.Windows.Forms.TextBox txtQuantite, txtPu;
        private System.Windows.Forms.DateTimePicker dtpDateDispo;
        private System.Windows.Forms.Button btnAjouter, btnSupprimer, btnEffacer;
        private System.Windows.Forms.DataGridView dgStock;
    }
}
