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
    public partial class frmGoodsReturn: Form
    {
        
        private GoodsReceiptPOController objGRPOController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsUomCodes objUomCode;
        private clsLabResults objLabResults;
        private int DocNo;
        private int PONo;
        private decimal Qty;
        private decimal GrossWeight;
        private decimal TareWeight, NetWeight;
        private decimal factor = 1000m;
        private decimal Weight, Density, PostedWeight, PurchasePrice;
        private decimal PurchaseQty, InventoryQty, STDensity, STLitres;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode, path, Session;
        string SAPDocNum = "";
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b", AuthType;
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
                this.cmbSearchBy.Items.Add(Resource.GRPONo);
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
                this.lblGRPONo.Text = Resource.GRPONo;
                this.lblGRPODate.Text = Resource.GRPODate;
                this.lblDocNo.Text = Resource.DocNo;
                this.lblDocDate.Text = Resource.DocDate;
                this.lblDocStatus.Text = Resource.Status;
                this.lblGRPOQty.Text = Resource.GRPOQty;
                this.lblPOBalQty.Text = Resource.GRPORemainingQty;
                this.lblItemCode.Text = Resource.ItemCode;
                this.lblItemName.Text = Resource.ItemName;
                this.lblWhsCode.Text = Resource.WhsCode;
                this.lblWhsName.Text = Resource.WhsName;
                this.lblCardCode.Text = Resource.VendorCode;
                this.lblCardName.Text = Resource.VendorName;
                this.lblDriverName.Text = Resource.DriverName;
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
                this.lblStatusRemarks.Text = Resource.StatusRemarks;
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;
                this.colGRPONo.HeaderText = Resource.GRPONo;
                this.colGRPODate.HeaderText = Resource.GRPODate;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.VendorCode;
                this.colCardName.HeaderText = Resource.VendorName;
                this.colGRPOQty.HeaderText = Resource.GRPOQty;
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
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void Set2ndDateFormat()
        {
            try
            {
                decimal SecWeight = 0;
                decimal.TryParse(this.txtGrossWeightKG.Text, out SecWeight);
                if (SecWeight == 0)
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
        private clsHeaderInfo PopulateObject()
        {
            try
            {
                clsHeaderInfo objHeaderInfo = new clsHeaderInfo();
                clsDetailInfo objDetailInfo = new clsDetailInfo();
                List<clsDetailInfo> lst = new List<clsDetailInfo>();
                int.TryParse(this.txtDocNo.Text, out this.DocNo);
                objHeaderInfo.DocNo = this.DocNo;
                objHeaderInfo.DocDate = this.dtpDocDate.Value.Date;
                if (this.rdbScale1.Checked == true)
                    objHeaderInfo.Scale = "Scale1";
                else
                    objHeaderInfo.Scale = "Scale2";
                objHeaderInfo.Status = this.cmbStatus.Text;
                objHeaderInfo.CardCode = this.txtCardCode.Text;
                objHeaderInfo.CardName = this.txtCardName.Text;
                objHeaderInfo.VehcileNo = this.txtVehicleNo.Text;
                objHeaderInfo.DriverName = this.txtDriverName.Text;
                objHeaderInfo.DriverName = this.txtDriverName.Text.Trim();
                objHeaderInfo.DriverCNIC = this.txtDriverCNIC.Text.Trim();
                objHeaderInfo.DriverTel = this.txtDriverTel.Text.Trim();
                objHeaderInfo.VehicleArrDate = this.dtpVehicleArrDate.Value.Date;
                objHeaderInfo.VehicleArrTime = this.dtpVehicleArrTime.Text.Trim();
                //objHeaderInfo.VehicleDisDate = this.dtpVehicleDisDate.Value.Date;
                //objHeaderInfo.VehicleDisTime = this.dtpVehicleDisTime.Text.Trim();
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
                objHeaderInfo.Remarks1 = "";
                objHeaderInfo.Remarks2 = "";
                objHeaderInfo.StatusRemarks = this.txtStatusRemarks.Text;
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.Station = UserAuthorization.Station;

                int.TryParse(this.txtPONo.Text, out this.PONo);
                objDetailInfo.PONo = this.PONo;
                int.TryParse(Convert.ToString(this.txtPONo.Tag), out this.PONo);
                objDetailInfo.PODocEntry = this.PONo;
                int.TryParse(Convert.ToString(this.dtpPODate.Tag), out this.PONo);
                objDetailInfo.LineNum = this.PONo;
                objDetailInfo.PODate = this.dtpPODate.Value.Date;
               
                objDetailInfo.ItemCode = this.txtItemCode.Text;
                objDetailInfo.ItemName = this.txtItemName.Text;
                decimal.TryParse(this.txtPOQty.Text, out this.Qty);
                objDetailInfo.POQty = this.Qty;
                decimal.TryParse(this.txtPOBalQty.Text, out this.Qty);
                objDetailInfo.POBalQty = this.Qty;
                objDetailInfo.WhsCode = this.txtWhsCode.Text;
                objDetailInfo.WhsName = this.txtWhsName.Text;
                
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
                decimal.TryParse(this.txtNetWeightKG.Text, out this.PostedWeight);
                objDetailInfo.PostedWeight = this.PostedWeight;
                objDetailInfo.Density = 0;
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
                this.txtVehicleNo.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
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
                this.btnPOList.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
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
                this.txtPONo.Text = "";
                this.txtPONo.Tag = "";
                this.dtpPODate.Tag = "";
                this.dtpPODate.Value = DateTime.Today;
                this.txtCardCode.Text = "";
                this.txtCardName.Text = "";
                this.txtItemCode.Text = "";
                this.txtItemCode.Tag = "";
                this.txtItemName.Text = "";
                this.txtPOQty.Text = "";
                this.txtPOBalQty.Text = "1";
                this.txtPOBalQty.Tag = "";
                this.txtWhsCode.Text = "";
                this.txtWhsName.Text = "";
                this.txtVehicleNo.Text = "";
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
                this.txtStatusRemarks.Text = "";
                Set2ndDateFormat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateGoodsReturnGrid()
        {
            try
            {
                string SearchBy ="";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.GRPONo)
                    SearchBy = "GRPONO";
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

                DataTable dt = objGRPOController.GetGoodsReturnData(cmbPostStatus.Text,this.txtSearch.Text,SearchBy, strOperator, this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
                dgvGoodsReturn.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {                    
                    dgvGoodsReturn.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvGoodsReturn.Rows.Add();
                        var row = dgvGoodsReturn.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERADD"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        row.Cells["colGRPONO"].Value = dr["GRPONO"];
                        row.Cells["colGRPODocEntry"].Value = dr["GRPODOCENTRY"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colGRPODate"].Value = Convert.ToDateTime(dr["GRPODATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colGRPOQty"].Value = Convert.ToDecimal(dr["GRPOQty"]).ToString("###0.##");
                        row.Cells["colGRPOBALQty"].Value = Convert.ToDecimal(dr["GRPOBALQty"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"])/this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##"); 
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                        row.Cells["colPostedWeight"].Value = Convert.ToDecimal(dr["POSTEDWEIGHT"]).ToString("###0.##");
                        row.Cells["colDensity"].Value = dr["DENSITY"];
                        row.Cells["colUomCode"].Value = dr["UOMCODE"];
                        row.Cells["colDENSITYCALCULATION"].Value = dr["DENSITYCALCULATION"];
                        row.Cells["colPurchasePrice"].Value = dr["PURCHASEPRICE"];
                        if (Convert.ToString(dr["STATUS"]) == "Canceled")
                            row.Cells["colPostStatus"].Value = "Canceled";
                        else if (!string.IsNullOrEmpty(Convert.ToString(dr["SAPNO"])) && Convert.ToInt32(dr["SAPNO"]) > 0)
                            row.Cells["colPostStatus"].Value = "Posted";
                        else
                            row.Cells["colPostStatus"].Value = "Unposted";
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
                dgvGoodsReturn.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {                    
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvGoodsReturn.Rows.Add();
                        var row = dgvGoodsReturn.Rows[rowIndex];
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
                        row.Cells["colPODocEntry"].Value = dr["PODOCENTRY"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colPODate"].Value = Convert.ToDateTime(dr["PODATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colPOQty"].Value = Convert.ToDecimal(dr["POQty"]).ToString("###0.##");
                        row.Cells["colPOBALQty"].Value = Convert.ToDecimal(dr["POBALQty"]).ToString("###0.##");
                        row.Cells["colVendorDate"].Value = Convert.ToDateTime(dr["VENDORDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVendorQty"].Value = Convert.ToDecimal(dr["VendorQty"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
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
        private string PrepareRequestBody()
        {
            try
            {                
                Decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                Decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                Decimal.TryParse(this.txtNetWeightKG.Text, out NetWeight);
                objUomCode = null;
                objUomCode = objGRPOController.GetGRPOUomDetail(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text);
                if (objUomCode.InventoryUom == "Ton")
                {
                    Decimal.TryParse(this.txtNetWeightTons.Text, out PostedWeight);
                }
                else
                {
                    Decimal.TryParse(this.txtNetWeightKG.Text, out PostedWeight);
                }
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string body = "{\"Series\":\"" + objUomCode.Series + "\",\"BPL_IDAssignedToInvoice\":\"" + objUomCode.Branch + "\",\"CardCode\":\"" + this.txtCardCode.Text + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"U_AppDoc\":\"" + this.txtDocNo.Text + "\",\"U_Calculation\":\"1\"," +
                               "\"U_VehicleNo\":\"" + this.txtVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\"," + "\"U_DriverCNIC\":\"" + this.txtDriverCNIC.Text + "\",\"U_DriverTel\":\"" + this.txtDriverTel.Text + "\"," +
                               "\"U_DriverAddress\":\"" + this.txtDriverAddress.Text + "\",\"U_NetWeight\":\"" + Convert.ToDouble(this.NetWeight) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\"," +                               
                    "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + this.txtItemCode.Text + "\",\"WhsCode\":\"" + this.txtWhsCode.Text + "\",\"Quantity\":\"" + Convert.ToDouble(this.PostedWeight) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.txtPONo.Tag) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dtpPODate.Tag) + "\",\"BaseType\":\"20\"}]}";
                return body;
                /*
                Decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                Decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                Decimal.TryParse(this.txtNetWeightKG.Text, out NetWeight);
                Decimal.TryParse(this.txtNetWeightKG.Text, out PostedWeight);
                
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string body = "{\"Series\":\"96\",\"CardCode\":\"" + this.txtCardCode.Text + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"U_AppDoc\":\"" + this.txtDocNo.Text + "\",\"U_Calculation\":\"1\"," +
                    "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + this.txtItemCode.Text + "\",\"WhsCode\":\"" + this.txtWhsCode.Text + "\",\"Quantity\":\"" + Convert.ToDouble(this.PurchaseQty) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.txtPONo.Tag) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dtpPODate.Tag) + "\",\"BaseType\":\"20\"," +
                    "\"U_VehicleNo\":\"" + this.txtVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\",\"U_ArrivalDate\":\"" + arrdate + "\"," +
                    "\"U_ArrivalTime\":\"" + this.dtpVehicleArrTime.Text.Substring(0, 5) + "\",\"U_DispatchDate\":\"" + disdate + "\",\"U_DispatchTime\":\"" + this.dtpVehicleDisTime.Text.Substring(0, 5) + "\"," +
                    "\"U_GrossWeight\":\"" + this.GrossWeight + "\"," +
                    "\"U_TareWeight\":\"" + TareWeight + "\",\"U_Status\":\"" + status + "\"}]}";
                return body;
                */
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
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + UserAuthorization.IP + ":50000/b1s/v1/" + url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = method;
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
                    else if (!string.IsNullOrEmpty(result) && url == "PurchaseReturns" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        this.txtSAPNo.Text = SAPDocNum;
                        objGRPOController.UpdateGoodsReturnPostStatus(this.txtDocNo.Text, "OK-" + SAPDocNum);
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
                if (url == "PurchaseReturns")
                {
                    objGRPOController.UpdateGoodsReturnPostStatus(this.txtDocNo.Text, result);
                    MessageBox.Show(result);
                }
            }
        }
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
                    SendRequest("PurchaseReturns", "POST", body);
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
                        SAPbobsCOM.Documents grpo = companyObject.GetBusinessObject(BoObjectTypes.oPurchaseReturns);
                        grpo.Series = 96;
                        grpo.DocDate = this.dtpVehicleDisDate.Value.Date;
                        grpo.CardCode = this.txtCardCode.Text;
                        grpo.UserFields.Fields.Item("U_AppDoc").Value = this.txtDocNo.Text;
                        grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                        grpo.Lines.ItemCode = this.txtItemCode.Text;
                        grpo.Lines.WarehouseCode = this.txtWhsCode.Text;
                        Decimal.TryParse(this.txtNetWeightKG.Text, out PostedWeight);
                        Decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                        this.PurchaseQty = this.PostedWeight;
                        grpo.Lines.BaseEntry = Convert.ToInt32(this.txtPONo.Tag);
                        grpo.Lines.BaseLine = Convert.ToInt32(this.dtpPODate.Tag);
                        grpo.Lines.BaseType = 20;
                        
                        grpo.Lines.Quantity = Convert.ToDouble(this.PurchaseQty);
                        grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
                        grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                        grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = this.dtpVehicleArrDate.Value.Date;
                        grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = this.dtpVehicleArrTime.Text;
                        grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = this.dtpVehicleDisDate.Value.Date;
                        grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = this.dtpVehicleDisTime.Text;
                        Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                        grpo.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(this.GrossWeight);
                        Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                        grpo.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(this.TareWeight);
                        
                        grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = this.txtStatusRemarks.Text;
                        
                        int grpono = grpo.Add();
                        if (grpono != 0)
                        {
                            string Message = companyObject.GetLastErrorDescription();
                            objGRPOController.UpdateGoodsReturnPostStatus(this.txtDocNo.Text, Message);
                            MessageBox.Show(Message);
                        }
                        else
                        {
                            if (grpo.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                            {
                                this.txtSAPNo.Text = grpo.DocNum.ToString();
                                objGRPOController.UpdateGoodsReturnPostStatus(this.txtDocNo.Text, "OK-" + grpo.DocNum);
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
        private bool ValidateData()
        {
            try
            {
                string strMessage = "";
                int Counter = 1;
                bool vFlag = true;
                if (string.IsNullOrEmpty(this.txtPONo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.PONoMsg+". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtVehicleNo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.VehicleNoMsg+". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDriverName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.DriverNameMsg+". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                if (TareWeight <= 0 && string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.TareWeightMsg + ". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                if (GrossWeight <= 0 && !string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.GrossWeightMsg+". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDocNo.Text) || this.txtDocNo.Text == "0")
                {
                    if (objGRPOController.IsRecordAlreadyExists(this.dtpDocDate.Value.Date, this.txtVehicleNo.Text.Trim().ToUpper(), this.txtDriverName.Text.Trim().ToUpper(), "GoodsReturn") > 0)
                    {
                        strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.AlreadyExist + ". \n";
                        Counter++;
                    }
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
        public frmGoodsReturn()
        {
            try
            {
                InitializeComponent();

                try
                {
                    objGRPOController = new GoodsReceiptPOController();
                    objGeneralController = new GeneralController();
                    objAController = new AuthenticationController();
                    objUomCode = new clsUomCodes();
                    serialPort1 = new SerialPort(UserAuthorization.CommPort1, 9600, Parity.None, 8, StopBits.One);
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
//                txtWeight1.Text = data.Trim();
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
                        //this.txtWeight2.Text = data;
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
                //txtWeight2.Text = data.Trim();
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
                this.cmbSearchBy.SelectedIndex = 3;
                this.cmbOperator.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 2;
                this.rdbScale1.Checked = true;                
                this.txtPOBalQty.Tag = "0";
                Set2ndDateFormat();
                PopulateGoodsReturnGrid();
                this.AuthType = objAController.GetAuthenticationType("Goods Return");
                this.mode = "New";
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
                    this.txtTareWeightKG.Text = this.txtWeight.Text;
                    decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                    this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                    this.dtpVehicleArrDate.Value = DateTime.Today;
                    this.dtpVehicleArrTime.Value = DateTime.Now;
                }
                else
                {

                    this.txtGrossWeightKG.Text = this.txtWeight.Text;
                    decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                    this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                    this.cmbStatus.Text = "Completed";
                    Set2ndDateFormat();
                    this.dtpVehicleDisDate.Value = DateTime.Today;
                    this.dtpVehicleDisTime.Value = DateTime.Now;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");

                //if (Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                //{
                //    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                //    decimal.TryParse(this.txtDensity.Text, out this.Density);
                //    this.txtPostedWeight.Text = (this.NetWeight / this.Density).ToString("###0");
                //}
                //else
                //{
                //    decimal.TryParse(this.txtNetWeightTons.Text, out NetWeight);
                //    this.txtPostedWeight.Text = NetWeight.ToString("#,##0.##");
                //}
                if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                    this.btnPOList.Focus();
                else
                    this.dtpVehicleDisDate.Focus();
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
                    this.txtDocNo.Text = objGRPOController.InsertGoodsReturnData(PopulateObject());
                    decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                    if (this.GrossWeight > 0)
                    {
                        if (this.cmbStatus.Text != "Canceled")
                        {
                            if (MessageBox.Show("Sure you want to Post data to SAP?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                Post2SAP();
                                this.mode = "Posted";
                                LockFields();
                            }
                        }
                        try
                        {
                            ReportDocument report = new ReportDocument();
                            report.Load(path + "GoodsReturnLayout.rpt");
                            report.RecordSelectionFormula = "";
                            report.RecordSelectionFormula += "{Command_1.DOCNO} = " + Convert.ToInt32(txtDocNo.Text);
                            SetReportDatabaseConnection(report);
                            report.Refresh();
                            report.PrintToPrinter(1, false, 1, 1);
                            report.Close();
                            report.Dispose();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message.ToString());
                        }
                    }
                    else
                    {
                        ClearFields();
                    }
                    PopulateGoodsReturnGrid();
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
                    this.txtDocNo.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.txtDocNo.Tag = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.dtpDocDate.Value = Convert.ToDateTime(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDocDate"].Value);
                    this.rdbScale1.Checked = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtPONo.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGRPONo"].Value);
                    this.txtPONo.Tag = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGRPODocEntry"].Value);
                    this.dtpPODate.Tag = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colLineNum"].Value);
                    this.dtpPODate.Value = Convert.ToDateTime(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGRPODate"].Value);
                    this.txtCardCode.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.txtItemCode.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    this.txtItemName.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colItemName"].Value);
                    this.txtPOQty.Text = Convert.ToDecimal(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGRPOQty"].Value).ToString();
                    this.txtPOBalQty.Text = Convert.ToDecimal(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGRPOBALQty"].Value).ToString();
                    this.txtWhsCode.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    this.txtWhsName.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    this.txtVehicleNo.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.txtDriverCNIC.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDriverCNIC"].Value);
                    this.txtDriverTel.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colDriverTel"].Value);
                    this.txtGrossWeightKG.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightTons.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colGrossWeightTons"].Value);
                    this.txtTareWeightKG.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightTons.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colTareWeightTons"].Value);
                    this.txtNetWeightKG.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colNetWeightKG"].Value);
                    this.txtNetWeightTons.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colNetWeightTons"].Value);
                    this.dtpVehicleArrDate.Value = Convert.ToDateTime(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value);
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    Set2ndDateFormat();
                    this.dtpVehicleDisDate.Value = Convert.ToDateTime(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colVehicleDisDate"].Value);
                    this.dtpVehicleDisTime.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colVehicleDisTime"].Value);
                    this.txtStatusRemarks.Text = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    this.txtPOBalQty.Tag = Convert.ToString(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colPurchasePrice"].Value);
                    this.txtItemCode.Tag = objGRPOController.GetGRPOUomCode(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text);
                    this.txtBranch.Text = objGRPOController.GetGRPOUomDetail(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text).BranchName;
                    this.btnAdd.Text = Resource.Update;
                    if (Convert.ToInt32(this.dgvGoodsReturn.Rows[e.RowIndex].Cells["colSAPNo"].Value) > 0)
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

        private void btnPOList_Click(object sender, EventArgs e)
        {
            try
            {
                frmOpenGRPOList frmPOList = new frmOpenGRPOList();
                frmPOList.ShowDialog(this);
                if (frmPOList.vGRPONo != 0)
                {
                    this.txtPONo.Text = Convert.ToString(frmPOList.vGRPONo);
                    this.txtPONo.Tag = Convert.ToString(frmPOList.vGRPODocEntry);
                    this.dtpPODate.Tag = Convert.ToString(frmPOList.vLineNum);
                    this.dtpPODate.Text = frmPOList.vGRPODate;
                    this.txtCardCode.Text = frmPOList.vCardCode;
                    this.txtCardName.Text = frmPOList.vCardName;
                    this.txtItemCode.Text = frmPOList.vItemCode;
                    this.txtItemName.Text = frmPOList.vItemName;
                    this.txtWhsCode.Text = frmPOList.vWhsCode;
                    this.txtWhsName.Text = frmPOList.vWhsName;
                    this.txtPOQty.Text = frmPOList.vQuantity.ToString("###0.##");
                    this.txtPOBalQty.Text = frmPOList.vOpenQuantity.ToString("###0.##");
                    this.txtPOBalQty.Tag = frmPOList.vPurchasePRICE;
                    this.txtVehicleNo.Text = frmPOList.vVehicleNo;
                    this.txtDriverName.Text = frmPOList.vDriverName;
                    this.txtDriverCNIC.Text = frmPOList.vDriverCNIC;
                    this.txtDriverTel.Text = frmPOList.vDriverTel;
                    this.txtDriverAddress.Text = frmPOList.vDriverAdd;
                    this.txtItemCode.Tag = objGRPOController.GetGRPOUomCode(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text);
                    this.txtBranch.Text = objGRPOController.GetGRPOUomDetail(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text).BranchName;
                    this.txtVehicleNo.Focus();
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
                PopulateGoodsReturnGrid();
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
                PopulateGoodsReturnGrid();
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
                frmGoodsReturnList frmGRPOList = new frmGoodsReturnList();
                frmGRPOList.ShowDialog(this);
                if (frmGRPOList.vDocNo != 0)
                {
                    this.txtDocNo.Text = frmGRPOList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    DataTable dt = objGRPOController.GetGoodsReturnDATAByDocNo(this.txtDocNo.Text);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                        rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                        rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                        this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);
                        this.txtPONo.Text = Convert.ToString(dt.Rows[0]["GRPONO"]);
                        this.txtPONo.Tag = Convert.ToString(dt.Rows[0]["GRPODOCENTRY"]);
                        this.dtpPODate.Tag = Convert.ToString(dt.Rows[0]["LINENUM"]);
                        this.dtpPODate.Value = Convert.ToDateTime(dt.Rows[0]["GRPODATE"]);
                        this.txtCardCode.Text = Convert.ToString(dt.Rows[0]["CARDCODE"]);
                        this.txtCardName.Text = Convert.ToString(dt.Rows[0]["CARDNAME"]);
                        this.txtItemCode.Text = Convert.ToString(dt.Rows[0]["ITEMCODE"]);
                        this.txtItemName.Text = Convert.ToString(dt.Rows[0]["ITEMNAME"]);
                        this.txtPOQty.Text = Convert.ToDecimal(dt.Rows[0]["GRPOQTY"]).ToString("###0.##");
                        this.txtPOBalQty.Text = Convert.ToDecimal(dt.Rows[0]["GRPOBALQTY"]).ToString("###0.##");
                        this.txtWhsCode.Text = Convert.ToString(dt.Rows[0]["WHSCODE"]);
                        this.txtWhsName.Text = Convert.ToString(dt.Rows[0]["WHSNAME"]);
                        this.txtVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.txtDriverCNIC.Text = Convert.ToString(dt.Rows[0]["DRIVERCNIC"]);
                        this.txtDriverTel.Text = Convert.ToString(dt.Rows[0]["DRIVERTEL"]);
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
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("######");
                        this.txtPOBalQty.Tag = Convert.ToString(dt.Rows[0]["PURCHASEPRICE"]);
                        this.txtItemCode.Tag = objGRPOController.GetGRPOUomCode(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text);
                        this.txtBranch.Text = objGRPOController.GetGRPOUomDetail(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text).BranchName;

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

        private void txtVendorQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == Convert.ToChar(13))
                {
                    this.txtVehicleNo.Focus();
                }
                else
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
                PopulateGoodsReturnGrid();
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
                if (this.GrossWeight > 0)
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
                this.txtStatusRemarks.Focus();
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
                this.txtStatusRemarks.Focus();
            }
        }

        private void txtRemarks2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtStatusRemarks.Focus();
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

        private void cmbStatus_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.dtpVehicleArrDate.Focus();
            }
        }

        private void btnChangeLog_Click(object sender, EventArgs e)
        {
            try
            {
                frmChangeLog frmChangeLog = new frmChangeLog("GoodsReturn", this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.GoodsReturnLayout;
                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnDPrint_Click(object sender, EventArgs e)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(path + "GoodsReturnLayout.rpt");
                report.RecordSelectionFormula = "";
                report.RecordSelectionFormula += "{Command_1.DOCNO} = " + Convert.ToInt32(txtDocNo.Text);
                SetReportDatabaseConnection(report);
                report.Refresh();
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

        private void txtDensity_KeyPress(object sender, KeyPressEventArgs e)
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

        
        private void frmGoodsReturn_Activated(object sender, EventArgs e)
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

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateGoodsReturnGrid();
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
                PopulateGoodsReturnGrid();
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
                PopulateGoodsReturnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmGoodsReturn_Deactivate(object sender, EventArgs e)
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
