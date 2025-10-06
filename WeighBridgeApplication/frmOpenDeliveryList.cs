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
    public partial class frmOpenDeliveryList : Form
    {
        private DeliveryController objDeliveryController;
        public int vDeliveryNo;
        public int vDeliveryDocEntry;
        public int vLineNum;
        public string vDeliveryDate;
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
        public decimal vSALESPRICE;
        public string vVehicleNo;
        public string vDriverName;
        public DataTable vOpenDELdt;
        private string SOSelection;
        public frmOpenDeliveryList()
        {
            InitializeComponent();
            objDeliveryController = new DeliveryController();
            sCardCode = "";
        }
        public frmOpenDeliveryList(string CardCode)
        {
            InitializeComponent();
            objDeliveryController = new DeliveryController();
            sCardCode = CardCode;
        }
        public frmOpenDeliveryList(string CardCode, string delSelection)
        {
            InitializeComponent();
            objDeliveryController = new DeliveryController();
            sCardCode = CardCode;
            SOSelection = delSelection;
            vOpenDELdt = new DataTable();
            vOpenDELdt.Columns.Add("DELNO", typeof(int));
            vOpenDELdt.Columns.Add("DELDocEntry", typeof(int));
            vOpenDELdt.Columns.Add("DELLineNum", typeof(int));
            vOpenDELdt.Columns.Add("DELQty", typeof(decimal));
            vOpenDELdt.Columns.Add("DELBalQty", typeof(decimal));
            vOpenDELdt.Columns.Add("ItemCode", typeof(string));
            vOpenDELdt.Columns.Add("ItemName", typeof(string));
            vOpenDELdt.Columns.Add("WhsCode", typeof(string));
            vOpenDELdt.Columns.Add("WhsName", typeof(string));
            vOpenDELdt.Columns.Add("UomCode", typeof(string));
            this.btnMoveToReturn.Enabled = delSelection == "Multi";
            this.btnMoveToReturn.Visible = delSelection == "Multi";
        }

        private void PopulateOpenDeliveriesGrid()
        {
            try
            {
                string SearchBy = "";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.DeliveryNo)
                    SearchBy = "DOCNUM";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "DSCRIPTION";
                else if (this.cmbSearchBy.Text == Resource.CustName)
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

                DataTable dt = objDeliveryController.GetOpenDeliveries(sCardCode, this.txtSearch.Text, SearchBy,strOperator);
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvOpenDeliveries.Rows.Clear();
                    dgvOpenDeliveries.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvOpenDeliveries.Rows.Add();
                        var row = dgvOpenDeliveries.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDELNO"].Value = dr["DocNum"];
                        row.Cells["colDELDocEntry"].Value = dr["DocEntry"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colDELDate"].Value = Convert.ToDateTime(dr["DocDate"]).ToString("dd/MM/yyyy");
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colItemCode"].Value = dr["ITEMCODE"];
                        row.Cells["colItemName"].Value = dr["DSCRIPTION"];
                        row.Cells["colDELQty"].Value = Convert.ToDecimal(dr["QUANTITY"]).ToString("###0.##");
                        row.Cells["colDELBALQty"].Value = Convert.ToDecimal(dr["OPENQTY"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colUomCode"].Value = dr["UomCode"];
                        row.Cells["colDENSITYCALCULATION"].Value = dr["DENSITYCALCULATION"];
                        row.Cells["colSalesPrice"].Value = dr["SALESPRICE"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        if (Convert.ToString(row.Cells["colItemCode"].Value) == "OL-00005")
                        {
                            row.DefaultCellStyle.BackColor = Color.Yellow;
                        }
                        else if (Convert.ToString(row.Cells["colItemCode"].Value) == "OL-00013")
                        {
                            row.DefaultCellStyle.BackColor = Color.Red;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmOpenDeliveryList_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.DeliveryNo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.CustName);
                this.cmbSearchBy.Items.Add(Resource.WhsName);
                this.cmbSearchBy.Items.Add(Resource.DriverName);
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);
                this.cmbOperator.Items.Clear();
                this.cmbOperator.Items.Add(Resource.StartsWith);
                this.cmbOperator.Items.Add(Resource.EndsWith);
                this.cmbOperator.Items.Add(Resource.Contains);
                this.cmbOperator.Items.Add(Resource.EqualTo);

                this.colDelNo.HeaderText = Resource.DeliveryNo;
                this.colDelDate.HeaderText = Resource.DeliveryDate;
                this.colDelQty.HeaderText = Resource.DeliveryQty;
                this.colDelBalQty.HeaderText = Resource.DeliveryRemainingQty;
                this.colLineNum.HeaderText = Resource.LineNo;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.CustCode;
                this.colCardName.HeaderText = Resource.CustName;
                this.colWhsCode.HeaderText = Resource.WhsCode;
                this.colWhsName.HeaderText = Resource.WhsName;
                this.colDriverName.HeaderText = Resource.DriverName;
                this.colVehicleNo.HeaderText = Resource.VehicleNo;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 2;
                this.cmbOperator.SelectedIndex = 0;
                PopulateOpenDeliveriesGrid();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOpenDeliveries_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vDeliveryNo = Convert.ToInt32(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDELNO"].Value);
                    vDeliveryDocEntry = Convert.ToInt32(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDELDocEntry"].Value);
                    vLineNum = Convert.ToInt32(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colLineNum"].Value);
                    vDeliveryDate = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDELDate"].Value);
                    vCardCode = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    vCardName = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colCardName"].Value);
                    vItemCode = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    vItemName = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colItemName"].Value);
                    vWhsCode = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    vWhsName = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    vQuantity = Convert.ToDecimal(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDELQty"].Value);
                    vOpenQuantity = Convert.ToDecimal(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDELBalQty"].Value);
                    vUomCode = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colUomCode"].Value);
                    vDensityCalculation = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDENSITYCALCULATION"].Value);
                    vSALESPRICE = Convert.ToDecimal(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colSALESPRICE"].Value);
                    vVehicleNo = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    vDriverName = Convert.ToString(this.dgvOpenDeliveries.Rows[e.RowIndex].Cells["colDriverName"].Value);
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
                PopulateOpenDeliveriesGrid();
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
                this.cmbSearchBy.SelectedIndex = 2;
                this.cmbOperator.SelectedIndex = 0;
                PopulateOpenDeliveriesGrid();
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
                PopulateOpenDeliveriesGrid();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoveToReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvOpenDeliveries.SelectedRows.Count > 0)
                {
                    DataRow dr = vOpenDELdt.NewRow();
                    var rows = this.dgvOpenDeliveries.SelectedRows;
                    foreach (DataGridViewRow r in rows)
                    {
                        dr = vOpenDELdt.NewRow();
                        string aa = Convert.ToString(r.Cells["colUomCode"].Value);
                        dr["DELNO"] = Convert.ToString(r.Cells["colDELNO"].Value);
                        dr["DELDocEntry"] = Convert.ToString(r.Cells["colDELDocEntry"].Value);
                        dr["DELLineNum"] = Convert.ToString(r.Cells["colLineNum"].Value);
                        dr["ItemCode"] = Convert.ToString(r.Cells["colItemCode"].Value);
                        dr["ItemName"] = Convert.ToString(r.Cells["colItemName"].Value);
                        dr["WhsCode"] = Convert.ToString(r.Cells["colWhsCode"].Value);
                        dr["WhsName"] = Convert.ToString(r.Cells["colWhsName"].Value);
                        dr["UomCode"] = Convert.ToString(r.Cells["colUomCode"].Value);
                        dr["DELQty"] = Convert.ToString(r.Cells["colDELQty"].Value);
                        dr["DELBalQty"] = Convert.ToString(r.Cells["colDELBalQty"].Value);
                        vOpenDELdt.Rows.Add(dr);
                    }
                    this.Hide();
                    this.Owner.Activate();
                }
                else
                {
                    MessageBox.Show("Please select at least one Row", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
