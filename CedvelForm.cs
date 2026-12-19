using System.Windows.Forms;

namespace SaglamYasayaq
{
    public partial class CedvelForm : Form
    {
        public CedvelForm()
        {
            InitializeComponent();
            dgvCedvel.Columns.Add("Saat", "Saat");
            dgvCedvel.Columns.Add("Fealiyyet", "Fəaliyyət");
            dgvCedvel.Columns.Add("Status", "Status");

            dgvCedvel.Rows.Add("07:30", "Səhər oyanışı və 2 stəkan su", "Tamamlandı");
            dgvCedvel.Rows.Add("08:30", "Sağlam səhər yeməyi", "Tamamlandı");
            dgvCedvel.Rows.Add("13:00", "Nahar yeməyi", "Gözləyir");
            dgvCedvel.Rows.Add("18:30", "30 dəqiqə gəzinti", "Gözləyir");
            dgvCedvel.Rows.Add("23:00", "Yuxu rejimi", "Gözləyir");
        }
    }
}