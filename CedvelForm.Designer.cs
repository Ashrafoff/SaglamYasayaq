using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    partial class CedvelForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBasliq;
        private YuvarlaqPanel pnlCedvel;
        private DataGridView dgvCedvel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBasliq = new Label();
            this.pnlCedvel = new YuvarlaqPanel();
            this.dgvCedvel = new DataGridView();
            this.SuspendLayout();

            this.lblBasliq.Text = "Gündəlik Cədvəl";
            this.lblBasliq.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Tema.YaziAg;
            this.lblBasliq.Bounds = new Rectangle(10, 10, 450, 40);

            this.pnlCedvel.Bounds = new Rectangle(10, 70, 900, 500);

            this.dgvCedvel.Bounds = new Rectangle(20, 20, 860, 460);
            this.dgvCedvel.BackgroundColor = Tema.KartFon;
            this.dgvCedvel.BorderStyle = BorderStyle.None;
            this.dgvCedvel.RowHeadersVisible = false;
            this.dgvCedvel.AllowUserToAddRows = false;
            this.dgvCedvel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCedvel.EnableHeadersVisualStyles = false;
            this.dgvCedvel.GridColor = Color.FromArgb(35, 55, 100);
            this.dgvCedvel.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Tema.KartFon,
                ForeColor = Tema.YaziAg,
                SelectionBackColor = Tema.AktivButton,
                Font = new Font("Segoe UI", 10F)
            };
            this.dgvCedvel.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(24, 44, 88),
                ForeColor = Tema.YaziAg,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
            };

            this.pnlCedvel.Controls.Add(this.dgvCedvel);

            this.BackColor = Tema.ArxaFon;
            this.ClientSize = new Size(925, 650);
            this.Controls.AddRange(new Control[] { this.lblBasliq, this.pnlCedvel });
            this.ResumeLayout(false);
        }
    }
}