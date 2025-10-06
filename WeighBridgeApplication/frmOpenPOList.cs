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
    public partial class frmOpenPOList : Form
    {
        private GoodsReceiptPOController objGRtPOController;
        public int vPONo;
        public int vPODocEntry;
        public int vLineNum;
        public string vPODate;
        public string vCardCode;
        public string vCardName;
        public string vItemCode;
        public string vItemName;
        public string vWhsCode;
        public string vWhsName;
        public decimal vQuantity;
        public decimal vOpenQuantity;
        private string sCardCode;
        public string vUomCode;
        public string vDensityCalculation;
        public decimal vPurchasePRICE;
        public string vItemGroup;
        public frmOpenPOList()
        {
            InitializeComponent();
            objGRtPOController = new GoodsReceiptPOController();
            sCardCode = "";
        }
        public frmOpenPOList(string CardCode)
        {
            InitializeComponent();
            objGRtPOController = new GoodsReceiptPOController();
            sCardCode = CardCode;
        }
        private void PopulateOpenPoGrid()
        {
            try
            {
                string SearchBy = "";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.PONo)
                    SearchBy = "DOCNUM";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "DSCRIPTION";
                else if (this.cmbSearchBy.Text == Resource.VendorName)
                    SearchBy = "CARDNAME";
                else 
                    SearchBy = "WHSNAME";
               

                if (this.cmbOperator.Text == Resource.StartsWith)
                    strOperator = "StartsWith";
                else if (this.cmbOperator.Text == Resource.EndsWith)
                    strOperator = "EndsWith";
                else if (this.cmbOperator.Text == Resource.Contains)
                    strOperator = "Contains";
                else if (this.cmbOperator.Text == Resource.EqualTo)
                    strOperator = "EqualTo";

                DataTable dt = objGRtPOController.GetOpenPOS(sCardCode, this.txtSearch.Text, SearchBy, strOperator);
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvOpenPOS.Rows.Clear();
                    dgvOpenPOS.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvOpenPOS.Rows.Add();
                        var row = dgvOpenPOS.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colPONO"].Value = dr["DocNum"];
                        row.Cells["colPODocEntry"].Value = dr["DocEntry"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colPODate"].Value = Convert.ToDateTime(dr["DocDate"]).ToString("dd/MM/yyyy");
                        row.Cells["colCardCode"].Value = dr["CardCode"];
                        row.Cells["colCardName"].Value = dr["CardName"];
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["DSCRIPTION"];
                        row.Cells["colPOQty"].Value = Convert.ToDecimal(dr["QUANTITY"]).ToString("###0.##");
                        row.Cells["colPOBALQty"].Value = Convert.ToDecimal(dr["OPENQTY"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colRemarks"].Value = dr["REMARKS"];
                        row.Cells["colItemGroup"].Value = dr["ItemGroup"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmOpenPOList_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.PONo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.VendorName);
                this.cmbSearchBy.Items.Add(Resource.WhsName);

                this.cmbOperator.Items.Clear();
                this.cmbOperator.Items.Add(Resource.StartsWith);
                this.cmbOperator.Items.Add(Resource.EndsWith);
                this.cmbOperator.Items.Add(Resource.Contains);
                this.cmbOperator.Items.Add(Resource.EqualTo);

                this.colPONo.HeaderText = Resource.PONo;
                this.colPODate.HeaderText = Resource.PODate;
                this.colPOQty.HeaderText = Resource.POQty;
                this.colPOBalQty.HeaderText = Resource.PORemainingQty;
                this.colLineNum.HeaderText = Resource.LineNo;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.VendorCode;
                this.colCardName.HeaderText = Resource.VendorName;
                this.colWhsCode.HeaderText = Resource.WhsCode;
                this.colWhsName.HeaderText = Resource.WhsName;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 1;
                this.cmbOperator.SelectedIndex = 0;
                PopulateOpenPoGrid();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOpenPOS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vPONo = Convert.ToInt32(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colPONO"].Value);
                    vPODocEntry = Convert.ToInt32(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colPODocEntry"].Value);
                    vLineNum = Convert.ToInt32(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colLineNum"].Value);
                    vPODate = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colPODate"].Value);
                    vCardCode = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    vCardName = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colCardName"].Value);
                    vItemCode = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    vItemName = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colItemName"].Value);
                    vWhsCode = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    vWhsName = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    vQuantity = Convert.ToDecimal(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colPOQty"].Value);
                    vOpenQuantity = Convert.ToDecimal(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colPOBalQty"].Value);
                    vItemGroup = Convert.ToString(this.dgvOpenPOS.Rows[e.RowIndex].Cells["colItemGroup"].Value);
                    this.Hide();
                    this.Owner.Activate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
               PopulateOpenPoGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReferesh_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtSearch.Text = "";
                this.cmbSearchBy.SelectedIndex = 2;
                this.cmbOperator.SelectedIndex = 0;
                PopulateOpenPoGrid();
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateOpenPoGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
