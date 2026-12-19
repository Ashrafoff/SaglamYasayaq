using System;
using System.Drawing;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    public partial class StatistikaForm : Form
    {
        private ComboBox cmbGun;
        private NumericUpDown numDeyer;

        public StatistikaForm()
        {
            InitializeComponent();

            qrafikHeftelik.Deyerler = Hedefler.HeftelikAktivlik;
            qrafikHeftelik.Etiketler = Hedefler.HefteGunleri;

            KartYazi(pnl1, "Bugünkü Addım", $"{Hedefler.AddimDeyer} / {Hedefler.AddimHedef}", Tema.Mavi);
            KartYazi(pnl2, "Bugünkü Su", $"{Hedefler.SuDeyer} / {Hedefler.SuHedef} st.", Tema.Yasil);
            KartYazi(pnl3, "Bugünkü Yuxu", $"{Hedefler.YuxuDeyer} / {Hedefler.YuxuHedef} saat", Tema.Benovseyi);

            pnlQraf.Controls.Add(new Label
            {
                Text = "Həftəlik Aktivlik Trendi",
                ForeColor = Tema.YaziAg,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Bounds = new Rectangle(20, 18, 300, 30)
            });

            // Həftəlik qrafiki özümüz dəyişmək üçün mini panel
            Label lblGun = new Label { Text = "Gün:", ForeColor = Tema.YaziSolgun, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9.5F), Bounds = new Rectangle(460, 22, 45, 24) };
            cmbGun = new ComboBox
            {
                Bounds = new Rectangle(505, 19, 80, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(24, 44, 88),
                ForeColor = Tema.YaziAg
            };
            cmbGun.Items.AddRange(Hedefler.HefteGunleri);
            cmbGun.SelectedIndex = 0;

            numDeyer = new NumericUpDown
            {
                Bounds = new Rectangle(595, 19, 75, 28),
                Maximum = 100,
                Value = (decimal)Hedefler.HeftelikAktivlik[0],
                BackColor = Color.FromArgb(24, 44, 88),
                ForeColor = Tema.YaziAg
            };

            YuvarlaqButton btnYenile = new YuvarlaqButton
            {
                Text = "Yenilə",
                Font = new Font("Segoe UI", 9F),
                Bounds = new Rectangle(682, 17, 90, 30),
                NormalReng = Tema.AktivButton,
                HoverReng = Color.FromArgb(29, 78, 216),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(0)
            };

            cmbGun.SelectedIndexChanged += (s, e) =>
            {
                if (cmbGun.SelectedIndex >= 0)
                    numDeyer.Value = (decimal)Math.Min(100, Hedefler.HeftelikAktivlik[cmbGun.SelectedIndex]);
            };

            btnYenile.Click += (s, e) =>
            {
                if (cmbGun.SelectedIndex >= 0)
                {
                    Hedefler.HeftelikAktivlik[cmbGun.SelectedIndex] = (float)numDeyer.Value;
                    qrafikHeftelik.Deyerler = Hedefler.HeftelikAktivlik;
                    qrafikHeftelik.Invalidate();
                }
            };

            pnlQraf.Controls.AddRange(new Control[] { lblGun, cmbGun, numDeyer, btnYenile });
        }

        private void KartYazi(YuvarlaqPanel pnl, string basliq, string deyer, Color reng)
        {
            pnl.Controls.Add(new Label { Text = basliq, ForeColor = Tema.YaziSolgun, BackColor = Color.Transparent, Font = new Font("Segoe UI", 10F), Bounds = new Rectangle(20, 18, 200, 24) });
            pnl.Controls.Add(new Label { Text = deyer, ForeColor = reng, BackColor = Color.Transparent, Font = new Font("Segoe UI", 19F, FontStyle.Bold), Bounds = new Rectangle(20, 48, 250, 40) });
        }
    }
}