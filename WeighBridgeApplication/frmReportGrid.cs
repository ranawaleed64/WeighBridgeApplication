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
    public partial class frmReportGrid : Form
    {
        string strForm;
        string BPType;
        GeneralController objGC = new GeneralController();
        public frmReportGrid()
        {
            InitializeComponent();
        }

        public frmReportGrid(string strform)
        {
            InitializeComponent();
            this.strForm = strform;
            if (strform == "GRPO")
            {
                this.Text = Resource.ReceivingReport + " " + Resource.SelectionGrid;
                lblBusinessPartner.Text = "Vendor";
            }
            else if (strform == "GoodsReturn")
            {
                this.Text = Resource.GoodsReturn + " " + Resource.Report + " " + Resource.SelectionGrid;
                lblBusinessPartner.Text = "Vendor";
            }
            else if (strform == "Return")
            {
                this.Text = Resource.SalesReturn + " " + Resource.Report + " " + Resource.SelectionGrid;
                lblBusinessPartner.Text = "Customer";
            }
            else
            {
                this.Text = Resource.DeliveryReport + " " + Resource.SelectionGrid;
                lblBusinessPartner.Text = "Customer";
            }
            SetDataFromResources();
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
                this.lblShowLiters.Text = Resource.ShowLiters;
                this.btnPrint.Text = Resource.Print;
                this.btnCancel.Text = Resource.Cancel;
                if (strForm == "GRPO" || strForm == "GoodsReturn")
                    this.lblBusinessPartner.Text = Resource.VendorCode;
                else
                    this.lblBusinessPartner.Text = Resource.CustCode;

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
                if (this.strForm == "GRPO")
                  objWBAReports.reportName = WBAReportsName.ReceivingReport;                    
                else if (this.strForm == "GoodsReturn")
                    objWBAReports.reportName = WBAReportsName.GoodsReturnReport;
                else if (this.strForm == "Delivery")
                    objWBAReports.reportName = WBAReportsName.DeliveryReport;
                else if (this.strForm == "Return")
                    objWBAReports.reportName = WBAReportsName.ReturnReport;
                objWBAReports.FromDate = this.dtpFromDate.Value.Date;
                objWBAReports.ToDate = this.dtpToDate.Value.Date;
                if (!string.IsNullOrEmpty(txtCardCode.Text))
                    objWBAReports.CardCode = this.txtCardCode.Text;
                if (!string.IsNullOrEmpty(txtItemCode.Text))
                    objWBAReports.ItemCode = txtItemCode.Text;
                if (!string.IsNullOrEmpty(cmbDriver.Text))
                    objWBAReports.strDriverName = cmbDriver.Text;
                if (!string.IsNullOrEmpty(cmbVehicle.Text))
                    objWBAReports.strVehicleNo = cmbVehicle.Text;
                objWBAReports.strIsShowLiters = this.cmbShowLiters.Text;
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void frmReportGrid_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeDriverData();
                InitializeVehicleData();
                this.cmbShowLiters.SelectedIndex = 0;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
            
        }

        private void InitializeVehicleData()
        {
            try
            {
                try
                {
                    if (this.strForm == "GRPO")
                        BPType = "Vendor";
                    else
                        BPType = "Customer";
                    DataTable dt = objGC.GetVehicleNoData(BPType);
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
                if (this.strForm == "GRPO")
                    BPType = "Vendor";
                else
                    BPType = "Customer";
                DataTable dt = objGC.GetDriverData(BPType);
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

        private void btnBPList_Click(object sender, EventArgs e)
        {
            try
            {


                if (this.strForm == "GRPO")
                {

                    frmBPList frmBP = new frmBPList("Vendor");
                    frmBP.ShowDialog(this);

                    if (frmBP.vCardCode!= "")//DataTable dt = objGC.GetBPData("Vendor");
                       
                    {
                        txtCardCode.Text = frmBP.vCardCode;
                        txtCardName.Text = frmBP.vCardName;
                    }
                }
                else
                {
                    frmBPList frmBP = new frmBPList("Customer");
                    frmBP.ShowDialog(this);

                    if (frmBP.vCardCode != "")//DataTable dt = objGC.GetBPData("Vendor");

                    {
                        txtCardCode.Text = frmBP.vCardCode;
                        txtCardName.Text = frmBP.vCardName;
                    }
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


                //if (this.strForm == "GRPO")
                //{

                    frmItemList frmItem = new frmItemList();
                    frmItem.ShowDialog(this);

                    if (frmItem.vItemCode != "")//DataTable dt = objGC.GetBPData("Vendor");

                    {
                        txtItemCode.Text = frmItem.vItemCode;
                        txtItemName.Text = frmItem.vItemName;
                    }
                //}
                //else
                //{
                //    frmBPList frmBP = new frmBPList("Customer");
                //    frmBP.ShowDialog(this);

                //    if (frmBP.vCardCode != "")//DataTable dt = objGC.GetBPData("Vendor");

                //    {
                //        txtCardCode.Text = frmBP.vCardCode;
                //        txtCardName.Text = frmBP.vCardName;
                //    }
                //}

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                txtCardCode.Text = "";
                txtCardName.Text = "";
                txtItemCode.Text = "";
                txtItemName.Text = "";
                cmbDriver.SelectedIndex = 0;
                cmbVehicle.SelectedIndex = 0;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
