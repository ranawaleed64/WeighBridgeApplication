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
    public partial class frmDeliveryList : Form
    {
        public int vDocNo;
        private decimal factor = 1000m;
        private DeliveryController objDelivryController;

        public frmDeliveryList()
        {
            InitializeComponent();
            objDelivryController = new DeliveryController();
        }

        private void frmDeliveryList_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.DocNo);
                //this.cmbSearchBy.Items.Add(Resource.SONo);
                //this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.CustName);
                //this.cmbSearchBy.Items.Add(Resource.CustRef);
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
                
                this.colCardCode.HeaderText = Resource.CustCode;
                this.colCardName.HeaderText = Resource.CustName;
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
                this.colVehicleLoadDate.HeaderText = Resource.Vehicle + " " + Resource.LoadDate;
                this.colVehicleLoadTime.HeaderText = Resource.Vehicle + " " + Resource.LoadTime;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.lblDateFrom.Text = Resource.DateFrom;
                this.lblDateTo.Text = Resource.DateTo;
                this.cmbSearchBy.SelectedIndex = 2;
                this.cmbOperator.SelectedIndex = 0;
                PopulateDeliveryGrid();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateDeliveryGrid()
        {
            try
            {
                string SearchBy = "";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                //else if (this.cmbSearchBy.Text == Resource.SONo)
                //    SearchBy = "SONO";
                //else if (this.cmbSearchBy.Text == Resource.ItemName)
                //    SearchBy = "ITEMNAME";
                else if (this.cmbSearchBy.Text == Resource.CustName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.CustRef)
                    SearchBy = "NUMATCARD";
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
                DataTable dt = objDelivryController.GetDeliveryData("All",this.txtSearch.Text, SearchBy, strOperator, this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvDelivery.Rows.Clear();
                    dgvDelivery.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvDelivery.Rows.Add();
                        var row = dgvDelivery.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        //row.Cells["colCustRef"].Value = dr["NUMATCARD"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleLoadDate"].Value = Convert.ToDateTime(dr["VEHICLELOADDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleLoadTime"].Value = dr["VEHICLELOADTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];                        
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

        private void dgvDelivery_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vDocNo = Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colDOCNO"].Value);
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
                PopulateDeliveryGrid();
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
                this.cmbSearchBy.SelectedIndex = 3;
                PopulateDeliveryGrid();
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
                PopulateDeliveryGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDateTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateDeliveryGrid();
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
                PopulateDeliveryGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
