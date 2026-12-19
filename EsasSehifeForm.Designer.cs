using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    partial class EsasSehifeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblSalam, lblAlt, lblTarix;
        private YuvarlaqPanel pnlTarix;
        private YuvarlaqPanel pnlAddim, pnlSu, pnlQida, pnlYuxu;
        private YuvarlaqPanel pnlIrelileyis, pnlPlan, pnlUnutma, pnlQrafik;
        private DaireviProgress dairevi;
        private YuvarlaqButton btnHamisi;
        private CheckBox chkSu, chkGezinti, chkQida, chkYuxu, chkStress;
        private XettQrafik qrafik;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblSalam = new Label();
            this.lblAlt = new Label();
            this.pnlTarix = new YuvarlaqPanel();
            this.lblTarix = new Label();
            this.pnlAddim = new YuvarlaqPanel();
            this.pnlSu = new YuvarlaqPanel();
            this.pnlQida = new YuvarlaqPanel();
            this.pnlYuxu = new YuvarlaqPanel();
            this.pnlIrelileyis = new YuvarlaqPanel();
            this.dairevi = new DaireviProgress();
            this.pnlPlan = new YuvarlaqPanel();
            this.btnHamisi = new YuvarlaqButton();
            this.chkSu = new CheckBox();
            this.chkGezinti = new CheckBox();
            this.chkQida = new CheckBox();
            this.chkYuxu = new CheckBox();
            this.chkStress = new CheckBox();
            this.pnlUnutma = new YuvarlaqPanel();
            this.pnlQrafik = new YuvarlaqPanel();
            this.qrafik = new XettQrafik();

            this.SuspendLayout();

            // Salamlama
            this.lblSalam.Text = "Salam, istifadəçi!";
            this.lblSalam.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblSalam.ForeColor = Tema.YaziAg;
            this.lblSalam.Bounds = new Rectangle(10, 8, 450, 42);

            this.lblAlt.Text = "Daha sağlam bir həyat üçün bu gün də özünü unutma!";
            this.lblAlt.Font = new Font("Segoe UI", 10F);
            this.lblAlt.ForeColor = Tema.YaziSolgun;
            this.lblAlt.Bounds = new Rectangle(12, 50, 480, 24);

            // Tarix
            this.pnlTarix.Bounds = new Rectangle(640, 14, 270, 46);
            this.pnlTarix.KuncRadiusu = 12;
            this.lblTarix.Dock = DockStyle.Fill;
            this.lblTarix.Font = new Font("Segoe UI", 9.5F);
            this.lblTarix.ForeColor = Tema.YaziAg;
            this.lblTarix.TextAlign = ContentAlignment.MiddleCenter;
            this.pnlTarix.Controls.Add(this.lblTarix);

            // KPI Kartları
            this.pnlAddim.Bounds = new Rectangle(10, 92, 215, 118);
            this.pnlAddim.BaslangicReng = Color.FromArgb(18, 48, 92);
            this.pnlAddim.SonReng = Tema.KartFon;

            this.pnlSu.Bounds = new Rectangle(240, 92, 215, 118);
            this.pnlSu.BaslangicReng = Color.FromArgb(16, 44, 88);
            this.pnlSu.SonReng = Tema.KartFon;

            this.pnlQida.Bounds = new Rectangle(470, 92, 215, 118);
            this.pnlQida.BaslangicReng = Color.FromArgb(65, 50, 45);
            this.pnlQida.SonReng = Tema.KartFon;

            this.pnlYuxu.Bounds = new Rectangle(700, 92, 210, 118);
            this.pnlYuxu.BaslangicReng = Color.FromArgb(46, 30, 86);
            this.pnlYuxu.SonReng = Tema.KartFon;

            // İrəliləyiş Kartı
            this.pnlIrelileyis.Bounds = new Rectangle(10, 228, 445, 245);
            this.dairevi.Bounds = new Rectangle(24, 58, 165, 165);
            this.dairevi.Faiz = 52;
            this.pnlIrelileyis.Controls.Add(this.dairevi);

            // Günün Planı Kartı
            this.pnlPlan.Bounds = new Rectangle(470, 228, 440, 245);
            this.btnHamisi.Text = "✓ Hamısını Seç";
            this.btnHamisi.Font = new Font("Segoe UI", 9F);
            this.btnHamisi.Bounds = new Rectangle(295, 14, 125, 32);
            this.btnHamisi.NormalReng = Color.FromArgb(26, 48, 92);
            this.btnHamisi.HoverReng = Tema.AktivButton;
            this.btnHamisi.TextAlign = ContentAlignment.MiddleCenter;
            this.btnHamisi.Padding = new Padding(0);
            this.btnHamisi.Click += new System.EventHandler(this.btnHamisi_Click);

            this.chkSu.Text = "  8 stəkan su içmək";
            this.chkSu.Bounds = new Rectangle(22, 58, 390, 28);
            this.chkSu.Checked = true;

            this.chkGezinti.Text = "  30 dəqiqə gəzmək";
            this.chkGezinti.Bounds = new Rectangle(22, 93, 390, 28);
            this.chkGezinti.Checked = true;

            this.chkQida.Text = "  Sağlam qidalanmaq";
            this.chkQida.Bounds = new Rectangle(22, 128, 390, 28);

            this.chkYuxu.Text = "  Vaxtında yatmaq";
            this.chkYuxu.Bounds = new Rectangle(22, 163, 390, 28);

            this.chkStress.Text = "  Stressdən uzaq durmaq";
            this.chkStress.Bounds = new Rectangle(22, 198, 390, 28);

            CheckBox[] chks = { chkSu, chkGezinti, chkQida, chkYuxu, chkStress };
            foreach (var c in chks)
            {
                c.ForeColor = Tema.YaziAg;
                c.Font = new Font("Segoe UI", 10.5F);
                c.Cursor = Cursors.Hand;
                c.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);
                this.pnlPlan.Controls.Add(c);
            }
            this.pnlPlan.Controls.Add(this.btnHamisi);

            // Unutma Kartı
            this.pnlUnutma.Bounds = new Rectangle(10, 490, 445, 130);

            // Qrafik Kartı
            this.pnlQrafik.Bounds = new Rectangle(470, 490, 440, 130);
            this.qrafik.Bounds = new Rectangle(14, 30, 412, 92);
            this.pnlQrafik.Controls.Add(this.qrafik);

            // Form
            this.BackColor = Tema.ArxaFon;
            this.DoubleBuffered = true;
            this.ClientSize = new Size(925, 650);
            this.Controls.AddRange(new Control[]
            {
                this.lblSalam, this.lblAlt, this.pnlTarix,
                this.pnlAddim, this.pnlSu, this.pnlQida, this.pnlYuxu,
                this.pnlIrelileyis, this.pnlPlan, this.pnlUnutma, this.pnlQrafik
            });
            this.ResumeLayout(false);
        }
    }
}