using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmBusinessPartner : Form
    {
        public string vCardCode;
        public string vCardName;
        private string vCardType;
        private GoodsReceiptPOController objGRPOController;
        public frmBusinessPartner()
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
        }
        public frmBusinessPartner(string CardType)
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
            this.vCardType = CardType;
        }
        private void frmCardList_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);                
                this.cmbSearchBy.Items.Clear();
                if (this.vCardType == "S")
                {
                    this.cmbSearchBy.Items.Add(Resource.VendorCode);
                    this.cmbSearchBy.Items.Add(Resource.VendorName);
                    this.colCardCode.HeaderText = Resource.VendorCode;
                    this.colCardName.HeaderText = Resource.VendorName;
                }
                else
                {
                    this.cmbSearchBy.Items.Add(Resource.CustCode);
                    this.cmbSearchBy.Items.Add(Resource.CustName);
                    this.colCardCode.HeaderText = Resource.CustCode;
                    this.colCardName.HeaderText = Resource.CustName;
                }
                this.colSRNO.HeaderText = Resource.SRNo;
                               
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 0;
                PopulateBusinessPartner();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateBusinessPartner()
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.VendorCode || this.cmbSearchBy.Text == Resource.CustCode)
                    SearchBy = "CARDCODE";
                else if (this.cmbSearchBy.Text == Resource.VendorName || this.cmbSearchBy.Text == Resource.CustName)
                    SearchBy = "CARDNAME";               
                DataTable dt = objGRPOController.GetBusinessPartnerData(vCardType, this.txtSearch.Text,SearchBy);
                dgvItem.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvItem.Rows.Add();
                        var row = dgvItem.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateBusinessPartner();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtSearch.Text = "";
                PopulateBusinessPartner();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvItem_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vCardCode = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    vCardName = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.Hide();
                    this.Owner.Activate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.cmbSearchBy.Focus();
            }
        }

        private void cmbSearchBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.btnSearch.Focus();
            }
        }
    }
}
