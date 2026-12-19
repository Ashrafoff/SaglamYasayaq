using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    public partial class MainForm : Form
    {
        private Form _aktivForm;

        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public MainForm()
        {
            InitializeComponent();
            FormAc(new EsasSehifeForm(), btnEsas);
        }

        private void Basliq_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnBagla_Click(object sender, EventArgs e) => Application.Exit();
        private void btnBoyut_Click(object sender, EventArgs e) => WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        private void btnKicilt_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;

        private void btnEsas_Click(object sender, EventArgs e) => FormAc(new EsasSehifeForm(), btnEsas);
        private void btnStatistika_Click(object sender, EventArgs e) => FormAc(new StatistikaForm(), btnStatistika);
        private void btnCedvel_Click(object sender, EventArgs e) => FormAc(new CedvelForm(), btnCedvel);
        private void btnParametrler_Click(object sender, EventArgs e) => FormAc(new ParametrlerForm(), btnParametrler);
        private void btnHaqqinda_Click(object sender, EventArgs e) => FormAc(new HaqqindaForm(), btnHaqqinda);

        private void FormAc(Form yeniForm, YuvarlaqButton secilenBtn)
        {
            btnEsas.Aktiv = false;
            btnStatistika.Aktiv = false;
            btnCedvel.Aktiv = false;
            btnParametrler.Aktiv = false;
            btnHaqqinda.Aktiv = false;
            secilenBtn.Aktiv = true;

            if (_aktivForm != null) _aktivForm.Close();
            _aktivForm = yeniForm;
            yeniForm.TopLevel = false;
            yeniForm.FormBorderStyle = FormBorderStyle.None;
            yeniForm.Dock = DockStyle.Fill;
            pnlMezmun.Controls.Clear();
            pnlMezmun.Controls.Add(yeniForm);
            yeniForm.Show();
        }
    }
}