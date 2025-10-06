using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeighBridgeApplication
{
    public partial class frmWBAMain : Form
    {
        public frmWBAMain()
        {
            InitializeComponent();
        }

        private void goodsReceiptPOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGoodsReceiptPO frm = new frmGoodsReceiptPO();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
