using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;
using WeighBridgeApplication.Reports;

namespace WeighBridgeApplication
{
    public partial class frmGoodsReceiptPOManual : Form
    {
        
        private GoodsReceiptPOController objGRPOController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsUomCodes objUomCode;
        private clsLabResults objLabResults;
        private clsPM ObjPM;
        private clsParameterMasterM ObjPMResults;
        private clsHeaderInfo objHeaderInfo;
        private clsDetailInfo objDetailInfo;
        private clsVehicleDetail objVehicleDetail;
        private int DocNo;
        private int PONo;
        private decimal Qty,ExpectedSecondWt,perTon,TotalLog, WheatLoadedTon,CustomFee,TestFee;
        private decimal GrossWeight;
        private decimal TareWeight,NetWeight,netWt ,StdNetWeight, VendQty,Deduction;
        private decimal factor = 1000m;
        private decimal Weight, Density, PostedWeight, PurchasePrice;
        private decimal PurchaseQty, InventoryQty, STDensity, STLitres;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode, path,Session;
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b", AuthType;
        private string strQCNo;
        string SAPDocNum = "";
        private DataTable dtDeleteTempVendData,dtDriverDetail;
        DateTime vdate;
        private string QCReqStatus = "";
        #region Start Code for Helper Methods
        void setIntegerAllowedOnly(object sender, KeyPressEventArgs e)
        {
            if (allowedCharacterSet.Contains(e.KeyChar.ToString()))
            {
                if (e.KeyChar.ToString() == "." && (sender as TextBox).Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void SetDataFromResources()
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.DocNo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.VendorName);
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);
                this.cmbSearchBy.Items.Add(Resource.DriverName);
                this.cmbOperator.Items.Clear();
                this.cmbOperator.Items.Add(Resource.StartsWith);
                this.cmbOperator.Items.Add(Resource.EndsWith);
                this.cmbOperator.Items.Add(Resource.Contains);
                this.cmbOperator.Items.Add(Resource.EqualTo);
                this.lblSAPNo.Text = Resource.SAPNo;
                this.lblScale1.Text = Resource.LeftScale;
                this.lblScale2.Text = Resource.RightScale;
                this.btnGetWeight.Text = Resource.GetWeight;
                this.rdbScale1.Text = Resource.LeftScale;
                this.rdbScale2.Text = Resource.RightScale;
                this.lblDocNo.Text = Resource.DocNo;
                this.lblDocDate.Text = Resource.DocDate;
                this.lblDocStatus.Text = Resource.Status;
                this.lblItemName.Text = Resource.ItemName;
                //this.lblCardName.Text = Resource.VendorName;
                this.lblDriverName.Text = Resource.DriverName;
                this.lblDriverCNIC.Text = Resource.DriverCNIC;
                this.lblDriverTel.Text = Resource.DriverTel;
                this.lblDriverAddress.Text = Resource.DriverAdd;
                this.lblVehicleNo.Text = Resource.VehicleNo;
                this.lblVehicle1.Text = Resource.Vehicle;
                this.lblVehicle2.Text = Resource.Vehicle;
                this.lblVehicleArrDate.Text = Resource.ArrDate;
                this.lblVehicleArrTime.Text = Resource.ArrTime;
                this.lblVehicleDisDate.Text = Resource.DisDate;
                this.lblVehicleDisTime.Text = Resource.DisTime;
                this.lblGrossWeightKg.Text = Resource.GrossWeight;
                this.lblGrossWeightTon.Text = Resource.GrossWeight;
                this.lblTareWeightKg.Text = Resource.TareWeight;
                this.lblTareWeightTon.Text = Resource.TareWeight;
                this.lblNetWeightKg.Text = Resource.NetWeight;
                this.lblNetWeightTon.Text = Resource.NetWeight;
                this.lblISFarmerDriver.Text = Resource.FarmerisDriver;               
                this.lblStatusRemarks.Text = Resource.StatusRemarks;
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;               
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardName.HeaderText = Resource.VendorName;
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
                this.btnAdd.Text = Resource.Add;
                this.btnCancel.Text = Resource.Cancel;
                this.btnPrint.Text = Resource.Print;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.lblPostStatus.Text = Resource.PostStatus;
                this.lblDateFrom.Text = Resource.DateFrom;
                this.lblDateTo.Text = Resource.DateTo;
                this.lblISFarmerDriver.Text = Resource.FarmerisDriver;
            }
            catch(Exception ex)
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
                    cmbVehicleNo.Items.Clear();
                    DataTable dt = objGeneralController.GetVehicleNoData("Vendor");
                    DataRow dr = dt.NewRow();
                    dt.Rows.InsertAt(dr, 0);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        cmbVehicleNo.DataSource = dt;
                        cmbVehicleNo.DisplayMember = "VEHICLENO";
                        cmbVehicleNo.ValueMember = "VEHICLENO";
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
        private clsHeaderInfo PopulateObject()
        {
            try
            {
                objHeaderInfo = new clsHeaderInfo();
                objDetailInfo = new clsDetailInfo();
                List<clsDetailInfo> lst = new List<clsDetailInfo>();
                int.TryParse(this.txtDocNo.Text, out this.DocNo);
                objHeaderInfo.DocNo = this.DocNo;
                objHeaderInfo.DocDate = this.dtpDocDate.Value.Date;
                if (this.rdbScale1.Checked == true)
                    objHeaderInfo.Scale = "Scale1";
                else
                    objHeaderInfo.Scale = "Scale2";
                objHeaderInfo.BPLId = Convert.ToString(this.cmbBranch.SelectedValue);
                objHeaderInfo.Status = this.cmbStatus.Text;
                objHeaderInfo.CardName = this.txtCardName.Text;
                objHeaderInfo.VehcileNo = this.cmbVehicleNo.Text.Trim();
                objHeaderInfo.DriverName = this.txtDriverName.Text.Trim();
                objHeaderInfo.DriverCNIC = this.txtDriverCNIC.Text.Trim();
                objHeaderInfo.DriverTel = this.txtDriverTel.Text.Trim();
                objHeaderInfo.DriverAddress = this.txtDriverAddress.Text.Trim();
                objHeaderInfo.VehicleArrDate = this.dtpVehicleArrDate.Value.Date;
                objHeaderInfo.VehicleArrTime = this.dtpVehicleArrTime.Text.Trim();
                if (!string.IsNullOrEmpty(this.dtpVehicleDisTime.Text.Trim()))
                {
                    objHeaderInfo.VehicleDisDate = this.dtpVehicleDisDate.Value.Date;
                    objHeaderInfo.VehicleDisTime = this.dtpVehicleDisTime.Text.Trim();
                }
                else
                {
                    objHeaderInfo.VehicleDisDate = Convert.ToDateTime("01/01/1900");
                    objHeaderInfo.VehicleDisTime = "00:00:00";
                }
                //objHeaderInfo.VehicleDisDate = this.dtpVehicleDisDate.Value.Date;
                //objHeaderInfo.VehicleDisTime = this.dtpVehicleDisTime.Text.Trim();
                objHeaderInfo.IsFarmerDriver = this.cbxisFarDriver.Text.Trim();
                objHeaderInfo.StatusRemarks = this.txtStatusRemarks.Text;
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.Station = UserAuthorization.Station;                
                objDetailInfo.ItemName = this.txtItemName.Text;
                objDetailInfo.UOM = this.txtUOM.Text;
                objDetailInfo.LineNum = 1;
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.Qty);
                objDetailInfo.GrossWeightKgs = this.Qty;
                decimal.TryParse(this.txtGrossWeightTons.Text, out this.Qty);
                objDetailInfo.GrossWeightTons = this.Qty;
                decimal.TryParse(this.txtTareWeightKG.Text, out this.Qty);
                objDetailInfo.TareWeightKgs = this.Qty;
                decimal.TryParse(this.txtTareWeightTons.Text, out this.Qty);
                objDetailInfo.TareWeightTons = this.Qty;
                decimal.TryParse(this.txtNetWeightKG.Text, out this.Qty);
                objDetailInfo.NetWeightKgs = this.Qty;
                decimal.TryParse(this.txtNetWeightTons.Text, out this.Qty);
                objDetailInfo.NetWeightTons = this.Qty;                
                lst.Add(objDetailInfo);
                objHeaderInfo.LstDetailInfo = lst; 
                return objHeaderInfo;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void LockFields()
        {
            try
            {
                this.dtpDocDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.rdbScale1.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.rdbScale2.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.cmbStatus.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";                
                this.cmbVehicleNo.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtDriverName.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtDriverCNIC.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtDriverTel.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtDriverAddress.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.dtpVehicleArrDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleArrTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleDisDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleDisTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtGrossWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtTareWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";               
                this.txtStatusRemarks.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtUOM.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnDPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnChangeLog.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnGetWeight.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearFields()
        {
            try
            {
                this.txtSAPNo.Text = "";
                this.txtWeight.Text = "";
                this.txtWeight1.Text = "";
                this.txtWeight2.Text = "";
                this.txtDocNo.Tag = "";
                this.txtDocNo.Text = "";
                this.dtpDocDate.Value = DateTime.Today;
                this.cmbStatus.SelectedIndex = 0;
                this.txtCardName.Text = "";
                this.txtItemName.Text = "";
                this.cmbVehicleNo.Text = "";
                this.txtDriverName.Text = "";
                this.txtDriverCNIC.Text = "";
                this.txtDriverTel.Text = "";
                this.txtDriverAddress.Text = "";
                this.dtpVehicleArrDate.Value = DateTime.Today;
                this.dtpVehicleArrTime.Value = DateTime.Now;
                this.txtGrossWeightKG.Text = "";
                this.txtGrossWeightTons.Text = "";
                this.txtTareWeightKG.Text = "";
                this.txtTareWeightTons.Text = "";
                this.txtNetWeightKG.Text = "";
                this.txtNetWeightTons.Text = "";
                this.cbxisFarDriver.SelectedIndex = 0;
                this.txtStatusRemarks.Text = "";
                this.txtStatusRemarks.Text = "KG";
                this.btnAdd.Text = "Add";
                Set2ndDateFormat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void InitializeBranches()
        {
            try
            {
                cmbBranch.Items.Clear();
                objGeneralController = new GeneralController();
                DataTable dt = objGeneralController.GetUserBranches();
                if (dt != null && dt.Rows.Count > 0)
                {
                    cmbBranch.DataSource = dt.DefaultView;
                    cmbBranch.BindingContext = new BindingContext();
                    cmbBranch.DisplayMember = "BPLName";
                    cmbBranch.ValueMember = "BPLId";                    
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void PopulateGRPOGrid()
        {
            try
            {
                string SearchBy ="";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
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

                DataTable dt = objGRPOController.GetManualGRPOData(cmbPostStatus.Text,this.txtSearch.Text,SearchBy,strOperator, this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
                dgvUnpostedGrpo.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {                    
                    dgvUnpostedGrpo.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvUnpostedGrpo.Rows.Add();
                        var row = dgvUnpostedGrpo.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        try
                        {
                            row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                            row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                            row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        }
                        catch(Exception ex1)
                        {
                            row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToShortDateString();
                            row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToShortDateString();
                            row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToShortDateString();
                        }
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colBPLId"].Value = dr["BPLId"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERAdd"];
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colFarmerIsDriver"].Value = dr["FARMERISDRIVER"];                        
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];                        
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colUOM"].Value = dr["UOM"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"])/this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##"); 
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                        
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateSearchedGRPO(string status,string Search,string SearchBy)
        {
            try
            {
                DataTable dt = objGRPOController.GetGRPOData(status,Search,SearchBy);
                dgvUnpostedGrpo.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {                    
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvUnpostedGrpo.Rows.Add();
                        var row = dgvUnpostedGrpo.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERAdd"];
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colFarmerIsDriver"].Value = dr["FARMERISDRIVER"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }        
        /// <summary>
        /// 
        /// </summary>
        private void Post2SAP()
        {
            try
            {
                string Type = UserAuthorization.PostMethod;
                if (Type == "ServiceLayer")
                {
                    string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                    SendRequest("Login", "POST", body);
                    body = PrepareRequestBody();
                    SendRequest("OSTD", "POST", body);
                    SendRequest("Logout", "POST", "");
                }
                else
                {
                    SAPbobsCOM.Company companyObject = new SAPbobsCOM.Company();
                    companyObject.Server = UserAuthorization.Server;
                    companyObject.SLDServer = UserAuthorization.SLDServer;
                    companyObject.LicenseServer = UserAuthorization.LicenseServer;
                    companyObject.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                    companyObject.DbUserName = UserAuthorization.DbUserName;
                    companyObject.DbPassword = UserAuthorization.DbPassword;
                    companyObject.CompanyDB = UserAuthorization.CompanyDB;
                    companyObject.UserName = UserAuthorization.SAPUserName;
                    companyObject.Password = UserAuthorization.SAPPassword;
                    companyObject.UseTrusted = false;
                    int checkConnection = -1;
                    checkConnection = companyObject.Connect();
                    if (checkConnection != 0)
                    {
                        string Message = companyObject.GetLastErrorDescription();
                        //objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, Message);
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        SAPbobsCOM.Documents grpo = companyObject.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
                        grpo.Series = UserAuthorization.GRPOSeries;
                        grpo.DocDate = this.dtpVehicleDisDate.Value.Date;                        
                        grpo.UserFields.Fields.Item("U_VehicleNo").Value = this.cmbVehicleNo.Text;
                        grpo.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                        grpo.UserFields.Fields.Item("U_DriverCNIC").Value = this.txtDriverCNIC.Text;
                        grpo.UserFields.Fields.Item("U_DriverTel").Value = this.txtDriverTel.Text;
                        grpo.UserFields.Fields.Item("U_DriverAddress").Value = this.txtDriverAddress.Text;

                        Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                        grpo.UserFields.Fields.Item("U_1stWeight").Value = Convert.ToDouble(this.GrossWeight);
                        Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                        grpo.UserFields.Fields.Item("U_2ndWeight").Value = Convert.ToDouble(this.TareWeight);
                        grpo.UserFields.Fields.Item("U_FarmerIsDriver").Value = this.cbxisFarDriver.Text;
                        
                        grpo.UserFields.Fields.Item("U_NetWeight").Value = Convert.ToDecimal(this.txtNetWeightKG.Text);
                        
                        grpo.UserFields.Fields.Item("U_AppDoc").Value = this.txtDocNo.Text;
                        grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                        
                        Decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                        
                        grpo.Lines.BaseType = 22;
                        
                        grpo.Lines.Quantity = Convert.ToDouble(this.PurchaseQty);
                        //grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
                        //grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                        //grpo.Lines.UserFields.Fields.Item("U_DriverCNIC").Value = this.txtDriverCNIC.Text;
                        //grpo.Lines.UserFields.Fields.Item("U_DriverTel").Value = this.txtDriverTel.Text;
                        //grpo.Lines.UserFields.Fields.Item("U_DriverAddress").Value = this.txtDriverAddress.Text;
                        grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = this.dtpVehicleArrDate.Value.Date;
                        grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = this.dtpVehicleArrTime.Text;
                        grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = this.dtpVehicleDisDate.Value.Date;
                        grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = this.dtpVehicleDisTime.Text;
                       
                        grpo.Lines.UserFields.Fields.Item("U_Status").Value = this.cmbStatus.Text == "Pending" ? "1" : "4";
                        //grpo.Lines.UserFields.Fields.Item("U_Remarks1").Value = this.txtRemarks1.Text;
                        //grpo.Lines.UserFields.Fields.Item("U_Remarks2").Value = this.txtRemarks2.Text;
                        grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = this.txtStatusRemarks.Text;
                        grpo.Lines.UserFields.Fields.Item("U_WBNum").Value = this.txtDocNo.Text;
                       
                        grpo.Lines.UserFields.Fields.Item("U_Density").Value = Convert.ToDouble(this.Density);
                        grpo.Lines.UserFields.Fields.Item("U_STDensity").Value = Convert.ToDouble(this.STDensity);
                        grpo.Lines.UserFields.Fields.Item("U_STLitres").Value = Convert.ToDouble(this.STLitres);
                        grpo.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                        int grpono = grpo.Add();
                        if (grpono != 0)
                        {
                            string Message = companyObject.GetLastErrorDescription();
                           // objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, Message);
                            MessageBox.Show(Message);
                        }
                        else
                        {
                            if (grpo.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                            {
                                this.txtSAPNo.Text = grpo.DocNum.ToString();
                               // objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, "OK-" + grpo.DocNum);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string PrepareRequestBody()
        {
            try
            {
                Decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                Decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                Decimal.TryParse(this.txtNetWeightKG.Text, out NetWeight);


                string docdate = this.dtpDocDate.Value.Date.Year.ToString() + this.dtpDocDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpDocDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string body = "{\"U_DocDate\":\"" + disdate + "\",\"U_WB\":\"" + this.txtDocNo.Text + "\",\"U_Vehicle\":\"" + this.cmbVehicleNo.Text + "\",\"U_Driver\":\"" + this.txtDriverName.Text + "\"," + "\"U_CNIC\":\"" + this.txtDriverCNIC.Text + "\"," +
                               "\"U_Type\":\"" + this.cmbStatus.Text + "\"," + "\"Remark\":\"" + this.txtStatusRemarks.Text + "\",\"U_CardName\":\"" + this.txtCardName.Text + "\"," +

                "\"STD1Collection\": " +
                    "[ {\"U_Description\":\"" + this.txtItemName.Text +  "\",\"U_GW\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_TW\":\"" + Convert.ToDouble(this.TareWeight) +
                    "\",\"U_NW\":\"" + Convert.ToDouble(this.NetWeight) + "\",\"U_UoM\":\"" + this.txtUOM.Text + "\"}]}";
                return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }       
        void SendRequest(string url, string method, string body)
        {
            try
            {
                this.SAPDocNum = "";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://"+UserAuthorization.IP+":50000/b1s/v1/" + url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = method;
                string AAa = "https://" + UserAuthorization.IP + ":50000/b1s/v1/" + url;
                httpWebRequest.KeepAlive = true;
                httpWebRequest.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                httpWebRequest.Headers.Add("B1S-WCFCompatible", "true");
                httpWebRequest.Headers.Add("B1S-MetadataWithoutSession", "true");
                httpWebRequest.Accept = "*/*";
                httpWebRequest.ServicePoint.Expect100Continue = false;
                httpWebRequest.Headers.Add("Accept-Encoding", "gzip, deflate, br");
                if (!string.IsNullOrEmpty(Session))
                    httpWebRequest.Headers.Add("Cookie", "B1SESSION=" + Session);
                httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip;
                if (!string.IsNullOrEmpty(body))
                {
                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        streamWriter.Write(body);
                    }
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string result = streamReader.ReadToEnd();
                    if (!string.IsNullOrEmpty(result) && url == "Login")
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        Session = (string)obj["SessionId"];
                    }
                    else if (!string.IsNullOrEmpty(result) && url == "PurchaseDeliveryNotes" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        this.txtSAPNo.Text = SAPDocNum;
                        objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, "OK-" + SAPDocNum, SAPDocNum);
                    }
                }
            }
            catch (WebException ex)
            {
                var result = "";
                WebResponse aa = ex.Response;
                using (var streamReader = new StreamReader(aa.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    if (result.Contains("error"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        var error = obj["error"]["message"];
                        result = (string)error["value"];
                    }
                    MessageBox.Show(result);
                }
                if(url == "PurchaseDeliveryNotes")
                {
                    objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, result,"0");
                    MessageBox.Show(result);
                }          
            }
        }
        private bool ValidateData()
        {
            try
            {
                string strMessage = "";
                int Counter = 1;
                bool vFlag = true;
                
                if (string.IsNullOrEmpty(this.cmbVehicleNo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.VehicleNoMsg+". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDriverName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.DriverNameMsg+". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                if (GrossWeight <= 0 && this.cmbStatus.Text == "Inward")
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.GrossWeightMsg+". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                if (TareWeight <= 0 && this.cmbStatus.Text == "Outward")
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.TareWeightMsg + ". \n";
                    Counter++;
                }
                if (strMessage != string.Empty)
                {
                    MessageBox.Show(strMessage, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    vFlag = false;
                }
                return vFlag;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        #endregion End Code for Helper Methods
        public frmGoodsReceiptPOManual()            
        {
            try
            {
                InitializeComponent();
                dtDeleteTempVendData = new DataTable();
                dtDeleteTempVendData.Columns.Add("DocNum", typeof(int));
                try
                {
                    objGRPOController = new GoodsReceiptPOController();
                    objGeneralController = new GeneralController();
                    objAController = new AuthenticationController();
                    objUomCode = new clsUomCodes();
                   serialPort1 = new SerialPort(UserAuthorization.CommPort1 , 9600, Parity.None, 8, StopBits.One);
                    serialPort1.Handshake = Handshake.None;
                    serialPort1.DataReceived += new SerialDataReceivedEventHandler(sp_DataReceived1);
                    serialPort1.ReadTimeout = 500;
                    serialPort1.WriteTimeout = 500;
                    //serialPort1.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(UserAuthorization.CommPort1 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                try
                {
                    serialPort2 = new SerialPort(UserAuthorization.CommPort2, 9600, Parity.None, 8, StopBits.One);
                    serialPort2.Handshake = Handshake.None;
                    serialPort2.DataReceived += new SerialDataReceivedEventHandler(sp_DataReceived2);
                    serialPort2.ReadTimeout = 500;
                    serialPort2.WriteTimeout = 500;
                    //serialPort2.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                } 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void sp_DataReceived1(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                Thread.Sleep(500);
                if (serialPort1.IsOpen == true)
                {
                    string PortData = serialPort1.ReadExisting();
                    int index = PortData.IndexOf("!");
                    if (index > 0)
                    {
                        string data = PortData.Substring(index + 4, 6);
                        this.BeginInvoke(new SetTextDeleg1(si_DataReceived1), new object[] { data });
                    }
                    else
                    {
                        string data = "";
                        this.BeginInvoke(new SetTextDeleg1(si_DataReceived1), new object[] { data });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("sp_DataReceived1 catch " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void si_DataReceived1(string data)
        {
            try
            {
                decimal.TryParse(data, out Weight);
                this.txtWeight1.Text = this.Weight.ToString("####0.####");
            }
            catch (Exception ex)
            {
                MessageBox.Show("si_DataReceived catch " + ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        void sp_DataReceived2(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                Thread.Sleep(500);
                if (serialPort2.IsOpen == true)
                {
                    string PortData = serialPort2.ReadExisting();
                    int index = PortData.IndexOf("!");
                    if (index > 0)
                    {
                        string data = PortData.Substring(index + 4, 6);
                        this.BeginInvoke(new SetTextDeleg1(si_DataReceived2), new object[] { data });
                    }
                    else
                    {
                        string data = "";
                        this.BeginInvoke(new SetTextDeleg1(si_DataReceived2), new object[] { data });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("sp_DataReceived2 catch " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void si_DataReceived2(string data)
        {
            try
            {
                decimal.TryParse(data, out Weight);
                this.txtWeight2.Text = this.Weight.ToString("####0.####");
            }
            catch (Exception ex)
            {
                MessageBox.Show("si_DataReceived catch 2" + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void frmGoodsReceiptPO_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
                path = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                InitializeVehicleData();
                InitializeBranches();
                this.cmbSearchBy.SelectedIndex = 3;
                this.cmbOperator.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 2;
                this.rdbScale1.Checked = true;                
                this.cbxisFarDriver.SelectedIndex = 0;
                if (this.cmbBranch.Items.Count > 0)
                    cmbBranch.SelectedIndex = 0;
                this.txtUOM.Text = "KG";
                Set2ndDateFormat();
                PopulateGRPOGrid();
                this.mode = "New";                
                this.AuthType = objAController.GetAuthenticationType("Direct Weight Slip");
                LockFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnGetWeight_Click(object sender, EventArgs e)
        {
            try
            {
                if (rdbScale1.Checked == true)
                {
                    this.txtWeight.Text = txtWeight1.Text;
                }
                else
                {
                    this.txtWeight.Text = txtWeight2.Text;
                }
                if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                {
                    if (this.cmbStatus.Text == "Inward")
                    {
                        this.txtGrossWeightKG.Text = this.txtWeight.Text;
                        decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                        this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                    }
                    else
                    {
                        this.txtTareWeightKG.Text = this.txtWeight.Text;
                        decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                        this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                    }
                    this.dtpVehicleArrDate.Value = DateTime.Today;
                    this.dtpVehicleArrTime.Value = DateTime.Now;
                }
                else
                {
                    if (this.cmbStatus.Text == "Inward")
                    {
                        this.txtTareWeightKG.Text = this.txtWeight.Text;
                        decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                        this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                    }
                    else
                    {
                        this.txtGrossWeightKG.Text = this.txtWeight.Text;
                        decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                        this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                    }
                    Set2ndDateFormat();
                    this.dtpVehicleDisDate.Value = DateTime.Today;
                    this.dtpVehicleDisTime.Value = DateTime.Now;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    this.txtDocNo.Text = objGRPOController.InsertManualGRPOData(PopulateObject());
                    decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                    decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                    if (this.TareWeight > 0 && GrossWeight > 0)
                    {
                        if (MessageBox.Show("Sure you want to Post data to SAP?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            Post2SAP();
                            this.mode = "Posted";
                            LockFields();
                        }
                        try
                        {
                            ReportDocument report = new ReportDocument();
                            report.Load(path + "ManualGRPOLayout.rpt");
                            report.Refresh();
                            ParameterFields fields = new ParameterFields();
                            ParameterFieldDefinitions fielDef = report.DataDefinition.ParameterFields;
                            ParameterDiscreteValue discVal1 = new ParameterDiscreteValue();
                            ParameterFieldDefinition fielLoc1;
                            ParameterValues paraVals1;
                            fielLoc1 = fielDef["DocNo"];
                            paraVals1 = new ParameterValues();
                            paraVals1 = fielLoc1.CurrentValues;
                            discVal1.Value = Convert.ToInt32(txtDocNo.Text);
                            paraVals1.Add(discVal1);
                            fielLoc1.ApplyCurrentValues(paraVals1);
                            SetReportDatabaseConnection(report);
                            report.PrintToPrinter(1, false, 1, 1);
                            report.Close();
                            report.Dispose();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message.ToString());
                        }
                    }
                    ClearFields();
                    mode = "New";
                    LockFields();
                    PopulateGRPOGrid();
                }
            }
            catch (Exception ex)
            {
                this.btnAdd.Enabled = true;
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "New";
                LockFields();
                ClearFields();
                this.btnAdd.Text = Resource.Add;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvUnpostedGrpo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    this.txtDocNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.txtDocNo.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpDocDate.Value = vdate;
                    this.rdbScale1.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbBranch.SelectedValue = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colBPLID"].Value);
                    this.cmbStatus.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.txtItemName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colItemName"].Value);
                    this.cmbVehicleNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.txtDriverCNIC.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverCNIC"].Value);
                    this.txtDriverTel.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverTel"].Value);
                    this.txtDriverAddress.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverAdd"].Value);

                    this.txtGrossWeightKG.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightTons.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colGrossWeightTons"].Value);
                    this.txtTareWeightKG.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightTons.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTareWeightTons"].Value);
                    this.txtNetWeightKG.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colNetWeightKG"].Value);
                    this.txtNetWeightTons.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colNetWeightTons"].Value);
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleArrDate.Value = vdate;
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    Set2ndDateFormat();
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleDisDate.Value = vdate;
                    this.dtpVehicleDisTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisTime"].Value);
                    this.txtStatusRemarks.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    this.cbxisFarDriver.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colFarmerIsDriver"].Value);
                    this.txtUOM.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colUOM"].Value);

                    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                    this.btnAdd.Text = Resource.Update;
                    if (Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSAPNo"].Value) > 0)
                        this.mode = "Posted";
                    else
                        this.mode = "Save";
                    LockFields();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateGRPOGrid();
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
                this.cmbSearchBy.SelectedIndex = 3;
                this.cmbOperator.SelectedIndex = 0;
                this.txtSearch.Text = "";
                PopulateGRPOGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                frmGRPOListManual frmGRPOList = new frmGRPOListManual();
                frmGRPOList.ShowDialog(this);
                if (frmGRPOList.vDocNo != 0)
                {
                    this.txtDocNo.Text = frmGRPOList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    DataTable dt = objGRPOController.GetManualGRPODATAByDocNo(this.txtDocNo.Text);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                        rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                        rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                        this.cmbBranch.SelectedValue = Convert.ToString(dt.Rows[0]["BPLID"]);
                        this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);
                        this.txtCardName.Text = Convert.ToString(dt.Rows[0]["CARDNAME"]);
                        this.txtItemName.Text = Convert.ToString(dt.Rows[0]["ITEMNAME"]);
                        this.cmbVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.txtDriverCNIC.Text = Convert.ToString(dt.Rows[0]["DRIVERCNIC"]);
                        this.txtDriverTel.Text = Convert.ToString(dt.Rows[0]["DRIVERTEL"]);
                        this.txtDriverAddress.Text = Convert.ToString(dt.Rows[0]["DRIVERADD"]);
                        this.txtGrossWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                        this.txtGrossWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"])/factor).ToString("###0.##");
                        this.txtTareWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                        this.txtTareWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]) / factor).ToString("###0.##");
                        this.txtNetWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]).ToString("###0.##");
                        this.txtNetWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]) / factor).ToString("###0.##");
                        this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                        this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);
                        Set2ndDateFormat();
                        this.dtpVehicleDisDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEDISCHDATE"]);
                        this.dtpVehicleDisTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEDISCHTIME"]);
                        this.txtStatusRemarks.Text = Convert.ToString(dt.Rows[0]["STATUSREMARKS"]);
                        this.cbxisFarDriver.Text = Convert.ToString(dt.Rows[0]["FARMERISDRIVER"]);
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("######");
                        this.txtUOM.Text = Convert.ToString(dt.Rows[0]["UOM"]);
                        if (Convert.ToInt32(dt.Rows[0]["SAPNO"]) > 0)
                            this.mode = "Posted";
                        else
                            this.mode = "Save";
                        LockFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Set2ndDateFormat()
        {
            try
            {
                decimal firstWeight = 0;
                decimal SecWeight = 0;
                decimal.TryParse(this.txtGrossWeightKG.Text, out firstWeight);
                decimal.TryParse(this.txtTareWeightKG.Text, out SecWeight);
                if (firstWeight == 0 || SecWeight == 0)
                {
                    this.dtpVehicleDisDate.Value = Convert.ToDateTime("01/01/1900");
                    this.dtpVehicleDisDate.CustomFormat = " ";
                    this.dtpVehicleDisTime.Format = DateTimePickerFormat.Custom;
                    this.dtpVehicleDisTime.CustomFormat = " ";
                }
                else
                {
                    this.dtpVehicleDisDate.CustomFormat = "dd/MM/yyyy";
                    this.dtpVehicleDisTime.Format = DateTimePickerFormat.Time;
                    this.dtpVehicleDisTime.CustomFormat = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmGoodsReceiptPO_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                serialPort1.Close();
                serialPort2.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void txtGrossWeightKG_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                setIntegerAllowedOnly(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void txtTareWeightKG_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                setIntegerAllowedOnly(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

         private void cmbPostStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateGRPOGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtGrossWeightKG_Leave(object sender, EventArgs e)
        {
            try
            {
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                if (this.TareWeight > 0 && this.GrossWeight > 0)
                {
                    Set2ndDateFormat();
                    this.dtpVehicleDisDate.Value = DateTime.Today;
                    this.dtpVehicleDisTime.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTareWeightKG_Leave(object sender, EventArgs e)
        {
            try
            {
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                if (this.TareWeight > 0 && this.GrossWeight > 0)
                {
                    Set2ndDateFormat();
                    this.dtpVehicleDisDate.Value = DateTime.Today;
                    this.dtpVehicleDisTime.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChangeLog_Click(object sender, EventArgs e)
        {
            try
            {
                frmChangeLog frmChangeLog = new frmChangeLog("GRPOManual", this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtVehicleNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtDriverName.Focus();
            }
        }

        private void txtDriverName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.dtpVehicleArrDate.Focus();
            }
        }

        private void dtpVehicleArrDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.dtpVehicleArrTime.Focus();
            }
        }

        private void dtpVehicleArrTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                //this.txtRemarks1.Focus();
            }
        }

        private void dtpVehicleDisDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.dtpVehicleDisTime.Focus();
            }
        }

        private void dtpVehicleDisTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
               // this.txtRemarks2.Focus();
            }
        }

        private void txtStatusRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.btnAdd.Focus();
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

        private void dtpDocDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.cmbStatus.Focus();
            }
        }
        private void cmbVehicleNo_Leave(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(this.txtDocNo.Text) && !string.IsNullOrEmpty(this.cmbVehicleNo.Text))
                {
                    this.dtDriverDetail = objGeneralController.GetDriverDetailByVehicleNo("GRPO", this.cmbVehicleNo.Text);
                    if(this.dtDriverDetail != null && this.dtDriverDetail.Rows.Count > 0)
                    {
                        this.txtDriverName.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERNAME"]);
                        this.txtDriverCNIC.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERCNIC"]);
                        this.txtDriverTel.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERTEL"]);
                        this.txtDriverAddress.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERADD"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmbStatus_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtItemName.Focus();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.ManualGRPOLayout;
                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(path + "ManualGRPOLayout.rpt");
                report.Refresh();
                ParameterFields fields = new ParameterFields();
                ParameterFieldDefinitions fielDef = report.DataDefinition.ParameterFields;
                ParameterDiscreteValue discVal1 = new ParameterDiscreteValue();
                ParameterFieldDefinition fielLoc1;
                ParameterValues paraVals1;
                fielLoc1 = fielDef["DocNo"];
                paraVals1 = new ParameterValues();
                paraVals1 = fielLoc1.CurrentValues;
                discVal1.Value = Convert.ToInt32(txtDocNo.Text);
                paraVals1.Add(discVal1);
                fielLoc1.ApplyCurrentValues(paraVals1);
                SetReportDatabaseConnection(report);
                report.PrintToPrinter(1, false, 1, 1);
                report.Close();
                report.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        public static void SetReportDatabaseConnection(ReportDocument report)
        {
            try
            {
                String server = "", db = "", dbuser = "", dbpassword = "";

                server = UserAuthorization.IP;
                db = UserAuthorization.CompanyDB;
                dbuser = UserAuthorization.DbUserName;
                dbpassword = UserAuthorization.DbPassword;

                report.SetDatabaseLogon(dbuser, dbpassword, server, db);
                foreach (CrystalDecisions.CrystalReports.Engine.Table Table in report.Database.Tables)
                {
                    CrystalDecisions.Shared.TableLogOnInfo Logon;
                    Logon = Table.LogOnInfo;
                    Logon.ConnectionInfo = GetConnectionInfo(server, db, dbuser, dbpassword);

                    Table.ApplyLogOnInfo(Logon);

                }
                foreach (ReportDocument rpt in report.Subreports)
                {
                    rpt.SetDatabaseLogon(dbuser, dbpassword, server, db);
                    foreach (CrystalDecisions.CrystalReports.Engine.Table Table in rpt.Database.Tables)
                    {

                        CrystalDecisions.Shared.TableLogOnInfo Logon;
                        Logon = Table.LogOnInfo;
                        Logon.ConnectionInfo = GetConnectionInfo(server, db, dbuser, dbpassword);
                        Table.ApplyLogOnInfo(Logon);
                    }

                }
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                crConnectionInfo.DatabaseName = db;
                crConnectionInfo.Password = dbpassword;
                crConnectionInfo.UserID = dbuser;
                crConnectionInfo.ServerName = server;
                foreach (CrystalDecisions.CrystalReports.Engine.Section section in report.ReportDefinition.Sections)
                {
                    foreach (CrystalDecisions.CrystalReports.Engine.ReportObject reportObject in section.ReportObjects)
                    {
                        if (reportObject.Kind == ReportObjectKind.SubreportObject)
                        {
                            SubreportObject subReport = (SubreportObject)reportObject;
                            ReportDocument subDocument = subReport.OpenSubreport(subReport.SubreportName);

                            foreach (CrystalDecisions.CrystalReports.Engine.Table table in subDocument.Database.Tables)
                            {
                                TableLogOnInfo logOnInfo = table.LogOnInfo;
                                logOnInfo.ConnectionInfo = crConnectionInfo;
                                table.ApplyLogOnInfo(logOnInfo);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static ConnectionInfo GetConnectionInfo(string serverName, string databaseName, string userID, string password)
        {
            return new ConnectionInfo
            {
                ServerName = serverName,
                UserID = userID,
                Password = password,
                DatabaseName = databaseName,
                IntegratedSecurity = false,

                Type = ConnectionInfoType.CRQE
            };
        }

        
        
        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateGRPOGrid();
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
                PopulateGRPOGrid();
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
                PopulateGRPOGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmGoodsReceiptPO_Activated(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort1 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            try
            {
                serialPort2.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void frmGoodsReceiptPO_Deactivate(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Close();
                serialPort2.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
