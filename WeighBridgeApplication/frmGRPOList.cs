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
    public partial class frmGRPOList : Form
    {
        public int vDocNo;
        private decimal factor = 1000m;
        private GoodsReceiptPOController objGRPOController;
        private string strForm;
        public frmGRPOList()
        {
            InitializeComponent();
            strForm = "";
            objGRPOController = new GoodsReceiptPOController();
        }
        public frmGRPOList(string form)
        {
            InitializeComponent();
            strForm = form;
            objGRPOController = new GoodsReceiptPOController();
        }
        private void frmGRPOList_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);                
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.DocNo);
                this.cmbSearchBy.Items.Add(Resource.PONo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.VendorName);
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);
                this.cmbSearchBy.Items.Add(Resource.DriverName);
                this.cmbOperator.Items.Clear();
                this.cmbOperator.Items.Add(Resource.StartsWith);
                this.cmbOperator.Items.Add(Resource.EndsWith);
                this.cmbOperator.Items.Add(Resource.Contains);
                this.cmbOperator.Items.Add(Resource.EqualTo);
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;
                this.colPONo.HeaderText = Resource.PONo;
                this.colPODate.HeaderText = Resource.PODate;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.VendorCode;
                this.colCardName.HeaderText = Resource.VendorName;
                this.colPOQty.HeaderText = Resource.POQty;
                this.colVehicleNo.HeaderText = Resource.VehicleNo;
                this.colDriverName.HeaderText = Resource.DriverName;
                this.colGrossWeightKG.HeaderText = Resource.GrossWeight + " (KG)";
                this.colGrossWeightTons.HeaderText = Resource.GrossWeight + " (Ton)";
                this.colTareWeightKG.HeaderText = Resource.TareWeight + " (KG)";
                this.colTareWeightTons.HeaderText = Resource.TareWeight + " (Ton)";
                this.colNetWeightKG.HeaderText = Resource.NetWeight + " (KG)";
                this.colNetWeightTons.HeaderText = Resource.NetWeight + " (Ton)";
                this.colVehicleArrDate.HeaderText = Resource.Vehicle + " " + Resource.ArrDate;
                this.colVehicleArrTime.HeaderText = Resource.Vehicle + " " + Resource.ArrTime;
                this.colVehicleDisDate.HeaderText = Resource.Vehicle + " " + Resource.DisDate;
                this.colVehicleDisTime.HeaderText = Resource.Vehicle + " " + Resource.DisTime;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.lblDateFrom.Text = Resource.DateFrom;
                this.lblDateTo.Text = Resource.DateTo;
                this.cmbSearchBy.SelectedIndex = 4;
                this.cmbOperator.SelectedIndex = 0;
                if(strForm == "QualityForm")
                {
                    this.lblStatus.Visible = true;
                    this.cmbStatus.Enabled = true;
                    this.cmbStatus.Visible = true;
                    this.cmbStatus.SelectedIndex = 3;
                }
                else
                {
                    this.lblStatus.Visible = false;
                    this.cmbStatus.Enabled = false;
                    this.cmbStatus.Visible = false;
                    this.cmbStatus.SelectedIndex = 0;
                }
                PopulateSearchedGRPO("All", this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateGRPO()
        {
            try
            {
                DataTable dt = objGRPOController.GetGRPOData("All");
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvGrpo.Rows.Clear();
                    dgvGrpo.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvGrpo.Rows.Add();
                        var row = dgvGrpo.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        row.Cells["colPONO"].Value = dr["PONO"];
                        row.Cells["colPODate"].Value = Convert.ToDateTime(dr["PODATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colPOQty"].Value = Convert.ToDecimal(dr["POQty"]).ToString("###0.##");
                        row.Cells["colPOBALQty"].Value = Convert.ToDecimal(dr["POBALQty"]).ToString("###0.##");
                        row.Cells["colVendorQty"].Value = Convert.ToDecimal(dr["VENDORQty"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateSearchedGRPO(string status, string Search, string SearchBy)
        {
            try
            {
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.PONo)
                    SearchBy = "PONO";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ITEMNAME";
                else if (this.cmbSearchBy.Text == Resource.VendorName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                if (this.cmbOperator.Text == Resource.StartsWith)
                    strOperator = "StartsWith";
                else if (this.cmbOperator.Text == Resource.EndsWith)
                    strOperator = "EndsWith";
                else if (this.cmbOperator.Text == Resource.Contains)
                    strOperator = "Contains";
                else if (this.cmbOperator.Text == Resource.EqualTo)
                    strOperator = "EqualTo";
                DataTable dt = objGRPOController.GetGRPOData(status, Search, SearchBy, strOperator, this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
                dgvGrpo.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {

                        int rowIndex = dgvGrpo.Rows.Add();
                        var row = dgvGrpo.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = strForm == "QualityForm" ? dr["QCSTATUS"] : dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        row.Cells["colPONO"].Value = dr["PONO"];
                        row.Cells["colPODate"].Value = Convert.ToDateTime(dr["PODATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colPOQty"].Value = Convert.ToDecimal(dr["POQty"]).ToString("###0.##");
                        row.Cells["colPOBALQty"].Value = Convert.ToDecimal(dr["POBALQty"]).ToString("###0.##");
                        row.Cells["colVendorQty"].Value = Convert.ToDecimal(dr["VENDORQty"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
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
                PopulateSearchedGRPO("All",this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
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
                PopulateSearchedGRPO("All", "", Resource.VendorName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGrpo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vDocNo = Convert.ToInt32(this.dgvGrpo.Rows[e.RowIndex].Cells["colDOCNO"].Value);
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

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateSearchedGRPO("All", this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDateTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateSearchedGRPO("All", this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateSearchedGRPO("All", this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateSearchedGRPO("All", this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
