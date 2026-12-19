using System;
using System.Windows.Forms;

namespace SaglamYasayaq
{
    public partial class ParametrlerForm : Form
    {
        public ParametrlerForm()
        {
            InitializeComponent();
            numAddim.Value = (decimal)Hedefler.AddimHedef;
            numSu.Value = (decimal)Hedefler.SuHedef;
            numQida.Value = (decimal)Hedefler.QidaHedef;
            numYuxu.Value = (decimal)Hedefler.YuxuHedef;
        }

        private void btnYadda_Click(object sender, EventArgs e)
        {
            Hedefler.AddimHedef = (double)numAddim.Value;
            Hedefler.SuHedef = (double)numSu.Value;
            Hedefler.QidaHedef = (double)numQida.Value;
            Hedefler.YuxuHedef = (double)numYuxu.Value;

            MessageBox.Show("Parametrlər uğurla yadda saxlanıldı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}