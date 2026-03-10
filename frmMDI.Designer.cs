namespace SenAgriculture
{
    partial class frmMDI
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.menuStrip1                      = new System.Windows.Forms.MenuStrip();
            this.dashboardToolStripMenuItem      = new System.Windows.Forms.ToolStripMenuItem();
            this.parametresToolStripMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.categorieToolStripMenuItem      = new System.Windows.Forms.ToolStripMenuItem();
            this.produitToolStripMenuItem        = new System.Windows.Forms.ToolStripMenuItem();
            this.lieuxToolStripMenuItem          = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionToolStripMenuItem        = new System.Windows.Forms.ToolStripMenuItem();
            this.clientToolStripMenuItem         = new System.Windows.Forms.ToolStripMenuItem();
            this.agriculteurToolStripMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
            this.facilitateurToolStripMenuItem   = new System.Windows.Forms.ToolStripMenuItem();
            this.cultivateurToolStripMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
            this.stockToolStripMenuItem          = new System.Windows.Forms.ToolStripMenuItem();
            this.commandeToolStripMenuItem       = new System.Windows.Forms.ToolStripMenuItem();
            this.actionToolStripMenuItem         = new System.Windows.Forms.ToolStripMenuItem();
            this.seDeconnecterToolStripMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
            this.quitterToolStripMenuItem        = new System.Windows.Forms.ToolStripMenuItem();
            this.statusBar                       = new System.Windows.Forms.StatusStrip();
            this.lblStatut                       = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.dashboardToolStripMenuItem,
                this.parametresToolStripMenuItem,
                this.gestionToolStripMenuItem,
                this.actionToolStripMenuItem });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1"; this.menuStrip1.Size = new System.Drawing.Size(1200, 28);

            // Dashboard
            this.dashboardToolStripMenuItem.Text = "📊 &Dashboard";
            this.dashboardToolStripMenuItem.Click += new System.EventHandler(this.dashboardToolStripMenuItem_Click);

            // Paramètres
            this.parametresToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.categorieToolStripMenuItem, this.produitToolStripMenuItem, this.lieuxToolStripMenuItem });
            this.parametresToolStripMenuItem.Text = "⚙️ &Paramètres";
            this.categorieToolStripMenuItem.Text  = "📁 Catégories";
            this.categorieToolStripMenuItem.Click += new System.EventHandler(this.categorieToolStripMenuItem_Click);
            this.produitToolStripMenuItem.Text    = "🌾 Produits";
            this.produitToolStripMenuItem.Click   += new System.EventHandler(this.produitToolStripMenuItem_Click);
            this.lieuxToolStripMenuItem.Text      = "📍 Lieux";
            this.lieuxToolStripMenuItem.Click     += new System.EventHandler(this.lieuxToolStripMenuItem_Click);

            // Gestion
            this.gestionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.clientToolStripMenuItem, this.agriculteurToolStripMenuItem,
                this.facilitateurToolStripMenuItem, this.cultivateurToolStripMenuItem,
                this.stockToolStripMenuItem, this.commandeToolStripMenuItem });
            this.gestionToolStripMenuItem.Text = "🗂️ &Gestion";
            this.clientToolStripMenuItem.Text        = "👤 Clients";
            this.clientToolStripMenuItem.Click       += new System.EventHandler(this.clientToolStripMenuItem_Click);
            this.agriculteurToolStripMenuItem.Text   = "🧑‍🌾 Agriculteurs";
            this.agriculteurToolStripMenuItem.Click  += new System.EventHandler(this.agriculteurToolStripMenuItem_Click);
            this.facilitateurToolStripMenuItem.Text  = "🤝 Facilitateurs";
            this.facilitateurToolStripMenuItem.Click += new System.EventHandler(this.facilitateurToolStripMenuItem_Click);
            this.cultivateurToolStripMenuItem.Text   = "🌱 Cultivateurs";
            this.cultivateurToolStripMenuItem.Click  += new System.EventHandler(this.cultivateurToolStripMenuItem_Click);
            this.stockToolStripMenuItem.Text         = "📦 Stock";
            this.stockToolStripMenuItem.Click        += new System.EventHandler(this.stockToolStripMenuItem_Click);
            this.commandeToolStripMenuItem.Text      = "📋 Commandes";
            this.commandeToolStripMenuItem.Click     += new System.EventHandler(this.commandeToolStripMenuItem_Click);

            // Action
            this.actionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.seDeconnecterToolStripMenuItem, this.quitterToolStripMenuItem });
            this.actionToolStripMenuItem.Text = "👤 &Action";
            this.seDeconnecterToolStripMenuItem.Text  = "🚪 Se déconnecter";
            this.seDeconnecterToolStripMenuItem.Click += new System.EventHandler(this.seDeconnecterToolStripMenuItem_Click);
            this.quitterToolStripMenuItem.Text        = "❌ Quitter";
            this.quitterToolStripMenuItem.Click       += new System.EventHandler(this.quitterToolStripMenuItem_Click);

            // StatusBar
            this.statusBar.Items.Add(this.lblStatut);
            this.statusBar.Location = new System.Drawing.Point(0, 560);
            this.statusBar.Name = "statusBar"; this.statusBar.Size = new System.Drawing.Size(1200, 22);
            this.lblStatut.Name = "lblStatut"; this.lblStatut.Text = "";

            // frmMDI
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 582);
            this.Controls.Add(this.menuStrip1); this.Controls.Add(this.statusBar);
            this.IsMdiContainer = true; this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMDI"; this.Text = "SenAgriculture V2";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false); this.menuStrip1.PerformLayout();
            this.statusBar.ResumeLayout(false); this.statusBar.PerformLayout();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parametresToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categorieToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lieuxToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agriculteurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem facilitateurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cultivateurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stockToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem commandeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem seDeconnecterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quitterToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusBar;
        private System.Windows.Forms.ToolStripStatusLabel lblStatut;
    }
}
