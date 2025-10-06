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
    public partial class frmOpenGRPOList : Form
    {
        private GoodsReceiptPOController objGRtPOController;
        public int vGRPONo;
        public int vGRPODocEntry;
        public int vLineNum;
        public string vGRPODate;
        public string vCardCode;
        public string vCardName;
        public string vItemCode;
        public string vItemName;
        public string vWhsCode;
        public string vWhsName;
        public decimal vQuantity;
        public decimal vOpenQuantity;
        public string vUomCode;
        public string vDensityCalculation;
        public decimal vPurchasePRICE;
        public string vVehicleNo;
        public string vDriverName;
        public string vDriverCNIC;
        public string vDriverTel;
        public string vDriverAdd;
        private string sCardCode;
        public frmOpenGRPOList()
        {
            InitializeComponent();
            objGRtPOController = new GoodsReceiptPOController();
            sCardCode = "";
        }
        public frmOpenGRPOList(string CardCode)
        {
            InitializeComponent();
            objGRtPOController = new GoodsReceiptPOController();
            sCardCode = CardCode;
        }

        private void PopulateOpenGRPoGrid()
        {
            try
            {
                string SearchBy = "";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.GRPONo)
                    SearchBy = "DOCNUM";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "DSCRIPTION";
                else if (this.cmbSearchBy.Text == Resource.VendorName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.WhsName)
                    SearchBy = "WHSNAME";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";

                if (this.cmbOperator.Text == Resource.StartsWith)
                    strOperator = "StartsWith";
                else if (this.cmbOperator.Text == Resource.EndsWith)
                    strOperator = "EndsWith";
                else if (this.cmbOperator.Text == Resource.Contains)
                    strOperator = "Contains";
                else if (this.cmbOperator.Text == Resource.EqualTo)
                    strOperator = "EqualTo";

                DataTable dt = objGRtPOController.GetOpenGRPOS(sCardCode, this.txtSearch.Text, SearchBy,strOperator);
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvOpenGRPOS.Rows.Clear();
                    dgvOpenGRPOS.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvOpenGRPOS.Rows.Add();
                        var row = dgvOpenGRPOS.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colGRPONO"].Value = dr["DocNum"];
                        row.Cells["colGRPODocEntry"].Value = dr["DocEntry"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colGRPODate"].Value = Convert.ToDateTime(dr["DocDate"]).ToString("dd/MM/yyyy");
                        row.Cells["colCardCode"].Value = dr["CardCode"];
                        row.Cells["colCardName"].Value = dr["CardName"];
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["DSCRIPTION"];
                        row.Cells["colGRPOQty"].Value = Convert.ToDecimal(dr["QUANTITY"]).ToString("###0.##");
                        row.Cells["colGRPOBALQty"].Value = Convert.ToDecimal(dr["OPENQTY"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colUomCode"].Value = dr["UomCode"];
                        row.Cells["colDENSITYCALCULATION"].Value = dr["DENSITYCALCULATION"];
                        row.Cells["colPurchasePrice"].Value = dr["PURCHASEPRICE"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERADD"];                        
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmOpenGRPOList_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.GRPONo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.VendorName);
                this.cmbSearchBy.Items.Add(Resource.WhsName);
                this.cmbSearchBy.Items.Add(Resource.DriverName);
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);
                this.cmbOperator.Items.Clear();
                this.cmbOperator.Items.Add(Resource.StartsWith);
                this.cmbOperator.Items.Add(Resource.EndsWith);
                this.cmbOperator.Items.Add(Resource.Contains);
                this.cmbOperator.Items.Add(Resource.EqualTo);

                this.colGRPONo.HeaderText = Resource.GRPONo;
                this.colGRPODate.HeaderText = Resource.GRPODate;
                this.colGRPOQty.HeaderText = Resource.GRPOQty;
                this.colGRPOBalQty.HeaderText = Resource.GRPORemainingQty;
                this.colLineNum.HeaderText = Resource.LineNo;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.VendorCode;
                this.colCardName.HeaderText = Resource.VendorName;
                this.colWhsCode.HeaderText = Resource.WhsCode;
                this.colWhsName.HeaderText = Resource.WhsName;
                this.colDriverName.HeaderText = Resource.DriverName;
                this.colVehicleNo.HeaderText = Resource.VehicleNo;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 2;
                this.cmbOperator.SelectedIndex = 0;
                PopulateOpenGRPoGrid();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOpenGRPOS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vGRPONo = Convert.ToInt32(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colGRPONO"].Value);
                    vGRPODocEntry = Convert.ToInt32(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colGRPODocEntry"].Value);
                    vLineNum = Convert.ToInt32(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colLineNum"].Value);
                    vGRPODate = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colGRPODate"].Value);
                    vCardCode = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    vCardName = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colCardName"].Value);
                    vItemCode = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    vItemName = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colItemName"].Value);
                    vWhsCode = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    vWhsName = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    vQuantity = Convert.ToDecimal(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colGRPOQty"].Value);
                    vOpenQuantity = Convert.ToDecimal(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colGRPOBalQty"].Value);
                    vUomCode = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colUomCode"].Value);
                    vDensityCalculation = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colDENSITYCALCULATION"].Value);
                    vPurchasePRICE = Convert.ToDecimal(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colPURCHASEPRICE"].Value);
                    vVehicleNo = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    vDriverName = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    vDriverCNIC = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colDriverCNIC"].Value);
                    vDriverTel = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colDriverTel"].Value);
                    vDriverAdd = Convert.ToString(this.dgvOpenGRPOS.Rows[e.RowIndex].Cells["colDriverAdd"].Value);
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
               PopulateOpenGRPoGrid();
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
                PopulateOpenGRPoGrid();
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
                PopulateOpenGRPoGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
