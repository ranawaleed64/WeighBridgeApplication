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
    public partial class frmReturnDAS : Form
    {
        private DeliveryController objDeliveryController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsLabResults objLabResults;
        private int DocNo,count, Id_Col;
        private int PONo;
        private decimal Qty;
        private decimal GrossWeight,perTon, TotalLog;
        private decimal TareWeight;
        private decimal NetWeight, StdNetWeight;
        private decimal factor = 1000m;
        private decimal Weight,Density,PostedWeight,SalesPrice;
        private decimal SaleQty, InventoryQty,STDensity,STLitres;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode, path, Session;
        string SAPDocNum = "";
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b",AuthType;
        private bool isDetailMissing;
        private DateTime vdate;
        private DataTable dtDriverDetail;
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
                this.cmbSearchBy.Items.Add(Resource.DeliveryNo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.CustName);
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
                
                this.lblDriverName.Text = Resource.DriverName;
                this.lblVehicleNo.Text = Resource.VehicleNo;
                this.lblVehicle1.Text = Resource.Vehicle;
                this.lblVehicle2.Text = Resource.Vehicle;
                this.lblVehicleArrDate.Text = Resource.ArrDate;
                this.lblVehicleArrTime.Text = Resource.ArrTime;
                this.lblVehicleLoadDate.Text = Resource.LoadDate;
                this.lblVehicleLoadTime.Text = Resource.LoadTime;
                this.lblGrossWeightKg.Text = Resource.GrossWeight;
                this.lblGrossWeightTon.Text = Resource.GrossWeight;
                this.lblTareWeightKg.Text = Resource.TareWeight;
                this.lblTareWeightTon.Text = Resource.TareWeight;
                this.lblNetWeightKg.Text = Resource.NetWeight;
                this.lblNetWeightTon.Text = Resource.NetWeight;
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;                
                this.colCardCode.HeaderText = Resource.VendorCode;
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
                this.colVehicleLoadDate.HeaderText = Resource.Vehicle + " " + Resource.LoadDate;
                this.colVehicleLoadTime.HeaderText = Resource.Vehicle + " " + Resource.LoadTime;
                this.btnAdd.Text = Resource.Add;
                this.btnCancel.Text = Resource.Cancel;
                this.btnPrint.Text = Resource.Print;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.btnDelete.Text = Resource.Delete;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.lblPostStatus.Text = Resource.PostStatus;
                this.lblDateFrom.Text = Resource.DateFrom;
                this.lblDateTo.Text = Resource.DateTo;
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
                    cmbVehicleNo.Items.Clear();
                    DataTable dt = objGeneralController.GetVehicleNoData("Customer");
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
        private void Set2ndDateFormat()
        {
            try
            {
                decimal SecWeight = 0;
                decimal.TryParse(this.txtTareWeightKG.Text, out SecWeight);
                if (SecWeight == 0)
                {
                    this.dtpVehicleLoadDate.Value = Convert.ToDateTime("01/01/1900");
                    this.dtpVehicleLoadDate.CustomFormat = " ";
                    this.dtpVehicleLoadTime.Format = DateTimePickerFormat.Custom;
                    this.dtpVehicleLoadTime.CustomFormat = " ";
                }
                else
                {
                    this.dtpVehicleLoadDate.CustomFormat = "dd/MM/yyyy";
                    this.dtpVehicleLoadTime.Format = DateTimePickerFormat.Time;
                    this.dtpVehicleLoadTime.CustomFormat = "dd/MM/yyyy";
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
                clsDetailInfo objDetailInfo = null;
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
                objHeaderInfo.VehcileNo = this.cmbVehicleNo.Text;
                objHeaderInfo.DriverName = this.txtDriverName.Text;
                objHeaderInfo.DriverCNIC = this.txtDriverCNIC.Text;
                objHeaderInfo.DriverTel = this.txtDriverTel.Text;
                objHeaderInfo.DriverAddress = this.txtDriverAddress.Text;
                objHeaderInfo.VehicleArrDate = this.dtpVehicleArrDate.Value.Date;
                objHeaderInfo.VehicleArrTime = this.dtpVehicleArrTime.Text.Trim();
                if (!string.IsNullOrEmpty(this.dtpVehicleLoadTime.Text.Trim()))
                {
                    objHeaderInfo.VehicleDisDate = this.dtpVehicleLoadDate.Value.Date;
                    objHeaderInfo.VehicleDisTime = this.dtpVehicleLoadTime.Text.Trim();
                }
                else
                {
                    objHeaderInfo.VehicleDisDate = Convert.ToDateTime("01/01/1900");
                    objHeaderInfo.VehicleDisTime = "00:00:00";
                }
                //objHeaderInfo.VehicleDisDate = this.dtpVehicleLoadDate.Value.Date;
                //objHeaderInfo.VehicleDisTime = this.dtpVehicleLoadTime.Text.Trim();
                objHeaderInfo.LogisticSupplier = Convert.ToString(this.txtLogSupp.Tag);
                objHeaderInfo.LoadSupplier = Convert.ToString(this.txtLoadSupp.Tag);
                decimal.TryParse(this.txtPerTon.Text, out this.perTon);
                objHeaderInfo.PerTonLog = this.perTon;
                decimal.TryParse(this.txtTotLog.Text, out this.TotalLog);
                objHeaderInfo.TotalLog = this.TotalLog;
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                objHeaderInfo.TareWeight = this.TareWeight;
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                objHeaderInfo.GrossWeight = this.GrossWeight;
                decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                objHeaderInfo.NetWeight = this.NetWeight;
                decimal.TryParse(this.txtStdNetWeight.Text, out this.StdNetWeight);
                objHeaderInfo.StdNetWeight = this.StdNetWeight;
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.Station = UserAuthorization.Station;
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))
                    {
                        objDetailInfo = new clsDetailInfo();
                        objDetailInfo.ItemCode = Convert.ToString(dgvr.Cells["colIItemCode"].Value);
                        objDetailInfo.PONo = Convert.ToInt32(dgvr.Cells["colIDELNO"].Value);
                        objDetailInfo.PODocEntry = Convert.ToInt32(dgvr.Cells["colIDELDocEntry"].Value);
                        objDetailInfo.POQty = Convert.ToDecimal(dgvr.Cells["colIDELQty"].Value);
                        objDetailInfo.POBalQty = Convert.ToDecimal(dgvr.Cells["colIDELBalQty"].Value);
                        objDetailInfo.LineNum = Convert.ToInt32(dgvr.Cells["colILineNum"].Value);
                        decimal.TryParse(Convert.ToString(dgvr.Cells["colIReturnQty"].Value), out this.PostedWeight);
                        objDetailInfo.PostedWeight = this.PostedWeight;
                        objDetailInfo.SubArea = Convert.ToString(dgvr.Cells["colISubArea"].Value);
                        objDetailInfo.WhsCode = Convert.ToString(dgvr.Cells["colIWhsCode"].Value);
                        Int32.TryParse(Convert.ToString(dgvr.Cells["colId_Col"].Value), out Id_Col);
                        objDetailInfo.Id_Col = Id_Col;
                        objDetailInfo.TareWeightKgs = this.TareWeight;
                        objDetailInfo.GrossWeightKgs = this.GrossWeight;
                        objDetailInfo.NetWeightKgs = this.NetWeight;
                        lst.Add(objDetailInfo);
                    }
                }                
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
                this.dtpVehicleLoadDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleLoadTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtGrossWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtTareWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtPerTon.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtTotLog.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtStdNetWeight.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnLogSupp.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnLoadSupp.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnCustList.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnDPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnChangeLog.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnGetWeight.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.dgvItemDetail.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnChooseSO.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnDelete.Enabled = this.mode == "Save" && UserAuthorization.SuperUser == "Y" && txtSAPNo.Text.Trim() == "";                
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
                /*
                this.txtSONo.Text = "";
                this.txtSONo.Tag = "";
                this.dtpSODate.Tag = "";
                this.dtpSODate.Value = DateTime.Today;
                */
                this.txtCardCode.Text = "";
                this.txtCardName.Text = "";
                /*
                this.txtCustRef.Text = "";
                this.txtItemCode.Text = "";
                this.txtItemCode.Tag = "";
                this.txtItemName.Text = "";
                this.txtSOQty.Text = "";
                this.txtSOBalQty.Text = "";
                this.txtSOBalQty.Tag = "0";
                this.txtWhsCode.Text = "";
                this.txtWhsName.Text = "";
                */
                this.cmbVehicleNo.Text = "";
                this.txtDriverName.Text = "";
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
                this.txtStdNetWeight.Text = "";
                this.txtPerTon.Text = "";
                this.txtTotLog.Text = "";
                this.txtLogSupp.Tag = "";
                this.txtLogSupp.Text = "";
                this.txtLoadSupp.Text = "";
                this.txtLoadSupp.Tag = "";
                this.dgvItemDetail.Rows.Clear();
                this.dgvItemDetail.Rows.Add(1);
                Set2ndDateFormat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateReturnGrid()
        {
            try
            {
                string SearchBy = "";
                string strOperator = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.CustName)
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


                DataTable dt = objDeliveryController.GetReturnData(cmbPostStatus.Text, this.txtSearch.Text, SearchBy,strOperator,this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
                dgvDelivery.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvDelivery.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvDelivery.Rows.Add();
                        var row = dgvDelivery.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleLoadDate"].Value = Convert.ToDateTime(dr["VEHICLEDISDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERADD"];
                        row.Cells["colLogSupp"].Value = dr["LOGSUPP"];
                        row.Cells["colLogSuppName"].Value = dr["LOGSUPPNAME"];
                        row.Cells["colLoadSupp"].Value = dr["LOADSUPP"];
                        row.Cells["colLoadSuppName"].Value = dr["LOADSUPPNAME"];
                        row.Cells["colPerTon"].Value = Convert.ToDecimal(dr["PERTONLOG"]).ToString("###0.##");
                        row.Cells["colTotalLog"].Value = Convert.ToDecimal(dr["TOTALLOG"]).ToString("###0.##");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];                        
                        row.Cells["colVehicleLoadTime"].Value = dr["VEHICLEDISTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];                        
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colStdNetWeight"].Value = Convert.ToDecimal(dr["STDNETWEIGHT"]).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];                        
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateReturnItemDetailGrid()
        {
            try
            {
                DataTable dtDetail = objDeliveryController.GetReturnDetailData(this.txtDocNo.Text);
                if(dtDetail != null && dtDetail.Rows.Count > 0)
                {
                    this.dgvItemDetail.Rows.Clear();
                    int RowIndex = 0;
                    if (mode == "Posted")
                        this.dgvItemDetail.Rows.Add(dtDetail.Rows.Count);
                    else
                        this.dgvItemDetail.Rows.Add(dtDetail.Rows.Count + 1);
                    foreach (DataRow dr in dtDetail.Rows)
                    {
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISRNO"].Value = (RowIndex + 1);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIDELNO"].Value = Convert.ToString(dr["DELNO"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIDELDocEntry"].Value = Convert.ToString(dr["DELDocEntry"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colILineNum"].Value = Convert.ToString(dr["LineNum"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIItemCode"].Value = Convert.ToString(dr["ItemCode"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIItemName"].Value = Convert.ToString(dr["ItemName"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsCode"].Value = Convert.ToString(dr["WhsCode"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsName"].Value = Convert.ToString(dr["WhsName"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIDELQty"].Value = Convert.ToDecimal(dr["DELQty"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIDELBalQty"].Value = Convert.ToDecimal(dr["DELBalQty"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIReturnQty"].Value = Convert.ToDecimal(dr["POSTEDWEIGHT"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIUom"].Value = Convert.ToString(dr["UOMCODE"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISubArea"].Value = Convert.ToString(dr["SUBAREA"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIBagsBulk"].Value = Convert.ToString(dr["BagsBulk"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colId_Col"].Value = Convert.ToString(dr["iid_Col"]);
                        RowIndex = RowIndex + 1;
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateSearchedGRPO(string status, string Search, string SearchBy)
        {
            try
            {
                DataTable dt = objDeliveryController.GetDeliveryData(status, Search, SearchBy);
                dgvDelivery.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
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
                        row.Cells["colCustRef"].Value = dr["NUMATCARD"];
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
        private void Post2SAP(string Document)
        {
            try
            {
                string Type = UserAuthorization.PostMethod;
                if (Type == "ServiceLayer")
                {
                    string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                    SendRequest("Login", "POST", body);
                    body = PrepareRequestBody(Document);
                    if (Document == "Returns")  //Invoices
                        SendRequest("Returns", "POST", body);
                    //else
                    //{
                    //    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    //    {
                    //        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))
                    //        {
                    //            SendRequest("Orders("+ Convert.ToInt32(dgvr.Cells["colISODocEntry"].Value) + ")", "PATCH", body);
                    //        }
                    //    }
                    //}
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
                        objDeliveryController.UpdateDeliveryPostStatus(this.txtDocNo.Text, Message,"0");
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        SAPbobsCOM.Documents odln = companyObject.GetBusinessObject(BoObjectTypes.oDeliveryNotes);
                        odln.Series = 73;
                        odln.DocDate = this.dtpVehicleLoadDate.Value.Date;
                        odln.CardCode = this.txtCardCode.Text;
                        odln.UserFields.Fields.Item("U_AppDoc").Value = this.txtDocNo.Text;
                        odln.UserFields.Fields.Item("U_Calculation").Value = "1";
                        
                        //odln.Lines.ItemCode = this.txtItemCode.Text;
                        //odln.Lines.WarehouseCode = this.txtWhsCode.Text;
                        //Decimal.TryParse(this.txtPostedWeight.Text, out PostedWeight);                        
                        this.SaleQty = PostedWeight;
                        Decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                        //odln.Lines.BaseEntry = Convert.ToInt32(this.txtSONo.Tag);
                        //odln.Lines.BaseLine = Convert.ToInt32(this.dtpSODate.Tag);
                        odln.Lines.BaseType = 17;
                        /*
                        if (Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                        {
                            objUomCode = objDeliveryController.GetUomDetail(this.txtSONo.Text, Convert.ToString(this.dtpSODate.Tag), this.txtItemCode.Text);
                            if (objUomCode.SaleUom != objUomCode.InventoryUom)
                            {
                                if (objUomCode.InventoryUom == "Tons")
                                {
                                    this.InventoryQty = this.NetWeight;
                                    this.SaleQty = this.PostedWeight;
                                }
                                else
                                {
                                    this.InventoryQty = this.PostedWeight;
                                    this.SaleQty = this.NetWeight;
                                }
                                odln.Lines.UoMEntry = -1;
                                odln.Lines.MeasureUnit = "Manual";
                                odln.Lines.UnitsOfMeasurment = 1;
                                odln.Lines.ChangeInventoryQuantityIndependently = BoYesNoEnum.tYES;                                
                                odln.Lines.InventoryQuantity = Convert.ToDouble(this.InventoryQty);
                                Decimal.TryParse(Convert.ToString(this.txtSOBalQty.Tag), out this.SalesPrice);
                                odln.Lines.Price = Convert.ToDouble(this.SalesPrice);
                            }
                        }
                        */
                        odln.Lines.Quantity = Convert.ToDouble(this.SaleQty);
                        odln.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.cmbVehicleNo.Text;
                        odln.Lines.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                        odln.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = this.dtpVehicleArrDate.Value.Date;
                        odln.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = this.dtpVehicleArrTime.Text;
                        odln.Lines.UserFields.Fields.Item("U_DispatchDate").Value = this.dtpVehicleLoadDate.Value.Date;
                        odln.Lines.UserFields.Fields.Item("U_DispatchTime").Value = this.dtpVehicleLoadTime.Text;
                        Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                        odln.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(this.GrossWeight);
                        Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                        odln.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(this.TareWeight);
                        /*
                        odln.Lines.UserFields.Fields.Item("U_Status").Value = this.cmbStatus.Text == "Pending" ? "1" : "4";
                        odln.Lines.UserFields.Fields.Item("U_Remarks1").Value = this.txtRemarks1.Text;
                        odln.Lines.UserFields.Fields.Item("U_Remarks2").Value = this.txtRemarks2.Text;
                        odln.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = this.txtStatusRemarks.Text;
                        odln.Lines.UserFields.Fields.Item("U_WBNum").Value = this.txtDocNo.Text;
                        odln.Lines.UserFields.Fields.Item("U_SalesUom").Value = this.lblPostUom.Text;
                        
                        decimal.TryParse(this.txtDensity.Text, out this.Density);
                        */
                        odln.Lines.UserFields.Fields.Item("U_Density").Value = Convert.ToDouble(this.Density);
                        odln.Lines.UserFields.Fields.Item("U_STDensity").Value = Convert.ToDouble(this.STDensity);
                        odln.Lines.UserFields.Fields.Item("U_STLitres").Value = Convert.ToDouble(this.STLitres);
                        odln.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                        int odlnno = odln.Add();
                        if (odlnno != 0)
                        {
                            string Message = companyObject.GetLastErrorDescription();
                            objDeliveryController.UpdateDeliveryPostStatus(this.txtDocNo.Text, Message,"0");
                            MessageBox.Show(Message);
                        }
                        else
                        {
                            if (odln.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                            {
                                this.txtSAPNo.Text = odln.DocNum.ToString();
                                objDeliveryController.UpdateDeliveryPostStatus(this.txtDocNo.Text, "OK-" + odln.DocNum,"0");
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

        private string PrepareRequestBody(string Document)
        {
            try
            {
                string body = "";
                if (Document == "Returns")
                {
                    Decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                    Decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                    Decimal.TryParse(this.txtNetWeightKG.Text, out NetWeight);
                    Decimal.TryParse(this.txtStdNetWeight.Text, out StdNetWeight);
                    Decimal.TryParse(this.txtPerTon.Text, out perTon);
                    Decimal.TryParse(this.txtTotLog.Text, out TotalLog);
                    string itemdetail = "";                    
                    clsUomCodes objD = null;
                    foreach (DataGridViewRow dr in this.dgvItemDetail.Rows)
                    {
                        decimal.TryParse(Convert.ToString(dr.Cells["colIReturnQty"].Value), out PostedWeight);
                        if (!string.IsNullOrEmpty(Convert.ToString(dr.Cells["colIItemCode"].Value)) && this.PostedWeight > 0)
                        {
                            if (objD == null)
                                objD = objDeliveryController.GetDeliveryUomDetail(Convert.ToString(dr.Cells["colIDELNO"].Value), Convert.ToString(dr.Cells["colILineNum"].Value), Convert.ToString(dr.Cells["colIItemCode"].Value));
                            itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(dr.Cells["colIItemCode"].Value) + "\",\"WarehouseCode\":\"" + Convert.ToString(dr.Cells["colIWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.PostedWeight) + "\"," +
                            "\"U_SubArea\":\"" + Convert.ToString(dr.Cells["colISubArea"].Value) + "\",\"BaseEntry\":\"" + Convert.ToInt32(dr.Cells["colIDELDocEntry"].Value) + "\",\"BaseLine\":\"" + Convert.ToInt32(dr.Cells["colILineNum"].Value) + "\",\"BaseType\":\"15\"},";
                        }
                    }
                    string disdate = this.dtpVehicleLoadDate.Value.Date.Year.ToString() + this.dtpVehicleLoadDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleLoadDate.Value.Date.Day.ToString().PadLeft(2, '0');
                    string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                     body = "{\"Series\":\"" + objD.Series + "\",\"BPL_IDAssignedToInvoice\":\"" + objD.Branch + "\",\"DocCurrency\":\"" + objD.DocCurr + "\",\"CardCode\":\"" + this.txtCardCode.Text + "\",\"DocDate\":\"" + disdate + "\"," +
                                   "\"U_VehicleNo\":\"" + this.cmbVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\"," + "\"U_DriverCNIC\":\"" + this.txtDriverCNIC.Text + "\",\"U_DriverTel\":\"" + this.txtDriverTel.Text + "\"," +
                                   "\"U_DriverAddress\":\"" + this.txtDriverAddress.Text + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\",\"U_StdNetWeight\":\"" + Convert.ToDouble(this.StdNetWeight) + "\"," +
                                   "\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LogSupp\":\"" + Convert.ToString(this.txtLogSupp.Tag) + "\"," +
                                   "\"U_LoadSupp\":\"" + Convert.ToString(this.txtLoadSupp.Tag) + "\",\"U_AppDoc\":\"" + this.txtDocNo.Text + "\"," +
                        "\"DocumentLines\": [";

                    itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
                    body = body + itemdetail;
                }
                //else
                //{
                //    body = "{\"U_VehicleNo\":\"" + this.cmbVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\"," + "\"U_DriverCNIC\":\"" + this.txtDriverCNIC.Text + "\",\"U_DriverTel\":\"" + this.txtDriverTel.Text + "\"," +
                //                  "\"U_DriverAddress\":\"" + this.txtDriverAddress.Text + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\",\"U_StdNetWeight\":\"" + Convert.ToDouble(this.StdNetWeight) + "\"," +
                //                  "\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LogSupp\":\"" + Convert.ToString(this.txtLogSupp.Tag) + "\"," +
                //                  "\"U_LoadSupp\":\"" + Convert.ToString(this.txtLoadSupp.Tag) + "\",\"U_AppDoc\":\"" + this.txtDocNo.Text + "\"}";
                //}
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
                    else if (!string.IsNullOrEmpty(result) && url == "Returns" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        this.txtSAPNo.Text = SAPDocNum;
                        objDeliveryController.UpdateReturnPostStatus(this.txtDocNo.Text, "OK-" + SAPDocNum);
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
                if (url == "Returns")
                {
                    objDeliveryController.UpdateReturnPostStatus(this.txtDocNo.Text, result);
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
                bool vFlag = false;
                if (string.IsNullOrEmpty(this.txtCardCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.CardCode + ". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.cmbVehicleNo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.VehicleNoMsg + ". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDriverName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.DriverNameMsg + ". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                if (GrossWeight <= 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.GrossWeightMsg + ". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                if (GrossWeight < 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.GrossWeightMsg + ". \n";
                    Counter++;
                }
                foreach(DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReturnQty"].Value), out PostedWeight);
                    if(!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))  //&& PostedWeight > 0
                    {
                        vFlag = true;
                        break;
                    }
                }
                if(vFlag == false)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Detail is missing. \n";
                    Counter++;
                }
                vFlag = false;
                if (this.GrossWeight > 0 && this.TareWeight > 0)
                {
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        decimal.TryParse(Convert.ToString(dgvr.Cells["colIReturnQty"].Value), out PostedWeight);
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)) && PostedWeight > 0)  
                        {
                            vFlag = true;
                            break;
                        }
                    }
                    if (vFlag == false)
                    {
                        strMessage = strMessage + Convert.ToString(Counter) + ". Please check Returned Quantity in Detail. \n";
                        Counter++;
                    }
                }
                if (strMessage != string.Empty)
                {
                    MessageBox.Show(strMessage, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    vFlag = false;
                }
                else
                    vFlag = true;
                return vFlag;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CalculatePostedWeight()
        {
            try
            {
                /*
                if (Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                {
                    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                    decimal.TryParse(this.txtDensity.Text, out this.Density);
                    if (this.Density != 0)
                        this.txtPostedWeight.Text = (this.NetWeight / this.Density).ToString("###0");
                    else
                        this.txtPostedWeight.Text = "0";
                }
                else
                {
                    decimal.TryParse(this.txtNetWeightTons.Text, out NetWeight);
                    this.txtPostedWeight.Text = NetWeight.ToString("#,##0.##");
                }
                */
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }        
        #endregion End Code for Helper Methods
        public frmReturnDAS()
        {
            try
            {
                InitializeComponent();

                try
                {
                    objDeliveryController = new DeliveryController();
                    objGeneralController = new GeneralController();
                    objAController = new AuthenticationController();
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
                //                txtWeight1.Text = data.Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show("si_DataReceived catch " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        private void Delivery_Load(object sender, EventArgs e)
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
                this.dtpDateFrom.Value = DateTime.Today;
                this.dtpDateTo.Value = DateTime.Today;
                PopulateReturnGrid();
                InitializeVehicleData();
                this.dgvItemDetail.Rows.Add();
                this.mode = "New";
                this.btnDelete.Visible = UserAuthorization.SuperUser == "Y";
                this.AuthType = objAController.GetAuthenticationType("Delivery");
                Set2ndDateFormat();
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
                    this.dtpVehicleLoadDate.Value = DateTime.Today;
                    this.dtpVehicleLoadTime.Value = DateTime.Now;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                if(!string.IsNullOrEmpty(this.txtDocNo.Text))
                {
                    count = 0;
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value).Trim()))
                        {
                            this.count = this.count + 1;
                        }
                    }
                    if(this.count == 1)
                    {
                        this.dgvItemDetail.Rows[0].Cells["colIReturnQty"].Value = this.txtNetWeightKG.Text;
                    }
                }
                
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
                    this.txtDocNo.Text = objDeliveryController.InsertReturnsData(PopulateObject());
                    decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                    decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                    if (this.GrossWeight > 0 && TareWeight > 0)
                    {
                        if (MessageBox.Show("Sure you want to Post data to SAP?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            Post2SAP("Returns");
                            this.mode = "Posted";
                            LockFields();
                        }
                        try
                        {
                            ReportDocument report = new ReportDocument();
                            report.Load(path + "ReturnLayout.rpt");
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
                            MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    //else if(this.TareWeight > 0 && this.GrossWeight == 0)
                    //{
                    //    Post2SAP("Orders");
                    //}
                    ClearFields();
                    this.mode = "New";
                    LockFields();
                    PopulateReturnGrid();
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

        private void btnSOList_Click(object sender, EventArgs e)
        {
            try
            {
                /*
                frmOpenSOList frmSOList = new frmOpenSOList();
                frmSOList.ShowDialog(this);
                if (frmSOList.vSONo != 0)
                {
                    this.txtSONo.Text = Convert.ToString(frmSOList.vSONo);
                    this.txtSONo.Tag = Convert.ToString(frmSOList.vSODocEntry);
                    this.dtpSODate.Tag = Convert.ToString(frmSOList.vLineNum);
                    this.dtpSODate.Text = frmSOList.vSODate;
                    this.txtCardCode.Text = frmSOList.vCardCode;
                    this.txtCardName.Text = frmSOList.vCardName;
                    this.txtCustRef.Text = frmSOList.vCustomerRef;
                    this.txtItemCode.Text = frmSOList.vItemCode;
                    this.txtItemName.Text = frmSOList.vItemName;
                    this.txtWhsCode.Text = frmSOList.vWhsCode;
                    this.txtWhsName.Text = frmSOList.vWhsName;
                    this.txtSOQty.Text = frmSOList.vQuantity.ToString("###0.##");
                    this.txtSOBalQty.Text = frmSOList.vOpenQuantity.ToString("###0.##");
                    this.lblPostUom.Text = frmSOList.vUomCode;
                    this.txtDensity.Tag = frmSOList.vDensityCalculation;
                    this.txtSOBalQty.Tag = frmSOList.vSALESPRICE;
                    this.txtItemCode.Tag = objDeliveryController.GetUomCode(this.txtSONo.Text, Convert.ToString(this.dtpSODate.Tag), this.txtItemCode.Text);
                    this.txtDensity.Enabled = Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual";
                    if (!(Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual"))
                        this.txtDensity.Text = "1";
                    CalculatePostedWeight();
                    //this.txtPostedWeight.Text = "0";
                    this.dtpDocDate.Focus();                    
                }
                */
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
                PopulateReturnGrid();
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
                PopulateReturnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeliveryList_Click(object sender, EventArgs e)
        {
            try
            {
                frmReturnsList frmDeliveryList = new frmReturnsList();
                frmDeliveryList.ShowDialog(this);
                if (frmDeliveryList.vDocNo != 0)
                {
                    this.txtDocNo.Text = frmDeliveryList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    DataTable dt = objDeliveryController.GetReturnDATAByDocNo(this.txtDocNo.Text);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                        rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                        rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                        this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);
                        this.txtCardCode.Text = Convert.ToString(dt.Rows[0]["CARDCODE"]);
                        this.txtCardName.Text = Convert.ToString(dt.Rows[0]["CARDNAME"]);
                        this.cmbVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.txtDriverCNIC.Text = Convert.ToString(dt.Rows[0]["DRIVERCNIC"]);
                        this.txtDriverTel.Text = Convert.ToString(dt.Rows[0]["DRIVERTEL"]);
                        this.txtDriverAddress.Text = Convert.ToString(dt.Rows[0]["DRIVERADD"]);
                        this.txtLogSupp.Tag = Convert.ToString(dt.Rows[0]["LOGSUPP"]);
                        this.txtLogSupp.Text = Convert.ToString(dt.Rows[0]["LOGSUPPNAME"]);
                        this.txtLoadSupp.Tag = Convert.ToString(dt.Rows[0]["LOADSUPP"]);
                        this.txtLoadSupp.Text = Convert.ToString(dt.Rows[0]["LOADSUPPNAME"]);
                        this.txtPerTon.Text = Convert.ToDecimal(dt.Rows[0]["PERTONLOG"]).ToString("###0.##");
                        this.txtTotLog.Text = Convert.ToDecimal(dt.Rows[0]["TOTALLOG"]).ToString("###0.##");
                        this.txtGrossWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                        this.txtGrossWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]) / factor).ToString("###0.##");
                        this.txtTareWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                        this.txtTareWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]) / factor).ToString("###0.##");
                        this.txtNetWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]).ToString("###0.##");
                        this.txtNetWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]) / factor).ToString("###0.##");
                        this.txtStdNetWeight.Text = Convert.ToDecimal(dt.Rows[0]["STDNETWEIGHT"]).ToString("###0.##");
                        this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                        this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);
                        Set2ndDateFormat();
                        this.dtpVehicleLoadDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEDISDATE"]);
                        this.dtpVehicleLoadTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEDISTIME"]);
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("#######");
                        if (Convert.ToInt32(dt.Rows[0]["SAPNO"]) > 0)
                            this.mode = "Posted";
                        else
                            this.mode = "Save";
                        PopulateReturnItemDetailGrid();
                        LockFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delivery_FormClosing(object sender, FormClosingEventArgs e)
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

        private void dgvDelivery_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    this.txtDocNo.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.txtDocNo.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpDocDate.Value = vdate;
                    this.rdbScale1.Checked = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtCardCode.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.cmbVehicleNo.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.txtDriverCNIC.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverCNIC"].Value);
                    this.txtDriverTel.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverTel"].Value);
                    this.txtDriverAddress.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverAdd"].Value);
                    this.txtLogSupp.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colLogSupp"].Value);
                    this.txtLogSupp.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colLogSuppName"].Value);
                    this.txtLoadSupp.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colLoadSupp"].Value);
                    this.txtLoadSupp.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colLoadSuppName"].Value);
                    this.txtPerTon.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colPerTon"].Value);
                    this.txtTotLog.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTotalLog"].Value);
                    this.txtGrossWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightTons"].Value);
                    this.txtTareWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightTons"].Value);
                    this.txtNetWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colNetWeightKG"].Value);
                    this.txtNetWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colNetWeightTons"].Value);
                    this.txtStdNetWeight.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colStdNetWeight"].Value);
                    DateTime.TryParseExact(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleArrDate.Value = vdate;
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    Set2ndDateFormat();
                    DateTime.TryParseExact(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleLoadDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleLoadDate.Value = vdate;
                    this.dtpVehicleLoadTime.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleLoadTime"].Value);
                    //this.txtRemarks1.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colRemarks1"].Value);
                    //this.txtRemarks2.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colRemarks2"].Value);
                    //this.txtStatusRemarks.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    this.btnAdd.Text = Resource.Update;
                    if (Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colSAPNo"].Value) > 0)
                        this.mode = "Posted";
                    else
                        this.mode = "Save";
                    PopulateReturnItemDetailGrid();
                    LockFields();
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
                if (this.TareWeight > 0)
                {
                    Set2ndDateFormat();
                    this.dtpVehicleLoadDate.Value = DateTime.Today;
                    this.dtpVehicleLoadTime.Value = DateTime.Now;
                }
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
                CalculatePostedWeight();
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
                if (!string.IsNullOrEmpty(this.txtDocNo.Text))
                {
                    count = 0;
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value).Trim()))
                        {
                            this.count = this.count + 1;
                        }
                    }
                    if (this.count == 1)
                    {
                        this.dgvItemDetail.Rows[0].Cells["colIReturnQty"].Value = this.txtNetWeightKG.Text;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDocDate_KeyPress(object sender, KeyPressEventArgs e)
        {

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

        private void txtGrossWeightKG_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cmbStatus_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.cmbVehicleNo.Focus();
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

        private void dtpVehicleLoadDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.dtpVehicleLoadTime.Focus();
            }
        }

        private void dtpVehicleLoadTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
               // this.txtRemarks1.Focus();
            }
        }

        private void txtRemarks1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                //this.txtRemarks2.Focus();
            }
        }

        private void txtRemarks2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                //this.txtStatusRemarks.Focus();
            }
        }

        private void txtStatusRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.btnAdd.Focus();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.DeliveryLayout;
                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void cmbPostStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateReturnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (UserAuthorization.Station == "Kantar1")
                {
                    //DeliveryLayout report = new DeliveryLayout();
                    ReportDocument report = new ReportDocument();
                    report.Load(path + "DeliveryLayout.rpt");
                    report.RecordSelectionFormula = "";
                    report.RecordSelectionFormula += "{Command_1.DOCNO} = " + Convert.ToInt32(txtDocNo.Text);
                    SetReportDatabaseConnection(report);
                    report.Refresh();
                    report.PrintToPrinter(1, false, 1, 1);
                    report.Close();
                    report.Dispose();
                }
                else
                {
                    //DeliveryLayout2 report = new DeliveryLayout2();
                    ReportDocument report = new ReportDocument();
                    report.Load(path + "DeliveryLayout2.rpt");
                    report.RecordSelectionFormula = "";
                    report.RecordSelectionFormula += "{Command_1.DOCNO} = " + Convert.ToInt32(txtDocNo.Text);
                    SetReportDatabaseConnection(report);
                    report.Refresh();
                    report.PrintToPrinter(1, false, 1, 1);
                    report.Close();
                    report.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        
        private void txtStdNetWeight_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtPerTon_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtTotLog_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnLogSupp_Click(object sender, EventArgs e)
        {
            try
            {

                frmBusinessPartner frmBPList = new frmBusinessPartner("S");
                frmBPList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmBPList.vCardCode))
                {
                    this.txtLogSupp.Tag = frmBPList.vCardCode;
                    this.txtLogSupp.Text = frmBPList.vCardName;
                    this.btnLoadSupp.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadSupp_Click(object sender, EventArgs e)
        {
            try
            {

                frmBusinessPartner frmBPList = new frmBusinessPartner("S");
                frmBPList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmBPList.vCardCode))
                {
                    this.txtLoadSupp.Tag = frmBPList.vCardCode;
                    this.txtLoadSupp.Text = frmBPList.vCardName;
                    this.txtPerTon.Focus();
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
                frmChangeLog frmChangeLog = new frmChangeLog("Return", this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbVehicleNo_Leave(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(this.txtDocNo.Text) && !string.IsNullOrEmpty(this.cmbVehicleNo.Text))
                {
                    this.dtDriverDetail = objGeneralController.GetDriverDetailByVehicleNo("DELIVERY", this.cmbVehicleNo.Text);
                    if (this.dtDriverDetail != null && this.dtDriverDetail.Rows.Count > 0)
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

        private void frmDelivery_Activated(object sender, EventArgs e)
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

        private void dgvItemDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colIDELList"].ColumnIndex && (this.mode == "New" || this.mode == "Save"))
                {
                    frmOpenDeliveryList frmPOList = new frmOpenDeliveryList(this.txtCardCode.Text,"Single");
                    frmPOList.ShowDialog(this);
                    if (!string.IsNullOrEmpty(frmPOList.vItemCode))
                    {
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISRNO"].Value = (e.RowIndex + 1);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIDELNO"].Value = Convert.ToString(frmPOList.vDeliveryNo);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIDELDocEntry"].Value = Convert.ToString(frmPOList.vDeliveryDocEntry);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colILineNum"].Value = Convert.ToString(frmPOList.vLineNum);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value = frmPOList.vItemCode;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemName"].Value = frmPOList.vItemName;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWhsCode"].Value = frmPOList.vWhsCode;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWhsName"].Value = frmPOList.vWhsName;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIDELQty"].Value = frmPOList.vQuantity.ToString("###0.##");
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIDELBalQty"].Value = frmPOList.vOpenQuantity.ToString("###0.##");
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIReturnQty"].Value = frmPOList.vOpenQuantity.ToString("###0.##");
                        if (e.RowIndex == this.dgvItemDetail.Rows.Count - 1)
                            this.dgvItemDetail.Rows.Add(1);
                    }
                }
                else if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colISRNo"].ColumnIndex && (this.mode == "New" || this.mode == "Save"))
                {
                    if (!dgvItemDetail.Rows[e.RowIndex].IsNewRow)
                    {
                        this.dgvItemDetail.Rows.RemoveAt(e.RowIndex);
                        for(int i = 0; i< this.dgvItemDetail.Rows.Count; i++)
                        {
                            this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value = (i + 1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChooseSO_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCardCode.Text.Trim()))
                {
                    frmOpenDeliveryList frmPOList = new frmOpenDeliveryList(this.txtCardCode.Text,"Multi");
                    frmPOList.ShowDialog(this);
                    if (frmPOList.vOpenDELdt != null && frmPOList.vOpenDELdt.Rows.Count > 0)
                    {
                        this.dgvItemDetail.Rows.Clear();
                        int RowIndex = 0;
                        this.dgvItemDetail.Rows.Add(frmPOList.vOpenDELdt.Rows.Count + 1);
                        foreach (DataRow dr in frmPOList.vOpenDELdt.Rows)
                        {
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISRNO"].Value = (RowIndex + 1);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIDELNO"].Value = Convert.ToString(dr["DELNO"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIDELDocEntry"].Value = Convert.ToString(dr["DELDocEntry"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colILineNum"].Value = Convert.ToString(dr["DELLineNum"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIItemCode"].Value = Convert.ToString(dr["ItemCode"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIItemName"].Value = Convert.ToString(dr["ItemName"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsCode"].Value = Convert.ToString(dr["WhsCode"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsName"].Value = Convert.ToString(dr["WhsName"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIDELQty"].Value = Convert.ToString(dr["DELQty"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIDELBalQty"].Value = Convert.ToString(dr["DELBalQty"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIReturnQty"].Value = Convert.ToString(dr["DELBalQty"]);
                            RowIndex = RowIndex + 1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCustList_Click(object sender, EventArgs e)
        {
            try
            {

                frmBusinessPartner frmBPList = new frmBusinessPartner("C");
                frmBPList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmBPList.vCardCode))
                {
                    this.txtCardCode.Text = frmBPList.vCardCode;
                    this.txtCardName.Text = frmBPList.vCardName;
                    this.cmbVehicleNo.Focus();
                }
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
                PopulateReturnGrid();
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
                PopulateReturnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDateTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateReturnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDensity_Leave(object sender, EventArgs e)
        {
            try
            {
                //if(Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                //{
                //    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                //    decimal.TryParse(this.txtDensity.Text, out this.Density);
                //    if (this.Density != 0)
                //        this.txtPostedWeight.Text = (this.NetWeight / this.Density).ToString("###0");
                //    else
                //        this.txtPostedWeight.Text = "0";
                //}
                //else
                //{
                //    decimal.TryParse(this.txtNetWeightTons.Text, out NetWeight);
                //    this.txtPostedWeight.Text = NetWeight.ToString("#,##0.##");
                //}
                CalculatePostedWeight();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if(!string.IsNullOrEmpty(this.txtDocNo.Text) && string.IsNullOrEmpty(this.txtSAPNo.Text))
                {
                    if(MessageBox.Show(Resource.Sure,this.Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        objDeliveryController.DeleteDeliveryData(this.txtDocNo.Text);
                        ClearFields();
                        mode = "New";
                        LockFields();
                        PopulateReturnGrid();
                    }
                        
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmDelivery_Deactivate(object sender, EventArgs e)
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
