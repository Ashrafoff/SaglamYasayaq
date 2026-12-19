using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    partial class HaqqindaForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblBasliq;
        private YuvarlaqPanel pnl;
        private Label lblAd, lblVersiya, lblMetn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBasliq = new Label();
            this.pnl = new YuvarlaqPanel();
            this.lblAd = new Label();
            this.lblVersiya = new Label();
            this.lblMetn = new Label();
            this.SuspendLayout();

            this.lblBasliq.Text = "Haqqında";
            this.lblBasliq.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Tema.YaziAg;
            this.lblBasliq.Bounds = new Rectangle(10, 10, 450, 40);

            this.pnl.Bounds = new Rectangle(10, 70, 620, 260);

            this.lblAd.Text = "Gündəlik Sağlamlıq Proqramı";
            this.lblAd.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblAd.ForeColor = Tema.Mavi;
            this.lblAd.Bounds = new Rectangle(28, 28, 450, 34);

            this.lblVersiya.Text = "Versiya: 1.0.0";
            this.lblVersiya.Font = new Font("Segoe UI", 10F);
            this.lblVersiya.ForeColor = Tema.YaziSolgun;
            this.lblVersiya.Bounds = new Rectangle(28, 66, 200, 24);

            this.lblMetn.Text = "Bu tətbiq gündəlik addım sayınızı, su istehlakınızı, qidalanma və yuxu rejiminizi\nasandlıqla izləmək üçün hazırlanıb. Bütün interfeys elementləri xüsusi olaraq\nDizaynElementleri.cs faylı üzərində qurulub.";
            this.lblMetn.Font = new Font("Segoe UI", 10.5F);
            this.lblMetn.ForeColor = Tema.YaziAg;
            this.lblMetn.Bounds = new Rectangle(28, 110, 560, 80);

            this.pnl.Controls.AddRange(new Control[] { this.lblAd, this.lblVersiya, this.lblMetn });

            this.BackColor = Tema.ArxaFon;
            this.ClientSize = new Size(925, 650);
            this.Controls.AddRange(new Control[] { this.lblBasliq, this.pnl });
            this.ResumeLayout(false);
        }
    }
}