using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    partial class StatistikaForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBasliq;
        private YuvarlaqPanel pnl1, pnl2, pnl3, pnlQraf;
        private XettQrafik qrafikHeftelik;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBasliq = new Label();
            this.pnl1 = new YuvarlaqPanel();
            this.pnl2 = new YuvarlaqPanel();
            this.pnl3 = new YuvarlaqPanel();
            this.pnlQraf = new YuvarlaqPanel();
            this.qrafikHeftelik = new XettQrafik();

            this.SuspendLayout();

            this.lblBasliq.Text = "Statistika və Analitika";
            this.lblBasliq.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Tema.YaziAg;
            this.lblBasliq.Bounds = new Rectangle(10, 10, 450, 40);

            this.pnl1.Bounds = new Rectangle(10, 70, 285, 110);
            this.pnl2.Bounds = new Rectangle(315, 70, 285, 110);
            this.pnl3.Bounds = new Rectangle(620, 70, 290, 110);
            this.pnlQraf.Bounds = new Rectangle(10, 205, 900, 320);

            this.qrafikHeftelik.Bounds = new Rectangle(20, 60, 860, 240);
            this.qrafikHeftelik.Deyerler = new float[] { 40, 65, 55, 82, 70, 90, 76 };
            this.qrafikHeftelik.Etiketler = new string[] { "B.e.", "Ç.a.", "Ç.", "C.a.", "C.", "Ş.", "B." };
            this.pnlQraf.Controls.Add(this.qrafikHeftelik);

            this.BackColor = Tema.ArxaFon;
            this.ClientSize = new Size(925, 650);
            this.Controls.AddRange(new Control[] { this.lblBasliq, this.pnl1, this.pnl2, this.pnl3, this.pnlQraf });
            this.ResumeLayout(false);
        }
    }
}