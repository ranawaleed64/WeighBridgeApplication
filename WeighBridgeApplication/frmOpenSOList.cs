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
    public partial class frmOpenSOList : Form
    {
        private DeliveryController objDeliveryController;
        public int vSONo;
        public int vSODocEntry;
        public int vLineNum;
        public string vSODate;
        public string vCardCode;
        public string vCardName;
        public string vItemCode;
        public string vItemName;
        public string vWhsCode;
        public string vWhsName;
        public decimal vQuantity;
        public decimal vOpenQuantity;
        public string vCustomerRef;
        private string sCardCode;
        public string vUomCode;
        public string vSubArea;
        public string vBagsBulk;
        public decimal vWeight;
        //public string vDensityCalculation;
        //public decimal vSALESPRICE;
        public DataTable vOpenSOdt;
        public DataTable vCompleteOpenSOdt;
        private string SOSelection;
        public frmOpenSOList()
        {
            InitializeComponent();
            objDeliveryController = new DeliveryController();
            sCardCode = "";
        }
        public frmOpenSOList(string CardCode,string soSelection)
        {
            InitializeComponent();
            objDeliveryController = new DeliveryController();
            sCardCode = CardCode;
            SOSelection = soSelection;
            vOpenSOdt = new DataTable();
            vOpenSOdt.Columns.Add("SONO", typeof(int));
            vOpenSOdt.Columns.Add("SODocEntry", typeof(int));
            vOpenSOdt.Columns.Add("SOLineNum", typeof(int));
            vOpenSOdt.Columns.Add("SOQty", typeof(decimal));
            vOpenSOdt.Columns.Add("SOBalQty", typeof(decimal));
            vOpenSOdt.Columns.Add("ItemCode", typeof(string));
            vOpenSOdt.Columns.Add("ItemName", typeof(string));
            vOpenSOdt.Columns.Add("WhsCode", typeof(string));
            vOpenSOdt.Columns.Add("WhsName", typeof(string));
            vOpenSOdt.Columns.Add("UomCode", typeof(string));
            vOpenSOdt.Columns.Add("SUBAREA", typeof(string));
            vOpenSOdt.Columns.Add("BagsBulk", typeof(string));
            vOpenSOdt.Columns.Add("WEIGHT", typeof(decimal));
            this.btnMoveToDelivery.Enabled = soSelection == "Multi";
            this.btnMoveToDelivery.Visible = soSelection == "Multi";
        }

        private void PopulateOpenSoGrid()
        {
            try
            {
                string SearchBy = "";
                string strOperator = "";                 
                if (this.cmbSearchBy.Text == Resource.SONo)
                    SearchBy = "DOCNUM";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "DSCRIPTION";
                else if (this.cmbSearchBy.Text == Resource.CustName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.CustRef)
                    SearchBy = "NUMATCARD";
                else if (this.cmbSearchBy.Text == Resource.WhsName)
                    SearchBy = "WHSNAME";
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
                DataTable dt = objDeliveryController.GetOpenSOS(sCardCode, this.txtSearch.Text, SearchBy,strOperator);
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvOpenSOS.Rows.Clear();
                    dgvOpenSOS.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvOpenSOS.Rows.Add();
                        var row = dgvOpenSOS.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colSONO"].Value = dr["DocNum"];
                        row.Cells["colSODocEntry"].Value = dr["DocEntry"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colSODate"].Value = Convert.ToDateTime(dr["DocDate"]).ToString("dd/MM/yyyy");
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colCustRef"].Value = dr["NUMATCARD"];
                        row.Cells["colItemCode"].Value = dr["ITEMCODE"];
                        row.Cells["colItemName"].Value = dr["DSCRIPTION"];
                        row.Cells["colSOQty"].Value = Convert.ToDecimal(dr["QUANTITY"]).ToString("###0.##");
                        row.Cells["colSOBALQty"].Value = Convert.ToDecimal(dr["OPENQTY"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colUomCode"].Value = dr["UomCode"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colSubArea"].Value = dr["SUBAREA"];
                        row.Cells["colBagsBulk"].Value = dr["BagsBulk"];
                        row.Cells["col1stWeight"].Value = Convert.ToDecimal(dr["U_1stWeight"]).ToString("###0.##");
                        row.Cells["col2ndWeight"].Value = Convert.ToDecimal(dr["U_2ndWeight"]).ToString("###0.##");
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmOpenSOList_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.SONo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.CustName);
                this.cmbSearchBy.Items.Add(Resource.CustRef);
                this.cmbSearchBy.Items.Add(Resource.WhsName);
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);

                this.cmbOperator.Items.Clear();
                this.cmbOperator.Items.Add(Resource.StartsWith);
                this.cmbOperator.Items.Add(Resource.EndsWith);
                this.cmbOperator.Items.Add(Resource.Contains);
                this.cmbOperator.Items.Add(Resource.EqualTo);

                this.colSONo.HeaderText = Resource.SONo;
                this.colSODate.HeaderText = Resource.SODate;
                this.colSOQty.HeaderText = Resource.SOQty;
                this.colSOBalQty.HeaderText = Resource.SORemainingQty;
                this.colLineNum.HeaderText = Resource.LineNo;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.CustCode;
                this.colCardName.HeaderText = Resource.CustName;
                this.colCustRef.HeaderText = Resource.CustRef;
                this.colWhsCode.HeaderText = Resource.WhsCode;
                this.colWhsName.HeaderText = Resource.WhsName;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 5;
                this.cmbOperator.SelectedIndex = 0;
                PopulateOpenSoGrid();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOpenPOS_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    if (SOSelection == "Single")
                    {
                        vSONo = Convert.ToInt32(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSONO"].Value);
                        vSODocEntry = Convert.ToInt32(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSODocEntry"].Value);
                        vLineNum = Convert.ToInt32(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colLineNum"].Value);
                        vSODate = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSODate"].Value);
                        vCardCode = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colCardCode"].Value);
                        vCardName = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colCardName"].Value);
                        vCustomerRef = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colCustRef"].Value);
                        vItemCode = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colItemCode"].Value);
                        vItemName = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colItemName"].Value);
                        vWhsCode = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                        vWhsName = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colWhsName"].Value);
                        vQuantity = Convert.ToDecimal(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSOQty"].Value);
                        vOpenQuantity = Convert.ToDecimal(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSOBalQty"].Value);
                        vUomCode = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colUomCode"].Value);
                        vSubArea = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSubArea"].Value);
                        vBagsBulk = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colBagsBulk"].Value);
                        vWeight = Convert.ToDecimal(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colWeight"].Value);
                        //vDensityCalculation = Convert.ToString(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colDENSITYCALCULATION"].Value);
                        //vSALESPRICE = Convert.ToDecimal(this.dgvOpenSOS.Rows[e.RowIndex].Cells["colSALESPRICE"].Value);
                        this.Hide();
                        this.Owner.Activate();
                    }
                    else
                        MessageBox.Show("Please Click move to Delivery Button");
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
                PopulateOpenSoGrid();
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
                PopulateOpenSoGrid();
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

                PopulateOpenSoGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoveToDelivery_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvOpenSOS.SelectedRows.Count > 0)
                {
                    DataRow dr = vOpenSOdt.NewRow();
                    var rows = this.dgvOpenSOS.SelectedRows;
                    string sodocentries = "";
                    foreach (DataGridViewRow r in rows)
                    {
                        sodocentries = sodocentries + Convert.ToString(r.Cells["colSODocEntry"].Value)  +",";
                    }
                    sodocentries = sodocentries + "0";
                    vCompleteOpenSOdt = objDeliveryController.GetOpenSOSByDocEntries(sodocentries);
                    if (vCompleteOpenSOdt != null && vCompleteOpenSOdt.Rows.Count > 0)
                    {
                        foreach(DataRow r in vCompleteOpenSOdt.Rows)
                        {
                            dr = vOpenSOdt.NewRow();
                            dr["SONO"] = Convert.ToString(r["DOCNUM"]);
                            dr["SODocEntry"] = Convert.ToString(r["DocEntry"]);
                            dr["SOLineNum"] = Convert.ToString(r["LineNum"]);
                            dr["ItemCode"] = Convert.ToString(r["ItemCode"]);
                            dr["ItemName"] = Convert.ToString(r["DSCRIPTION"]);
                            dr["WhsCode"] = Convert.ToString(r["WhsCode"]);
                            dr["WhsName"] = Convert.ToString(r["WhsName"]);
                            dr["UomCode"] = Convert.ToString(r["UomCode"]);
                            dr["SOQty"] = Convert.ToString(r["QUANTITY"]);
                            dr["SOBalQty"] = Convert.ToString(r["OPENQty"]);
                            dr["UOMCODE"] = Convert.ToString(r["UOMCODE"]);
                            dr["SUBAREA"] = Convert.ToString(r["SUBAREA"]);
                            dr["BAGSBULK"] = Convert.ToString(r["BAGSBULK"]);
                            dr["WEIGHT"] = Convert.ToString(r["WEIGHT"]);
                            vOpenSOdt.Rows.Add(dr);
                        }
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
