using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    partial class ParametrlerForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBasliq;
        private YuvarlaqPanel pnl;
        private NumericUpDown numAddim, numSu, numQida, numYuxu;
        private YuvarlaqButton btnYadda;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBasliq = new Label();
            this.pnl = new YuvarlaqPanel();
            this.numAddim = new NumericUpDown();
            this.numSu = new NumericUpDown();
            this.numQida = new NumericUpDown();
            this.numYuxu = new NumericUpDown();
            this.btnYadda = new YuvarlaqButton();
            this.SuspendLayout();

            this.lblBasliq.Text = "Parametrlər və Hədəflər";
            this.lblBasliq.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Tema.YaziAg;
            this.lblBasliq.Bounds = new Rectangle(10, 10, 450, 40);

            this.pnl.Bounds = new Rectangle(10, 70, 560, 360);

            SaheHazirla("Gündəlik Addım Hədəfi:", this.numAddim, 8000, 35);
            SaheHazirla("Gündəlik Su Hədəfi (stəkan):", this.numSu, 8, 95);
            SaheHazirla("Gündəlik Qidalanma Sayı:", this.numQida, 3, 155);
            SaheHazirla("Gündəlik Yuxu Hədəfi (saat):", this.numYuxu, 8, 215);

            this.btnYadda.Text = "Yadda saxla";
            this.btnYadda.Bounds = new Rectangle(30, 285, 160, 42);
            this.btnYadda.NormalReng = Tema.AktivButton;
            this.btnYadda.HoverReng = Color.FromArgb(29, 78, 216);
            this.btnYadda.TextAlign = ContentAlignment.MiddleCenter;
            this.btnYadda.Padding = new Padding(0);
            this.btnYadda.Click += new System.EventHandler(this.btnYadda_Click);
            this.pnl.Controls.Add(this.btnYadda);

            this.BackColor = Tema.ArxaFon;
            this.ClientSize = new Size(925, 650);
            this.Controls.AddRange(new Control[] { this.lblBasliq, this.pnl });
            this.ResumeLayout(false);
        }

        private void SaheHazirla(string ad, NumericUpDown num, int deyer, int y)
        {
            this.pnl.Controls.Add(new Label { Text = ad, ForeColor = Tema.YaziAg, Font = new Font("Segoe UI", 10.5F), Bounds = new Rectangle(30, y, 250, 28) });
            num.Bounds = new Rectangle(310, y, 180, 30);
            num.Maximum = 50000;
            num.Value = deyer;
            num.BackColor = Color.FromArgb(24, 44, 88);
            num.ForeColor = Tema.YaziAg;
            num.Font = new Font("Segoe UI", 10.5F);
            this.pnl.Controls.Add(num);
        }
    }
}