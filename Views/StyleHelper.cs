using System.Drawing;
using System.Windows.Forms;

namespace SenAgriculture.Views
{
    public static class StyleHelper
    {
        public static Color VertPrincipal = Color.FromArgb(34, 139, 34);
        public static Color VertClair = Color.FromArgb(240, 255, 240);
        public static Color VertFonce = Color.FromArgb(20, 100, 20);
        public static Color Rouge = Color.FromArgb(200, 50, 50);
        public static Color Blanc = Color.White;
        public static Color GrisClair = Color.FromArgb(245, 245, 245);

        public static void StylerBouton(Button btn, Color couleur)
        {
            btn.BackColor = couleur;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        public static void StylerDataGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 139, 34);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 255, 245);
            dgv.RowTemplate.Height = 30;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
        }

        public static Panel CreerPanelTitre(string titre, int largeur)
        {
            Panel pnl = new Panel
            {
                BackColor = Color.FromArgb(34, 139, 34),
                Height = 55,
                Width = largeur,
                Location = new System.Drawing.Point(0, 0),
                Dock = DockStyle.Top
            };
            Label lbl = new Label
            {
                Text = titre,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new System.Drawing.Size(largeur, 55),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            pnl.Controls.Add(lbl);
            return pnl;
        }
    }
}
