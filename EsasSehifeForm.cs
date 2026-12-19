using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    public partial class EsasSehifeForm : Form
    {
        private CheckBox[] planlar;

        private YuvarlaqProgressBar barAddim, barSu, barQida, barYuxu;
        private Label lblAddimFaiz, lblSuFaiz, lblQidaFaiz, lblYuxuFaiz;

        public EsasSehifeForm()
        {
            InitializeComponent();
            planlar = new[] { chkSu, chkGezinti, chkQida, chkYuxu, chkStress };
            lblTarix.Text = "📅  " + DateTime.Now.ToString("dd MMMM yyyy, dddd");
            lblTarix.BackColor = Color.Transparent;

            IrelileyisDoldur();

            barAddim = KartDoldur(pnlAddim, "👟", "Addım", Hedefler.AddimDeyer, Hedefler.AddimHedef, $"/ {Hedefler.AddimHedef}", Tema.Mavi, (yeni) =>
            {
                Hedefler.AddimDeyer = yeni;
                chkGezinti.Checked = Hedefler.AddimHedef > 0 && yeni >= Hedefler.AddimHedef;
                FaizleriYenile();
            });

            barSu = KartDoldur(pnlSu, "💧", "Su", Hedefler.SuDeyer, Hedefler.SuHedef, $"/ {Hedefler.SuHedef} stəkan", Color.FromArgb(59, 130, 246), (yeni) =>
            {
                Hedefler.SuDeyer = yeni;
                chkSu.Checked = Hedefler.SuHedef > 0 && yeni >= Hedefler.SuHedef;
                FaizleriYenile();
            });

            barQida = KartDoldur(pnlQida, "🍴", "Qidalanma", Hedefler.QidaDeyer, Hedefler.QidaHedef, $"/ {Hedefler.QidaHedef}", Tema.Sari, (yeni) =>
            {
                Hedefler.QidaDeyer = yeni;
                chkQida.Checked = Hedefler.QidaHedef > 0 && yeni >= Hedefler.QidaHedef;
                FaizleriYenile();
            });

            barYuxu = KartDoldur(pnlYuxu, "🛏", "Yuxu", Hedefler.YuxuDeyer, Hedefler.YuxuHedef, $"/ {Hedefler.YuxuHedef} saat", Tema.Benovseyi, (yeni) =>
            {
                Hedefler.YuxuDeyer = yeni;
                chkYuxu.Checked = Hedefler.YuxuHedef > 0 && yeni >= Hedefler.YuxuHedef;
                FaizleriYenile();
            });

            PlanBasliqElaveEt();
            UnutmaDoldur();
            QrafikBasliqElaveEt();

            // Form açılarkən mövcud dəyərlərə görə xanaları yoxla
            chkGezinti.Checked = Hedefler.AddimHedef > 0 && Hedefler.AddimDeyer >= Hedefler.AddimHedef;
            chkSu.Checked = Hedefler.SuHedef > 0 && Hedefler.SuDeyer >= Hedefler.SuHedef;
            chkQida.Checked = Hedefler.QidaHedef > 0 && Hedefler.QidaDeyer >= Hedefler.QidaHedef;
            chkYuxu.Checked = Hedefler.YuxuHedef > 0 && Hedefler.YuxuDeyer >= Hedefler.YuxuHedef;

            FaizleriYenile();
            Plan_CheckedChanged(this, EventArgs.Empty);
        }

        private YuvarlaqProgressBar KartDoldur(YuvarlaqPanel kart, string ikon, string ad, double baslangicDeyer, double hedef, string hedefMetn, Color reng, Action<double> deyerDeyisdi)
        {
            Label lblIkon = new Label
            {
                Text = ikon,
                Font = new Font("Segoe UI Emoji", 18F),
                ForeColor = reng,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(14, 14, 38, 36)
            };

            Label lblAd = new Label
            {
                Text = ad,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Tema.YaziAg,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(56, 20, 120, 26)
            };

            Label lblHedef = new Label
            {
                Text = hedefMetn,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Tema.YaziSolgun,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(100, 64, 105, 24)
            };

            Label lblDeyer = new Label
            {
                Text = baslangicDeyer.ToString(),
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Tema.YaziAg,
                BackColor = Color.Transparent,
                Bounds = new Rectangle(16, 54, 82, 36),
                Cursor = Cursors.Hand
            };

            TextBox txtDeyer = new TextBox
            {
                Text = baslangicDeyer.ToString(),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Tema.YaziAg,
                BackColor = Color.FromArgb(24, 44, 88),
                BorderStyle = BorderStyle.FixedSingle,
                Bounds = new Rectangle(16, 56, 78, 32),
                Visible = false
            };

            YuvarlaqProgressBar bar = new YuvarlaqProgressBar
            {
                Bounds = new Rectangle(16, 94, kart.Width - 32, 9),
                Deyer = hedef > 0 ? (int)Math.Min(100, Math.Round(baslangicDeyer * 100 / hedef)) : 0,
                DoluReng = reng
            };

            lblDeyer.Click += (s, e) =>
            {
                lblDeyer.Visible = false;
                txtDeyer.Text = lblDeyer.Text;
                txtDeyer.Visible = true;
                txtDeyer.Focus();
                txtDeyer.SelectAll();
            };

            Action tesdiqle = () =>
            {
                if (double.TryParse(txtDeyer.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double yeni) && yeni >= 0)
                {
                    lblDeyer.Text = yeni.ToString();
                    bar.Deyer = hedef > 0 ? (int)Math.Min(100, Math.Round(yeni * 100 / hedef)) : 0;
                    deyerDeyisdi(yeni);
                }
                txtDeyer.Visible = false;
                lblDeyer.Visible = true;
            };

            txtDeyer.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    tesdiqle();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    txtDeyer.Visible = false;
                    lblDeyer.Visible = true;
                }
            };
            txtDeyer.Leave += (s, e) => tesdiqle();

            kart.Controls.AddRange(new Control[] { lblIkon, lblAd, lblDeyer, txtDeyer, lblHedef, bar });
            return bar;
        }

        private void IrelileyisDoldur()
        {
            pnlIrelileyis.Controls.Add(new Label { Text = "📊  İrəliləyiş", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Tema.YaziAg, BackColor = Color.Transparent, Bounds = new Rectangle(18, 14, 200, 30) });
            pnlIrelileyis.Controls.Add(new Panel { Bounds = new Rectangle(215, 62, 1, 155), BackColor = Color.FromArgb(45, 65, 110) });

            lblAddimFaiz = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Tema.Mavi, BackColor = Color.Transparent, Bounds = new Rectangle(238, 66, 185, 26) };
            lblSuFaiz = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(59, 130, 246), BackColor = Color.Transparent, Bounds = new Rectangle(238, 106, 185, 26) };
            lblQidaFaiz = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Tema.Sari, BackColor = Color.Transparent, Bounds = new Rectangle(238, 146, 185, 26) };
            lblYuxuFaiz = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Tema.Benovseyi, BackColor = Color.Transparent, Bounds = new Rectangle(238, 186, 185, 26) };

            pnlIrelileyis.Controls.AddRange(new Control[] { lblAddimFaiz, lblSuFaiz, lblQidaFaiz, lblYuxuFaiz });
        }

        private void FaizleriYenile()
        {
            int fAddim = Hedefler.AddimHedef > 0 ? (int)Math.Min(100, Math.Round(Hedefler.AddimDeyer * 100 / Hedefler.AddimHedef)) : 0;
            int fSu = Hedefler.SuHedef > 0 ? (int)Math.Min(100, Math.Round(Hedefler.SuDeyer * 100 / Hedefler.SuHedef)) : 0;
            int fQida = Hedefler.QidaHedef > 0 ? (int)Math.Min(100, Math.Round(Hedefler.QidaDeyer * 100 / Hedefler.QidaHedef)) : 0;
            int fYuxu = Hedefler.YuxuHedef > 0 ? (int)Math.Min(100, Math.Round(Hedefler.YuxuDeyer * 100 / Hedefler.YuxuHedef)) : 0;

            lblAddimFaiz.Text = $"👟  Addım     {fAddim}%";
            lblSuFaiz.Text = $"💧  Su        {fSu}%";
            lblQidaFaiz.Text = $"🍴  Qidalanma {fQida}%";
            lblYuxuFaiz.Text = $"🛏  Yuxu      {fYuxu}%";

            // Bugünkü ortalama faizi həftəlik qrafikin son gününə yaz (0..100 arası)
            int bugunFaiz = (int)Math.Round((fAddim + fSu + fQida + fYuxu) / 4.0);
            int gunIndex = ((int)DateTime.Now.DayOfWeek + 6) % 7; // B.e. = 0, B. = 6
            Hedefler.HeftelikAktivlik[gunIndex] = bugunFaiz;

            qrafik.Deyerler = Hedefler.HeftelikAktivlik.Take(5).ToArray();
            qrafik.Invalidate();
        }

        private void PlanBasliqElaveEt()
        {
            pnlPlan.Controls.Add(new Label { Text = "✔  Günün Planı", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Tema.YaziAg, BackColor = Color.Transparent, Bounds = new Rectangle(18, 14, 200, 30) });
        }

        private void UnutmaDoldur()
        {
            pnlUnutma.Controls.Add(new Label { Text = "🏆", Font = new Font("Segoe UI Emoji", 36F), ForeColor = Tema.Sari, BackColor = Color.Transparent, Bounds = new Rectangle(22, 28, 70, 70), TextAlign = ContentAlignment.MiddleCenter });
            pnlUnutma.Controls.Add(new Label { Text = "Unutma!", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Tema.YaziAg, BackColor = Color.Transparent, Bounds = new Rectangle(106, 30, 200, 30) });
            pnlUnutma.Controls.Add(new Label { Text = "Kiçik vərdişlər, böyük dəyişikliklər yaradır.", Font = new Font("Segoe UI", 10F, FontStyle.Italic), ForeColor = Tema.YaziSolgun, BackColor = Color.Transparent, Bounds = new Rectangle(106, 62, 320, 30) });
        }

        private void QrafikBasliqElaveEt()
        {
            pnlQrafik.Controls.Add(new Label { Text = "📈  Günlük Aktivlik Qrafiki", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Tema.YaziAg, BackColor = Color.Transparent, Bounds = new Rectangle(16, 10, 260, 22) });
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            if (planlar == null) return;
            int secili = planlar.Count(c => c.Checked);
            dairevi.Faiz = (int)Math.Round(secili * 100.0 / planlar.Length);
        }

        private void btnHamisi_Click(object sender, EventArgs e)
        {
            bool hamisiSecili = planlar.All(c => c.Checked);
            foreach (var c in planlar) c.Checked = !hamisiSecili;
        }
    }
}