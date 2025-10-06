using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmItemsLis : Form
    {
        public string vItemCode;
        public string vItemName;
        private string vCardType;
        private GoodsReceiptPOController objGRPOController;
        public frmItemsLis()
        {
            objGRPOController = new GoodsReceiptPOController();
            InitializeComponent();
        }

        private void frmItemsLis_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                AllItems();
            }
            catch(Exception ex)
            {
            }
        }

        private void AllItems()
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.ItemCode )
                    SearchBy = "ItemCode";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ItemName";
                DataTable dt = objGRPOController.GetItems(vCardType, this.txtSearch.Text, SearchBy);
                dgvItem.Rows.Clear();

            }

            catch(Exception ex)
            {

            }
        }
    }
}
