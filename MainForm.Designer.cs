using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlBasliq;
        private Label lblBasliq;
        private Button btnBagla;
        private Button btnBoyut;
        private Button btnKicilt;
        private Panel pnlYan;
        private Label lblLogo;
        private Label lblProqramAdi;
        private YuvarlaqButton btnEsas;
        private YuvarlaqButton btnStatistika;
        private YuvarlaqButton btnCedvel;
        private YuvarlaqButton btnParametrler;
        private YuvarlaqButton btnHaqqinda;
        private Panel pnlMezmun;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBasliq = new Panel();
            this.lblBasliq = new Label();
            this.btnKicilt = new Button();
            this.btnBoyut = new Button();
            this.btnBagla = new Button();
            this.pnlYan = new Panel();
            this.lblLogo = new Label();
            this.lblProqramAdi = new Label();
            this.btnEsas = new YuvarlaqButton();
            this.btnStatistika = new YuvarlaqButton();
            this.btnCedvel = new YuvarlaqButton();
            this.btnParametrler = new YuvarlaqButton();
            this.btnHaqqinda = new YuvarlaqButton();
            this.pnlMezmun = new Panel();

            this.pnlBasliq.SuspendLayout();
            this.pnlYan.SuspendLayout();
            this.SuspendLayout();

            // pnlBasliq
            this.pnlBasliq.BackColor = Color.FromArgb(8, 15, 36);
            this.pnlBasliq.Controls.Add(this.lblBasliq);
            this.pnlBasliq.Controls.Add(this.btnKicilt);
            this.pnlBasliq.Controls.Add(this.btnBoyut);
            this.pnlBasliq.Controls.Add(this.btnBagla);
            this.pnlBasliq.Dock = DockStyle.Top;
            this.pnlBasliq.Height = 36;
            this.pnlBasliq.MouseDown += new MouseEventHandler(this.Basliq_MouseDown);

            // lblBasliq
            this.lblBasliq.Dock = DockStyle.Left;
            this.lblBasliq.Font = new Font("Segoe UI", 9.5F);
            this.lblBasliq.ForeColor = Tema.YaziAg;
            this.lblBasliq.Text = "  Gündəlik Sağlamlıq Proqramı";
            this.lblBasliq.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBasliq.Width = 300;
            this.lblBasliq.MouseDown += new MouseEventHandler(this.Basliq_MouseDown);

            // btnKicilt
            this.btnKicilt.BackColor = Color.Transparent;
            this.btnKicilt.Cursor = Cursors.Hand;
            this.btnKicilt.Dock = DockStyle.Right;
            this.btnKicilt.FlatAppearance.BorderSize = 0;
            this.btnKicilt.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 60, 100);
            this.btnKicilt.FlatStyle = FlatStyle.Flat;
            this.btnKicilt.ForeColor = Tema.YaziAg;
            this.btnKicilt.Text = "—";
            this.btnKicilt.Width = 44;
            this.btnKicilt.Click += new System.EventHandler(this.btnKicilt_Click);

            // btnBoyut
            this.btnBoyut.BackColor = Color.Transparent;
            this.btnBoyut.Cursor = Cursors.Hand;
            this.btnBoyut.Dock = DockStyle.Right;
            this.btnBoyut.FlatAppearance.BorderSize = 0;
            this.btnBoyut.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 60, 100);
            this.btnBoyut.FlatStyle = FlatStyle.Flat;
            this.btnBoyut.ForeColor = Tema.YaziAg;
            this.btnBoyut.Text = "□";
            this.btnBoyut.Width = 44;
            this.btnBoyut.Click += new System.EventHandler(this.btnBoyut_Click);

            // btnBagla
            this.btnBagla.BackColor = Color.Transparent;
            this.btnBagla.Cursor = Cursors.Hand;
            this.btnBagla.Dock = DockStyle.Right;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            this.btnBagla.FlatStyle = FlatStyle.Flat;
            this.btnBagla.ForeColor = Tema.YaziAg;
            this.btnBagla.Text = "✕";
            this.btnBagla.Width = 44;
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);

            // pnlYan
            this.pnlYan.BackColor = Tema.YanPanel;
            this.pnlYan.Controls.Add(this.lblLogo);
            this.pnlYan.Controls.Add(this.lblProqramAdi);
            this.pnlYan.Controls.Add(this.btnEsas);
            this.pnlYan.Controls.Add(this.btnStatistika);
            this.pnlYan.Controls.Add(this.btnCedvel);
            this.pnlYan.Controls.Add(this.btnParametrler);
            this.pnlYan.Controls.Add(this.btnHaqqinda);
            this.pnlYan.Dock = DockStyle.Left;
            this.pnlYan.Width = 225;

            // lblLogo
            this.lblLogo.Font = new Font("Segoe UI Emoji", 36F);
            this.lblLogo.ForeColor = Tema.Mavi;
            this.lblLogo.Location = new Point(0, 20);
            this.lblLogo.Size = new Size(225, 65);
            this.lblLogo.Text = "💙";
            this.lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // lblProqramAdi
            this.lblProqramAdi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblProqramAdi.ForeColor = Tema.YaziAg;
            this.lblProqramAdi.Location = new Point(10, 88);
            this.lblProqramAdi.Size = new Size(205, 48);
            this.lblProqramAdi.Text = "Gündəlik\nSağlamlıq Proqramı";
            this.lblProqramAdi.TextAlign = ContentAlignment.MiddleCenter;

            // Menyu düymələri
            this.btnEsas.Location = new Point(14, 160);
            this.btnEsas.Size = new Size(197, 44);
            this.btnEsas.Text = "🏠   Əsas Səhifə";
            this.btnEsas.Click += new System.EventHandler(this.btnEsas_Click);

            this.btnStatistika.Location = new Point(14, 212);
            this.btnStatistika.Size = new Size(197, 44);
            this.btnStatistika.Text = "📊   Statistika";
            this.btnStatistika.Click += new System.EventHandler(this.btnStatistika_Click);

            this.btnCedvel.Location = new Point(14, 264);
            this.btnCedvel.Size = new Size(197, 44);
            this.btnCedvel.Text = "📅   Cədvəl";
            this.btnCedvel.Click += new System.EventHandler(this.btnCedvel_Click);

            this.btnParametrler.Location = new Point(14, 316);
            this.btnParametrler.Size = new Size(197, 44);
            this.btnParametrler.Text = "⚙   Parametrlər";
            this.btnParametrler.Click += new System.EventHandler(this.btnParametrler_Click);

            this.btnHaqqinda.Location = new Point(14, 368);
            this.btnHaqqinda.Size = new Size(197, 44);
            this.btnHaqqinda.Text = "ℹ   Haqqında";
            this.btnHaqqinda.Click += new System.EventHandler(this.btnHaqqinda_Click);

            // pnlMezmun
            this.pnlMezmun.BackColor = Tema.ArxaFon;
            this.pnlMezmun.Dock = DockStyle.Fill;
            this.pnlMezmun.Padding = new Padding(15);

            // MainForm
            this.BackColor = Tema.ArxaFon;
            this.ClientSize = new Size(1180, 720);
            this.Controls.Add(this.pnlMezmun);
            this.Controls.Add(this.pnlYan);
            this.Controls.Add(this.pnlBasliq);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gündəlik Sağlamlıq Proqramı";

            this.pnlBasliq.ResumeLayout(false);
            this.pnlYan.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}