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
    public partial class frmInvReportGrid : Form
    {
        string strForm;
        GeneralController objGC = new GeneralController();
        public frmInvReportGrid()
        {
            InitializeComponent();
        }
        public frmInvReportGrid(string strform)
        {
            InitializeComponent();
            SetDataFromResources();
            this.strForm = strform;
            if (strform == "GoodsReceipt")
            {
                this.Text = Resource.GoodsReceipt + " " + Resource.Report + " " + Resource.SelectionGrid;                
            }
            else if (strform == "GoodsIssue")
            {
                this.Text = Resource.GoodsIssue + " " + Resource.Report + " " + Resource.SelectionGrid;
            }
            else if (strform == "GoodTransfer")
            {
                this.Text = Resource.InventoryTransfer + " " + Resource.Report + " " + Resource.SelectionGrid;
            }
        }
        private void SetDataFromResources()
        {
            try
            {
                this.lblFromDate.Text = Resource.FromDate;
                this.lblToDate.Text = Resource.ToDate;
                this.lblItem.Text = Resource.ItemCode;
                this.lblVehicleNo.Text = Resource.VehicleNo;
                this.lblDriver.Text = Resource.DriverName;
                this.btnPrint.Text = Resource.Print;
                this.btnCancel.Text = Resource.Cancel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                if (this.strForm == "GoodsReceipt")
                    objWBAReports.reportName = WBAReportsName.GoodsReceiptReport;
                else if(this.strForm == "GoodsIssue")
                    objWBAReports.reportName = WBAReportsName.GoodsIssueReport;
                else if (this.strForm == "GoodsTransfer")
                    objWBAReports.reportName = WBAReportsName.GoodsTransferReport;
                objWBAReports.FromDate = this.dtpFromDate.Value.Date;
                objWBAReports.ToDate = this.dtpToDate.Value.Date;               
                if (!string.IsNullOrEmpty(txtItemCode.Text))
                    objWBAReports.ItemCode = txtItemCode.Text;
                if (!string.IsNullOrEmpty(cmbDriver.Text))
                    objWBAReports.strDriverName = cmbDriver.Text;
                if (!string.IsNullOrEmpty(cmbVehicle.Text))
                    objWBAReports.strVehicleNo = cmbVehicle.Text;
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void frmInvReportGrid_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeDriverData();
                InitializeVehicleData();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeVehicleData()
        {
            try
            {
                try
                {
                    DataTable dt = objGC.GetVehicleNoData(strForm);
                    DataRow dr = dt.NewRow();
                    dt.Rows.InsertAt(dr, 0);
                    
                    
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        cmbVehicle.DataSource = dt;
                        cmbVehicle.DisplayMember = "VEHICLENO";
                        cmbVehicle.ValueMember = "VEHICLENO";
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void InitializeDriverData()
        {
            try
            {
                DataTable dt = objGC.GetDriverData(strForm);
                DataRow dr = dt.NewRow();
                dt.Rows.InsertAt(dr, 0);
                if (dt != null && dt.Rows.Count > 0)
                {
                    cmbDriver.DataSource = dt;
                    cmbDriver.DisplayMember = "DRIVERNAME";
                    cmbDriver.ValueMember = "DRIVERNAME";
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        private void btnItemCode_Click(object sender, EventArgs e)
        {
            try
            {
                    frmItemList frmItem = new frmItemList();
                    frmItem.ShowDialog(this);
                    if (frmItem.vItemCode != "")
                    {
                        txtItemCode.Text = frmItem.vItemCode;
                        txtItemName.Text = frmItem.vItemName;
                    }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                txtItemCode.Text = "";
                txtItemName.Text = "";
                cmbDriver.SelectedIndex = 0;
                cmbVehicle.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
