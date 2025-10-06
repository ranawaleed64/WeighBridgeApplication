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
    public partial class frmGoodsReceiptPO_MultiplePO : Form
    {
        
        private GoodsReceiptPOController objGRPOController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsUomCodes objUomCode;
        private clsHeaderInfo objHeaderInfo;
        private clsDetailInfo objDetailInfo;
        private clsVehicleDetail objVehicleDetail;
        private int DocNo,mcount,Id_Col;
        private int PONo,itime,ishift;
        private decimal Qty,POBalanceQty,factor = 1000;
        private decimal GrossWeight, GrossWeightTag, PostedWeight,PurchasePrice,perTon,CustomFee, WheatLoadedTon,POBalance;
        private decimal TareWeight, TareWeightTag, NetWeight,VendQty, ExpectedSecondWt,Discount,TotalLog,TestFee,TotalReceivedQty;
        private decimal Weight, Tolerance;
        private decimal PurchaseQty, InventoryQty;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode, path,Session;
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b", AuthType,sMPONO;
        string SAPDocNum = "";
        private DataTable dtDeleteTempVendData,dtLastBargeTransCode,dtShift;
        private DataTable dtPODetail,dtSelectedPOS;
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
                //this.lblSAPNo.Text = Resource.SAPNo;
                this.lblScale1.Text = Resource.LeftScale;
                this.lblScale2.Text = Resource.RightScale;
                this.btnGetWeight.Text = Resource.GetWeight;
                this.rdbScale1.Text = Resource.LeftScale;
                this.rdbScale2.Text = Resource.RightScale;
                this.lblDocNo.Text = Resource.DocNo;
                //this.lblDocDate.Text = Resource.DocDate;
                this.lblDocStatus.Text = Resource.Status;
                this.lblItemCode.Text = Resource.ItemCode;
                this.lblItemName.Text = Resource.ItemName;
                this.lblCardCode.Text = Resource.VendorCode;
                this.lblCardName.Text = Resource.VendorName;                
                this.lblQtyDiff.Text = Resource.QtyDiff;
                this.lblDriverName.Text = Resource.DriverName;
                this.lblDriverCNIC.Text = Resource.DriverCNIC;
                this.lblDriverTel.Text = Resource.DriverTel;
                this.lblVehicleNo.Text = Resource.VehicleNo;
                this.lblVehicleArrDate.Text = Resource.ArrDate;
                this.lblVehicleArrTime.Text = Resource.ArrTime;
                this.lblVehicleDisDate.Text = Resource.DisDate;
                this.lblVehicleDisTime.Text = Resource.DisTime;
                this.lblGrossWeightKg.Text = Resource.GrossWeight;
                this.lblTareWeightKg.Text = Resource.TareWeight;
                this.lblNetWeightKg.Text = Resource.NetWeight;
                this.lblStatusRemarks.Text = Resource.StatusRemarks;
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;
                this.colPONo.HeaderText = Resource.PONo;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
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
                this.colVehicleDisDate.HeaderText = Resource.Vehicle + " " + Resource.DisDate;
                this.colVehicleDisTime.HeaderText = Resource.Vehicle + " " + Resource.DisTime;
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
            catch(Exception ex)
            {
                throw ex;
            }
        }
        //private void InitializeVehicleData()
        //{
        //    try
        //    {
        //        try
        //        {
        //            txtVehicleNo.Items.Clear();
        //            DataTable dt = objGeneralController.GetVehicleNoData("Vendor");
        //            DataRow dr = dt.NewRow();
        //            dt.Rows.InsertAt(dr, 0);
        //            if (dt != null && dt.Rows.Count > 0)
        //            {
        //                txtVehicleNo.DataSource = dt;
        //                txtVehicleNo.DisplayMember = "VEHICLENO";
        //                txtVehicleNo.ValueMember = "VEHICLENO";
        //            }
        //        }
        //        catch (Exception ex)
        //        {

        //            throw ex;
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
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
                objHeaderInfo.Status = this.cmbStatus.Text;
                objHeaderInfo.CardCode = this.txtCardCode.Text;
                objHeaderInfo.CardName = this.txtCardName.Text;
                objHeaderInfo.VehcileNo = this.txtVehicleNo.Text.Trim();
                objHeaderInfo.DriverName = this.txtDriverName.Text.Trim();
                objHeaderInfo.DriverCNIC = this.txtDriverCNIC.Text.Trim();
                objHeaderInfo.DriverTel = this.txtDriverTel.Text.Trim();
                objHeaderInfo.DriverAddress = "";
                objHeaderInfo.VehicleArrDate = this.dtpVehicleArrDate.Value.Date;
                objHeaderInfo.VehicleArrTime = this.dtpVehicleArrTime.Value.ToString("HH:mm:ss");
                objHeaderInfo.FShift = Convert.ToInt32(this.dtpVehicleArrTime.Tag);
                objHeaderInfo.SShift = Convert.ToInt32(this.dtpVehicleDisTime.Tag);
                if (!string.IsNullOrEmpty(this.dtpVehicleDisTime.Text.Trim()))
                {
                    objHeaderInfo.VehicleDisDate = this.dtpVehicleDisDate.Value.Date;
                    objHeaderInfo.VehicleDisTime = this.dtpVehicleDisTime.Value.ToString("HH:mm:ss");
                }
                else
                {
                    objHeaderInfo.VehicleDisDate = Convert.ToDateTime("01/01/1900");
                    objHeaderInfo.VehicleDisTime = "00:00:00";
                }
                 objHeaderInfo.Remarks1 = "";
                 objHeaderInfo.Remarks2 = "";
                objHeaderInfo.StatusRemarks = this.txtStatusRemarks.Text;
                objHeaderInfo.YardTypeId = this.cmbYards.SelectedIndex != -1 ? Convert.ToInt16(this.cmbYards.SelectedValue) : -1;
                objHeaderInfo.BargeId = this.cmbBarge.SelectedIndex != -1 ? Convert.ToInt16(this.cmbBarge.SelectedValue) : -1;
                objHeaderInfo.TransCode = this.cmbTranCode.SelectedIndex != -1 ? Convert.ToString(this.cmbTranCode.SelectedValue) : "";
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.Station = UserAuthorization.Station;

                decimal.TryParse(this.txtGrossWeightKG.Text, out this.Qty);
                objHeaderInfo.GrossWeight = this.Qty;
                decimal.TryParse(this.txtTareWeightKG.Text, out this.Qty);
                objHeaderInfo.TareWeight = this.Qty;
                decimal.TryParse(this.txtNetWeightKG.Text, out this.Qty);
                objHeaderInfo.NetWeight = this.Qty;
                objHeaderInfo.SOItemCode = this.txtItemCode.Text;
                decimal.TryParse(this.txtVendorQty.Text, out this.Qty);
                objHeaderInfo.VendorQty = this.Qty;
                sMPONO = "";
                mcount = 0;
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out this.PostedWeight);
                    if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))
                    {
                        objDetailInfo = new clsDetailInfo();
                        objDetailInfo.ItemCode = Convert.ToString(dgvr.Cells["colIItemCode"].Value);
                        objDetailInfo.PONo = Convert.ToInt32(dgvr.Cells["colIPONO"].Value);
                        objDetailInfo.PODocEntry = Convert.ToInt32(dgvr.Cells["colIPODocEntry"].Value);
                        objDetailInfo.POQty = Convert.ToDecimal(dgvr.Cells["colIPOQty"].Value);
                        objDetailInfo.POBalQty = Convert.ToDecimal(dgvr.Cells["colIPOBalQty"].Value);
                        objDetailInfo.LineNum = Convert.ToInt32(dgvr.Cells["colILineNum"].Value);
                        objDetailInfo.PostedWeight = this.PostedWeight;
                        objDetailInfo.WhsCode = Convert.ToString(dgvr.Cells["colIWhsCode"].Value);
                        Int32.TryParse(Convert.ToString(dgvr.Cells["colId_Col"].Value), out Id_Col);
                        objDetailInfo.Id_Col = Id_Col;
                        if (this.PostedWeight > 0)
                        {
                            mcount += 1;
                            sMPONO = sMPONO + Convert.ToInt32(dgvr.Cells["colIPONO"].Value) + ",";
                        }
                        decimal.TryParse(this.txtGrossWeightKG.Text, out this.Qty);
                        objDetailInfo.GrossWeightKgs = this.Qty;
                        objHeaderInfo.GrossWeight = this.Qty;
                        decimal.TryParse(this.txtGrossWeightTons.Text, out this.Qty);
                        objDetailInfo.GrossWeightTons = this.Qty;
                        decimal.TryParse(this.txtTareWeightKG.Text, out this.Qty);
                        objDetailInfo.TareWeightKgs = this.Qty;
                        objHeaderInfo.TareWeight = this.Qty;
                        decimal.TryParse(this.txtTareWeightTons.Text, out this.Qty);
                        objDetailInfo.TareWeightTons = this.Qty;
                        if (this.Qty <= 0)
                        {
                            sMPONO = Convert.ToString(this.dgvItemDetail.Rows[0].Cells["colIPONO"].Value) + ",";
                        }

                        decimal.TryParse(this.txtNetWeightKG.Text, out this.Qty);
                        objDetailInfo.NetWeightKgs = this.Qty;
                        decimal.TryParse(this.txtNetWeightTons.Text, out this.Qty);
                        objDetailInfo.NetWeightTons = this.Qty;
                        decimal.TryParse(this.txtVendorQty.Text, out this.Qty);
                        objDetailInfo.VendorQty = this.Qty;
                        decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                        if (this.TareWeight <= 0)
                            lst.Add(objDetailInfo);
                        else if(this.PostedWeight > 0)
                            lst.Add(objDetailInfo);
                    }
                }
                if (sMPONO.Length > 0)
                    objHeaderInfo.MSONO = sMPONO.Substring(0, sMPONO.Length - 1);
                else
                    objHeaderInfo.MSONO = sMPONO;
                if (mcount > 1)
                    objHeaderInfo.FlgMulti = 1;
                else
                    objHeaderInfo.FlgMulti = 0;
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
                decimal.TryParse(this.txtTareWeightTons.Text, out this.TareWeight);
                this.dtpDocDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.rdbScale1.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.rdbScale2.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbStatus.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";                
                this.txtVehicleNo.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtDriverName.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtDriverCNIC.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtDriverTel.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.dtpVehicleArrDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleArrTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleDisDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleDisTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtGrossWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtTareWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.cmbYards.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbBarge.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.txtItemName.Text != "Gypsum"
                    && this.txtItemName.Text != "Limestone" && this.AuthType == "FA";
                this.cmbTranCode.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.txtItemName.Text != "Gypsum"
                    && this.txtItemName.Text != "Limestone" && this.AuthType == "FA";
                this.txtVendorQty.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtStatusRemarks.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnPOList.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnDPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnChangeLog.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnRefersh.Enabled = this.mode == "Save";
                this.btnGetWeight.Enabled = (this.mode == "New" || this.mode == "Save") && (this.TareWeight == 0 || UserAuthorization.SuperUser == "Y") && this.AuthType == "FA";
                this.btnDelete.Enabled = false; // this.mode == "Save" && UserAuthorization.SuperUser == "Y" && txtSAPNo.Text.Trim() == "";
                this.dgvItemDetail.Enabled = (this.mode == "New" || this.mode == "Save") && this.TareWeight > 0 && this.AuthType == "FA";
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
                this.txtCardCode.Text = "";
                this.txtCardName.Text = "";
                this.txtItemCode.Text = "";
                this.txtItemCode.Tag = "";
                this.txtItemName.Text = "";               
                this.txtVendorQty.Text = "";
                this.txtQtyDiff.Text = "";
                this.txtVehicleNo.Text = "";
                this.txtDriverName.Text = "";
                this.txtDriverCNIC.Text = "";
                this.txtDriverTel.Text = "";
                this.txtItemGroup.Text = "";
                this.txtDaySRNO.Text = "";
                this.dtpVehicleArrDate.Value = DateTime.Today;
                this.dtpVehicleArrTime.Value = DateTime.Now;
                this.dtpVehicleArrTime.Tag = "0";
                this.dtpVehicleDisTime.Tag = "0";
                this.txtGrossWeightKG.Text = "";
                this.txtGrossWeightKG.Tag = "";
                this.txtGrossWeightTons.Text = "";
                this.txtTareWeightKG.Text = "";
                this.txtTareWeightKG.Tag = "";
                this.txtTareWeightTons.Text = "";
                this.txtNetWeightKG.Text = "";
                this.txtNetWeightTons.Text = "";
                this.txtStatusRemarks.Text = "";
                this.cmbYards.SelectedIndex = -1;
                this.cmbBarge.SelectedIndex = -1;
                this.cmbTranCode.SelectedIndex = -1;
                this.txtTranName.Text = "";
                this.dgvItemDetail.Rows.Clear();
                Set2ndDateFormat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                DataTable dt = objGRPOController.GetGRPOData_MultiplePOs(cmbPostStatus.Text, this.txtSearch.Text, SearchBy, strOperator, this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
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
                        catch (Exception ex1)
                        {
                            row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToShortDateString();
                            row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToShortDateString();
                            row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToShortDateString();
                        }
                        row.Cells["colFSHIFT"].Value = dr["FSHIFT"];
                        row.Cells["colSSHIFT"].Value = dr["SSHIFT"];
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERAdd"];
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        row.Cells["colPONO"].Value = dr["PONO"];                                            
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colItemGroup"].Value = dr["ITEMGROUP"];
                        row.Cells["colDaySerialNo"].Value = dr["DaySerialNo"];                                             
                        row.Cells["colVendorQty"].Value = Convert.ToDecimal(dr["VendorQty"]).ToString("###0.##");                        
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"])/this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##"); 
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                        row.Cells["colYardTypeId"].Value = dr["YardTypeId"];
                        row.Cells["colBargeId"].Value = dr["BargeId"];
                        row.Cells["colTransCode"].Value = dr["TransCode"];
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
                    SendRequest("PurchaseDeliveryNotes", "POST", body);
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
                        objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, Message,"0");
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        SAPbobsCOM.Documents grpo = companyObject.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
                        grpo.Series = UserAuthorization.GRPOSeries;
                        grpo.DocDate = this.dtpVehicleDisDate.Value.Date;
                        grpo.CardCode = this.txtCardCode.Text;
                        grpo.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
                        grpo.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                        grpo.UserFields.Fields.Item("U_DriverCNIC").Value = this.txtDriverCNIC.Text;
                        grpo.UserFields.Fields.Item("U_DriverTel").Value = this.txtDriverTel.Text;
                        grpo.UserFields.Fields.Item("U_DriverAddress").Value = "";

                        Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                        grpo.UserFields.Fields.Item("U_1stWeight").Value = Convert.ToDouble(this.GrossWeight);
                        Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                        grpo.UserFields.Fields.Item("U_2ndWeight").Value = Convert.ToDouble(this.TareWeight);
                        grpo.UserFields.Fields.Item("U_NetWeight").Value = Convert.ToDecimal(this.txtNetWeightKG.Text);
                        grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                        grpo.Lines.ItemCode = this.txtItemCode.Text;
                      //  grpo.Lines.WarehouseCode = this.txtWhsCode.Text;                       
                        Decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                      //  grpo.Lines.BaseEntry = Convert.ToInt32(this.txtPONo.Tag);
                      //  grpo.Lines.BaseLine = Convert.ToInt32(this.dtpPODate.Tag);
                        grpo.Lines.BaseType = 22;
                       // if (Convert.ToString(this.txtESWT.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                        {
                          //  objUomCode = objGRPOController.GetUomDetail(this.txtPONo.Text, Convert.ToString(this.dtpPODate.Tag), this.txtItemCode.Text);
                            if (objUomCode.SaleUom != objUomCode.InventoryUom)
                            {
                                if (objUomCode.InventoryUom == "Tons")
                                {
                                    this.InventoryQty = this.NetWeight;
                                    this.PurchaseQty = this.PostedWeight;
                                }
                                else
                                {
                                    this.InventoryQty = this.PostedWeight;
                                    this.PurchaseQty = this.NetWeight;
                                }
                                grpo.Lines.UoMEntry = -1;
                                grpo.Lines.MeasureUnit = "Manual";
                                grpo.Lines.UnitsOfMeasurment = 1;
                                grpo.Lines.ChangeInventoryQuantityIndependently = BoYesNoEnum.tYES;
                                grpo.Lines.InventoryQuantity = Convert.ToDouble(this.InventoryQty);
                             //   Decimal.TryParse(Convert.ToString(this.txtPOBalQty.Tag), out this.PurchasePrice);
                                grpo.Lines.Price = Convert.ToDouble(this.PurchasePrice);
                            }
                        }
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
                        grpo.Lines.UserFields.Fields.Item("U_VendorQty").Value = Convert.ToDouble(this.GrossWeight);
                        grpo.Lines.UserFields.Fields.Item("U_VendorDate").Value = this.dtpVehicleArrDate.Value.Date;
                        //Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                        //grpo.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(this.GrossWeight);
                        //Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                        //grpo.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(this.TareWeight);
                        grpo.Lines.UserFields.Fields.Item("U_Status").Value = this.cmbStatus.Text == "Pending" ? "1" : "4";
                        //grpo.Lines.UserFields.Fields.Item("U_Remarks1").Value = this.txtRemarks1.Text;
                        //grpo.Lines.UserFields.Fields.Item("U_Remarks2").Value = this.txtRemarks2.Text;
                        grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = this.txtStatusRemarks.Text;
                        grpo.Lines.UserFields.Fields.Item("U_WBNum").Value = this.txtDocNo.Text;
                        int grpono = grpo.Add();
                        if (grpono != 0)
                        {
                            string Message = companyObject.GetLastErrorDescription();
                            objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, Message,"0");
                            MessageBox.Show(Message);
                        }
                        else
                        {
                            if (grpo.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                            {
                                this.txtSAPNo.Text = grpo.DocNum.ToString();
                                //objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, "OK-" + grpo.DocNum, grpo.DocNum);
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
                string body = "";
                /*
                decimal vendorQty = 0;
                vendorQty = Math.Round(vendorQty / factor, 2);
                Decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                Decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                Decimal.TryParse(this.txtNetWeightKG.Text, out NetWeight);                
                objUomCode.Series = "107";
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string vendordate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string body = "{\"Series\":\"" + objUomCode.Series + "\",\"BPL_IDAssignedToInvoice\":\"" + objUomCode.Branch + "\",\"CardCode\":\"" + this.txtCardCode.Text + "\",\"DocDate\":\"" + disdate + "\"," +
                               
                               "\"U_NetWeight\":\"" + Convert.ToDouble(this.NetWeight) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\",\"U_Exp2ndWeight\":\"" + Convert.ToDouble(this.ExpectedSecondWt) + "\"," +
                               "\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LoadedTon\":\"" + Convert.ToDouble(this.WheatLoadedTon) + "\"," +
                               "\"U_CustomFee\":\"" + Convert.ToDouble(this.CustomFee) + "\",\"U_TestFee\":\"" + Convert.ToDouble(this.TestFee) + "\"," +
                               "\"U_LoadedTon\":\"" + Convert.ToDouble(this.WheatLoadedTon) + "\"," +
                "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + this.txtItemCode.Text + "\",\"WarehouseCode\":\"" + this.txtWhsCode.Text + "\",\"Quantity\":\"" + Convert.ToDouble(this.PostedWeight) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.txtPONo.Tag) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dtpPODate.Tag) + "\",\"BaseType\":\"22\"," +                    
                    "\"DiscountPercent\":\"" + Discount + "\",\"U_WeghRef\":\"" + this.txtDocNo.Text + "\",\"U_VehcleNo\":\"" + this.txtVehicleNo.Text + "\","+
                     "\"U_Driver\":\"" + this.txtDriverName.Text + "\",\"U_Dcnic\":\"" + this.txtDriverCNIC.Text + "\","+
                     "\"U_FrstWght\":\"" + GrossWeight + "\",\"U_ScndWght\":\"" + TareWeight + "\"}]}";
                     */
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
                if (string.IsNullOrEmpty(this.txtVehicleNo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.VehicleNoMsg+". \n";
                    Counter++;
                }               
                if (this.txtItemName.Text != "Gypsum" && this.txtItemName.Text != "Limestone" && this.cmbBarge.SelectedIndex == -1)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Please select Barge. \n";
                    Counter++;
                }
                if (this.txtItemName.Text != "Gypsum" && this.txtItemName.Text != "Limestone" && this.cmbTranCode.SelectedIndex == -1)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Please select Transporter. \n";
                    Counter++;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                if (GrossWeight <= 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". "+Resource.GrossWeightMsg+". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                if (TareWeight < 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.TareWeightMsg + ". \n";
                    Counter++;
                }
                if (this.TareWeight > this.GrossWeight)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Tare Weight can''t be gretaer than Gross Weight . \n";
                    Counter++;
                }
                vFlag = false;
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                    if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))  //&& PostedWeight > 0
                    {
                        vFlag = true;
                        break;
                    }
                }
                if (vFlag == false)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Detail is missing. \n";
                    Counter++;
                }
                
                if (this.GrossWeight > 0 && this.TareWeight > 0 && this.cmbStatus.Text != "Canceled")
                {
                    vFlag = false;
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)) && PostedWeight > 0)
                        {
                            vFlag = true;
                            break;
                        }
                    }
                    if (vFlag == false)
                    {
                        strMessage = strMessage + Convert.ToString(Counter) + ". Please check Received Quantity in Detail. \n";
                        Counter++;
                    }
                }
                if (this.TareWeight > 0)
                {                   
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                        if(PostedWeight < 0)
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + ". Received Qty can't be less than zero. \n";
                            Counter++;
                        }
                    }                    
                }
                if (this.TareWeight > 0)
                {
                    decimal.TryParse(this.txtNetWeightTons.Text, out NetWeight);
                    this.TotalReceivedQty = 0;
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {                        
                        decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                        TotalReceivedQty += this.PostedWeight;
                    }
                    if (TotalReceivedQty != NetWeight)
                    {
                        strMessage = strMessage + Convert.ToString(Counter) + ". Net Weight "+ this.NetWeight.ToString("#,##0.##") +" is not equal to Total Distributed Qty "+ this.TotalReceivedQty.ToString("#,##0.##") +". \n";
                        Counter++;
                    }
                }
                if (this.TareWeight > 0  && this.GrossWeight > 0)
                {
                    this.Tolerance = objGeneralController.GetTolerance(this.txtItemGroup.Text);
                    if(this.Tolerance >= 0)
                    {
                        this.POBalanceQty = 0;
                        foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                        {
                            decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                            this.POBalanceQty += PostedWeight;
                        }
                        decimal.TryParse(this.txtNetWeightTons.Text, out NetWeight);
                        if(this.NetWeight > (this.POBalanceQty + this.Tolerance))
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + ". Tolerance increases by "+ (this.NetWeight - (this.POBalanceQty + this.Tolerance)) +" Tons. Allowed Quantity is "+ (this.POBalanceQty + (this.Tolerance)) + ". \n";
                            Counter++;
                        }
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

        private void Set2ndDateFormat()
        {
            try
            {
                decimal SecWeight = 0;
                decimal.TryParse(this.txtTareWeightKG.Text, out SecWeight);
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
                    this.dtpVehicleDisTime.Format = DateTimePickerFormat.Custom;
                    this.dtpVehicleDisTime.CustomFormat = "hh:mm tt";
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        #endregion End Code for Helper Methods
        public frmGoodsReceiptPO_MultiplePO()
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
                    if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
                    {
                        serialPort2 = new SerialPort(UserAuthorization.CommPort2, 9600, Parity.None, 8, StopBits.One);
                        serialPort2.Handshake = Handshake.None;
                        serialPort2.DataReceived += new SerialDataReceivedEventHandler(sp_DataReceived2);
                        serialPort2.ReadTimeout = 500;
                        serialPort2.WriteTimeout = 500;
                        //serialPort2.Open();
                    }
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
                    int index = PortData.IndexOf(")");
                    if (index > 0)
                    {
                        string data = PortData.Substring(index + 3,6).Trim();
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
                if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
                {
                    Thread.Sleep(500);
                    if (serialPort2.IsOpen == true)
                    {
                        string PortData = serialPort2.ReadExisting();
                        int index = PortData.IndexOf(")");
                        if (index > 0)
                        {
                            //string data = PortData.Substring(index + 4, 6);
                            string data = PortData.Substring(index + 3, 6).Trim();
                            this.BeginInvoke(new SetTextDeleg1(si_DataReceived2), new object[] { data });
                        }
                        else
                        {
                            string data = "";
                            this.BeginInvoke(new SetTextDeleg1(si_DataReceived2), new object[] { data });
                        }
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
                path = UserAuthorization.ReportPath; //System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                this.cmbSearchBy.SelectedIndex = 4;
                this.cmbOperator.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 4;
                this.rdbScale1.Checked = true;                
                Set2ndDateFormat();
                PopulateGRPOGrid();
                this.mode = "New";
                this.btnDelete.Visible = false;// UserAuthorization.SuperUser == "Y";
                DataTable dtYards = objGeneralController.GetYardsDetail();
                this.cmbYards.DataSource = dtYards;
                this.cmbYards.DisplayMember = "Name";
                this.cmbYards.ValueMember = "ID";
                this.cmbYards.SelectedIndex = -1;
                DataTable dtBarge = objGeneralController.GetBargeVesselDetail();
                this.cmbBarge.DataSource = dtBarge;
                this.cmbBarge.DisplayMember = "Name";
                this.cmbBarge.ValueMember = "ID";
                this.cmbBarge.SelectedIndex = -1;
                DataTable dtTransporterDetail = objGeneralController.GetTransporterDetail();
                this.cmbTranCode.DataSource = dtTransporterDetail;
                this.cmbTranCode.DisplayMember = "Name";
                this.cmbTranCode.ValueMember = "CardCode";
                this.cmbTranCode.SelectedIndex = -1;
                dtShift = objGeneralController.GeAlltShifts();
                this.AuthType = objAController.GetAuthenticationType("Good Receipt PO");
                List<string> lstLayout = objGeneralController.GetLayoutNames("OPDN");
                if (lstLayout != null && lstLayout.Count > 0)
                {
                    this.cmbLayout.Items.Clear();
                    foreach (string s in lstLayout)
                    {
                        this.cmbLayout.Items.Add(s);
                    }
                    this.cmbLayout.SelectedIndex = 0;
                }
                LockFields();
                this.cmbBarge.Enabled = false;
                this.cmbTranCode.Enabled = false;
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
                    this.txtGrossWeightKG.Text = this.txtWeight.Text;
                    decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                    this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                    decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                    decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                    this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                    this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                    this.dtpVehicleArrDate.Value = DateTime.Today;
                    this.dtpVehicleArrTime.Value = DateTime.Now;
                }
                else
                {
                    this.txtTareWeightKG.Text = this.txtWeight.Text;
                    decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                    this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                    decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                    decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                    this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                    this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                    if (this.TareWeight > 0)
                    {                        
                        this.cmbStatus.Text = "Completed";
                        Set2ndDateFormat();
                        this.dtpVehicleDisDate.Value = DateTime.Today;
                        this.dtpVehicleDisTime.Value = DateTime.Now;
                        UpdatePODetail();
                        this.dgvItemDetail.Enabled = (this.mode == "New" || this.mode == "Save") && this.TareWeight > 0 && this.AuthType == "FA";
                    }
                }
               
                if (btnPrint.Enabled == true)
                {
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateGRPOItemGrid()
        {
            try
            {
                dtPODetail = objGRPOController.GetPODetailByDocNo(this.txtDocNo.Text);
                this.dgvItemDetail.Rows.Clear();
                if (dtPODetail != null && dtPODetail.Rows.Count > 0)
                {
                    int i = 0;
                    this.dgvItemDetail.Rows.Add(dtPODetail.Rows.Count);
                    foreach (DataRow r in dtPODetail.Rows)
                    {
                        this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value = (i + 1);
                        this.dgvItemDetail.Rows[i].Cells["colIPONO"].Value = Convert.ToString(r["PONO"]);
                        this.dgvItemDetail.Rows[i].Cells["colIPODocEntry"].Value = Convert.ToString(r["PODocEntry"]);
                        this.dgvItemDetail.Rows[i].Cells["colILineNum"].Value = Convert.ToString(r["LineNum"]);
                        this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value = Convert.ToString(r["ItemCode"]);
                        this.dgvItemDetail.Rows[i].Cells["colIItemName"].Value = Convert.ToString(r["ITEMNAME"]);
                        this.dgvItemDetail.Rows[i].Cells["colIWhsCode"].Value = Convert.ToString(r["WhsCode"]);
                        this.dgvItemDetail.Rows[i].Cells["colIPOQty"].Value = Convert.ToDecimal(r["POQTY"]).ToString("#,##0.00##");
                        this.dgvItemDetail.Rows[i].Cells["colIPoBalQty"].Value = Convert.ToDecimal(r["POBALQty"]).ToString("#,##0.00##");
                        this.dgvItemDetail.Rows[i].Cells["colIReceivedQty"].Value = Convert.ToDecimal(r["RECEIVEDQTY"]).ToString("#,##0.00##");
                        this.dgvItemDetail.Rows[i].Cells["colGRPO"].Value = Convert.ToInt32(r["SAPNO"]).ToString("###");
                        if (Convert.ToDecimal(r["RECEIVEDQTY"]) > 0)
                        {
                            this.dgvItemDetail.Rows[i].Cells["colSelect"].Value = true;
                        }
                        else
                        {
                            this.dgvItemDetail.Rows[i].Cells["colSelect"].Value = false;
                        }
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void UpdatePODetail()
        {
            try
            {
                dtPODetail = objGRPOController.GetPODetailByVendorItem(this.txtCardCode.Text, this.txtItemCode.Text,this.txtDocNo.Text);
                this.dgvItemDetail.Rows.Clear();
                if (dtPODetail != null && dtPODetail.Rows.Count > 0)
                {
                    int i = 0;
                    this.POBalanceQty = 0;
                    this.dgvItemDetail.Rows.Add(dtPODetail.Rows.Count);
                    foreach (DataRow r in dtPODetail.Rows)
                    {
                        this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value = (i + 1);
                        this.dgvItemDetail.Rows[i].Cells["colIPONO"].Value = Convert.ToString(r["PONO"]);
                        this.dgvItemDetail.Rows[i].Cells["colIPODocEntry"].Value = Convert.ToString(r["PODocEntry"]);
                        this.dgvItemDetail.Rows[i].Cells["colILineNum"].Value = Convert.ToString(r["LineNum"]);
                        this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value = Convert.ToString(r["ItemCode"]);
                        this.dgvItemDetail.Rows[i].Cells["colIItemName"].Value = Convert.ToString(r["ITEMNAME"]);
                        this.dgvItemDetail.Rows[i].Cells["colIWhsCode"].Value = Convert.ToString(r["WhsCode"]);
                        this.dgvItemDetail.Rows[i].Cells["colIPOQty"].Value = Convert.ToDecimal(r["POQTY"]).ToString("#,##0.00##");
                        this.dgvItemDetail.Rows[i].Cells["colIPoBalQty"].Value = Convert.ToDecimal(r["POBALQty"]).ToString("#,##0.00##");
                        this.dgvItemDetail.Rows[i].Cells["colIReceivedQty"].Value = "0";
                        this.dgvItemDetail.Rows[i].Cells["colGRPO"].Value = "";
                        POBalanceQty += Convert.ToDecimal(r["POBALQty"]);
                        i++;
                    }
                    if (dtPODetail.Rows.Count == 1)
                    {
                        this.dgvItemDetail.Rows[0].Cells["colSelect"].Value = true;
                    }
                    else
                    {
                        decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                        if (POBalanceQty <= this.NetWeight)
                        {
                            i = 0;
                            foreach (DataRow r in dtPODetail.Rows)
                            {
                                this.dgvItemDetail.Rows[i].Cells["colSelect"].Value = true;
                                i++;
                            }                           
                        }                        
                        else
                        {
                            dtSelectedPOS = objGeneralController.GetPOSFromLastDoc(this.txtDocNo.Text, this.txtCardCode.Text, this.txtItemCode.Text);
                            if (dtSelectedPOS != null && dtSelectedPOS.Rows.Count > 0)
                            {
                                foreach (DataRow p in dtSelectedPOS.Rows)
                                {
                                    i = 0;
                                    foreach (DataRow r in dtPODetail.Rows)
                                    {
                                        if (Convert.ToString(r["PONO"]) == Convert.ToString(p["PONO"]))
                                        {
                                            this.dgvItemDetail.Rows[i].Cells["colSelect"].Value = true;
                                            break;
                                        }
                                        i++;
                                    }
                                }
                            }
                        }
                    }
                    DistributeQuantity();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void DistributeQuantity()
        {
            try
            {
                if (dgvItemDetail.Rows.Count > 0)
                {
                    decimal.TryParse(this.txtGrossWeightTons.Text, out this.GrossWeight);
                    decimal.TryParse(this.txtTareWeightTons.Text, out this.TareWeight);
                    decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                    if (this.TareWeight > 0)
                    {
                        int i = 0;
                        this.POBalanceQty = 0;
                        foreach (DataRow r in dtPODetail.Rows)
                        {
                            POBalanceQty += Convert.ToDecimal(r["POBALQTY"]);
                        }
                        if (POBalanceQty <= this.NetWeight)
                        {
                            i = 0;
                            foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                            {
                                decimal.TryParse(Convert.ToString(dgvr.Cells["colIPoBalQty"].Value), out this.POBalance);
                                if (this.dgvItemDetail.Rows.Count == i + 1)
                                {
                                    dgvr.Cells["colIReceivedQty"].Value = this.NetWeight.ToString("#,##0.###");
                                }
                                else
                                {
                                    dgvr.Cells["colIReceivedQty"].Value = this.POBalance.ToString("#,##0.###");
                                    this.NetWeight -= this.POBalance;
                                }
                                i++;
                            }
                        }
                        else
                        {
                            foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                            {
                                if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)) && this.NetWeight > 0 && Convert.ToBoolean(dgvr.Cells["colSelect"].Value) == true)
                                {
                                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIPoBalQty"].Value), out this.POBalance);
                                    if (this.POBalance >= this.NetWeight)
                                    {
                                        dgvr.Cells["colIReceivedQty"].Value = this.NetWeight.ToString("#,##0.###");
                                        NetWeight = 0;
                                    }
                                    else
                                    {
                                        dgvr.Cells["colIReceivedQty"].Value = this.POBalance.ToString("#,##0.###");
                                        this.NetWeight -= this.POBalance;
                                    }
                                }
                                else
                                {
                                    dgvr.Cells["colIReceivedQty"].Value = 0;
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                        {
                            dgvr.Cells["colIReceivedQty"].Value = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private int GetShift(string Time)
        {
            try
            {
                string[] arr = new string[2];
                arr = Time.Split(' ')[0].Split(':');
                if(arr.Length >= 2)
                {
                    itime = (Convert.ToInt32(arr[0]) * 60) + Convert.ToInt32(arr[1]);
                    foreach(DataRow d in this.dtShift.Rows)
                    {
                        ishift = Convert.ToInt16(d["ID"]);
                        if (Convert.ToInt32(d["DurationFromMin"]) <= itime && Convert.ToInt32(d["DurationToMin"]) >= itime)
                            break;
                    }
                    return ishift;
                }
                else
                {
                    return 0;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                    decimal.TryParse(Convert.ToString(this.txtGrossWeightKG.Tag), out this.GrossWeightTag);
                    if(this.GrossWeight != this.GrossWeightTag)
                    {
                        this.dtpDocDate.Value = DateTime.Today;
                        this.dtpVehicleArrDate.Value = DateTime.Today;
                        this.dtpVehicleArrTime.Value = DateTime.Now;
                        this.dtpVehicleArrTime.Tag = GetShift(this.dtpVehicleArrTime.Value.ToString("HH:mm"));
                    }
                    decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                    decimal.TryParse(Convert.ToString(this.txtTareWeightKG.Tag), out this.TareWeightTag);
                    if (this.TareWeight != this.TareWeightTag)
                    {
                        this.dtpVehicleDisDate.Value = DateTime.Today;
                        this.dtpVehicleDisTime.Value = DateTime.Now;
                        this.dtpVehicleDisTime.Tag = GetShift(this.dtpVehicleDisTime.Value.ToString("HH:mm"));
                    }
                    this.txtDocNo.Text = objGRPOController.InsertGRPOData(PopulateObject());
                    decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                    if (this.TareWeight > 0)
                    {                        
                        try
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)) && (this.TareWeight != this.TareWeightTag || this.GrossWeight != this.GrossWeightTag))
                            {
                                objGRPOController.UpdateReportFlag(this.txtDocNo.Text, "0");
                            }
                            frmWBAReports objWBAReports = new frmWBAReports();
                            objWBAReports.reportName = WBAReportsName.GRPOLayout;
                            objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                            objWBAReports.strLayoutName = this.cmbLayout.Text;
                            objWBAReports.Show();
                            objGRPOController.UpdateReportFlag(this.txtDocNo.Text, "1");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message.ToString());
                        }
                    }
                    ClearFields();
                    PopulateGRPOGrid();
                    this.dgvItemDetail.Enabled = (this.mode == "New" || this.mode == "Save") && this.TareWeight > 0 && this.AuthType == "FA";
                    this.btnAdd.Text = "Add";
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
                if (!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                    objGRPOController.LockUnLockRecord(this.txtDocNo.Text, "");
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
                    if (!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                        objGRPOController.LockUnLockRecord(this.txtDocNo.Text, "");
                    this.txtDocNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.txtDocNo.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    string message = objGRPOController.LockUnLockRecord(this.txtDocNo.Text, "L");
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpDocDate.Value = vdate;
                    this.rdbScale1.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtCardCode.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.txtItemCode.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    this.txtItemName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colItemName"].Value);
                    this.txtItemGroup.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colItemGroup"].Value);
                    this.txtDaySRNO.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDaySerialNo"].Value);

                    this.txtVehicleNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.txtDriverCNIC.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverCNIC"].Value);
                    this.txtDriverTel.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverTel"].Value);

                    this.txtGrossWeightKG.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightKG.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightTons.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colGrossWeightTons"].Value);
                    this.txtTareWeightKG.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightKG.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightTons.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTareWeightTons"].Value);
                    this.txtNetWeightKG.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colNetWeightKG"].Value);
                    this.txtNetWeightTons.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colNetWeightTons"].Value);
                    this.txtVendorQty.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVendorQty"].Value);
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleArrDate.Value = vdate;
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    this.dtpVehicleArrTime.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colFShift"].Value);
                    Set2ndDateFormat();
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleDisDate.Value = vdate;
                    this.dtpVehicleDisTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisTime"].Value);
                    this.dtpVehicleDisTime.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSShift"].Value);
                    this.txtStatusRemarks.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                    decimal.TryParse(this.txtVendorQty.Text, out this.VendQty);
                    this.txtVendorQty.Text = this.VendQty.ToString("###0.##");
                    this.txtQtyDiff.Text = (this.VendQty - this.NetWeight).ToString("###0.##");
                    if (Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colYardTypeId"].Value) == -1)
                        this.cmbYards.SelectedIndex = -1;
                    else
                        this.cmbYards.SelectedValue = Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colYardTypeId"].Value);
                    if (Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colBargeId"].Value) == -1)
                        this.cmbBarge.SelectedIndex = -1;
                    else
                        this.cmbBarge.SelectedValue = Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colBargeId"].Value);
                    if (string.IsNullOrEmpty(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTransCode"].Value)))
                        this.cmbTranCode.SelectedIndex = -1;
                    else
                        this.cmbTranCode.SelectedValue = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTransCode"].Value);
                    decimal.TryParse(this.txtTareWeightTons.Text, out this.TareWeight);
                    //  if (this.TareWeight <= 0)
                    //    this.txtPOBalQty.Text = objGRPOController.GetPOBalance(Convert.ToString(this.txtPONo.Tag), Convert.ToString(this.dtpPODate.Tag)).ToString("#,##0.00##");
                    PopulateGRPOItemGrid();

                    this.btnAdd.Text = Resource.Update;
                    if (Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSAPNo"].Value) > 0 || !string.IsNullOrEmpty(message))
                        this.mode = "Posted";
                    else
                        this.mode = "Save";
                    LockFields();
                    if (!string.IsNullOrEmpty(message))
                    {
                        this.btnAdd.Enabled = false;
                        lblLock.Text = message;
                    }
                    else
                        lblLock.Text = "";
                    SetDefaultLayout();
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
                frmVendorItemList frmPOList = new frmVendorItemList(this.txtDocNo.Text);
                frmPOList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmPOList.vCardCode))
                {
                    this.txtCardCode.Text = frmPOList.vCardCode;
                    this.txtCardName.Text = frmPOList.vCardName;
                    this.txtItemCode.Text = frmPOList.vItemCode;
                    this.txtItemName.Text = frmPOList.vItemName;
                    this.txtItemGroup.Text = frmPOList.vItemGroup;
                    dtPODetail = objGRPOController.GetPODetailByVendorItem(this.txtCardCode.Text, this.txtItemCode.Text,this.txtDocNo.Text);
                    this.dgvItemDetail.Rows.Clear();
                    if (dtPODetail != null && dtPODetail.Rows.Count > 0)
                    {
                        int i = 0;
                        this.dgvItemDetail.Rows.Add(dtPODetail.Rows.Count);
                        foreach (DataRow r in dtPODetail.Rows)
                        {
                            this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value = (i + 1);
                            this.dgvItemDetail.Rows[i].Cells["colIPONO"].Value = Convert.ToString(r["PONO"]);
                            this.dgvItemDetail.Rows[i].Cells["colIPODocEntry"].Value = Convert.ToString(r["PODocEntry"]);
                            this.dgvItemDetail.Rows[i].Cells["colILineNum"].Value = Convert.ToString(r["LineNum"]);
                            this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value = Convert.ToString(r["ItemCode"]);
                            this.dgvItemDetail.Rows[i].Cells["colIItemName"].Value = Convert.ToString(r["ITEMNAME"]);
                            this.dgvItemDetail.Rows[i].Cells["colIWhsCode"].Value = Convert.ToString(r["WhsCode"]);
                            this.dgvItemDetail.Rows[i].Cells["colIPOQty"].Value = Convert.ToDecimal(r["POQTY"]).ToString("#,##0.00##");
                            this.dgvItemDetail.Rows[i].Cells["colIPoBalQty"].Value = Convert.ToDecimal(r["POBALQty"]).ToString("#,##0.00##");
                            this.dgvItemDetail.Rows[i].Cells["colIReceivedQty"].Value = "0";
                            this.dgvItemDetail.Rows[i].Cells["colGRPO"].Value = "";
                            i++;
                        }
                    }
                    string text = this.txtItemName.Text;
                    if (text == "Clinker SRC")
                    {
                        this.cmbYards.SelectedIndex = 0;
                    }
                    else if (text == "Clinker OPC")
                    {
                        this.cmbYards.SelectedIndex = 1;
                    }
                    else if (text == "Gypsum")
                    {
                        this.cmbYards.SelectedIndex = 2;
                    }
                    else if (text == "Limestone")
                    {
                        this.cmbYards.SelectedIndex = 3;
                    }
                    if (this.txtItemName.Text == "Gypsum" || this.txtItemName.Text == "Limestone")
                    {
                        this.cmbBarge.Enabled = false;
                        this.cmbTranCode.Enabled = false;
                        this.cmbBarge.SelectedIndex = -1;
                        this.cmbTranCode.SelectedIndex = -1;
                    }
                    else
                    {
                        this.cmbBarge.Enabled = (this.mode == "New" || this.mode == "Save") && this.txtItemName.Text != "Gypsum"
                        && this.txtItemName.Text != "Limestone" && this.AuthType == "FA";
                        this.cmbTranCode.Enabled = (this.mode == "New" || this.mode == "Save") && this.txtItemName.Text != "Gypsum"
                        && this.txtItemName.Text != "Limestone" && this.AuthType == "FA";
                        string spono = "";
                        foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                        {
                            //decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                            //if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)) && PostedWeight > 0)
                            //{
                            //    vFlag = true;
                            //    break;
                            //}
                            spono = Convert.ToString(dgvr.Cells["colIPONO"].Value);
                        }
                        dtLastBargeTransCode = objGeneralController.GetBargeTransporterFromLastDoc("GRPO", this.txtDocNo.Text, spono, this.txtCardCode.Text, this.txtItemCode.Text);
                        if (this.dtLastBargeTransCode != null && this.dtLastBargeTransCode.Rows.Count > 0)
                        {
                            this.cmbBarge.SelectedValue = Convert.ToInt16(this.dtLastBargeTransCode.Rows[0]["BARGEID"]);
                            this.cmbTranCode.SelectedValue = Convert.ToString(this.dtLastBargeTransCode.Rows[0]["TRANSCODE"]);
                        }
                    }
                    SetDefaultLayout();
                    this.txtVehicleNo.Focus();
                    if (btnPrint.Enabled == true)
                    {
                        this.btnPrint.Enabled = false;
                        this.btnDPrint.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultLayout()
        {
            try
            {
                string item = "'" + this.txtItemCode.Text + "'";
                string DefLayout = objGeneralController.GetDefaultLayout("OPDN", this.txtCardCode.Text, item);
                if (!string.IsNullOrEmpty(DefLayout))
                {
                    this.cmbLayout.Text = DefLayout;
                }
            }
            catch(Exception ex)
            {
                throw ex;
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
                frmGRPOList_MultiplePO frmGRPOList = new frmGRPOList_MultiplePO();
                frmGRPOList.ShowDialog(this);
                if (frmGRPOList.vDocNo != 0)
                {
                    if (!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                        objGRPOController.LockUnLockRecord(this.txtDocNo.Text, "");
                    this.txtDocNo.Text = frmGRPOList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    string message = objGRPOController.LockUnLockRecord(this.txtDocNo.Text, "L");
                    DataTable dt = objGRPOController.GetGRPODATAByDocNo(this.txtDocNo.Text);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                        rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                        rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                        this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);                        
                        this.txtCardCode.Text = Convert.ToString(dt.Rows[0]["CARDCODE"]);
                        this.txtCardName.Text = Convert.ToString(dt.Rows[0]["CARDNAME"]);
                        this.txtItemCode.Text = Convert.ToString(dt.Rows[0]["ITEMCODE"]);
                        this.txtItemName.Text = Convert.ToString(dt.Rows[0]["ITEMNAME"]);
                        this.txtItemGroup.Text = Convert.ToString(dt.Rows[0]["ITEMGROUP"]);
                        this.txtDaySRNO.Text = Convert.ToString(dt.Rows[0]["DAYSERIALNO"]);
                        this.txtVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.txtDriverCNIC.Text = Convert.ToString(dt.Rows[0]["DRIVERCNIC"]);
                        this.txtDriverTel.Text = Convert.ToString(dt.Rows[0]["DRIVERTEL"]);
                        this.txtGrossWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                        this.txtGrossWeightKG.Tag = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                        this.txtGrossWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"])/factor).ToString("###0.##");
                        this.txtTareWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                        this.txtTareWeightKG.Tag = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                        this.txtTareWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]) / factor).ToString("###0.##");
                        this.txtNetWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]).ToString("###0.##");
                        this.txtNetWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]) / factor).ToString("###0.##");
                        this.txtVendorQty.Text = Convert.ToDecimal(dt.Rows[0]["VENDORQTY"]).ToString("###0.##");
                        this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                        this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);
                        this.dtpVehicleArrTime.Tag = Convert.ToString(dt.Rows[0]["FSHIFT"]);
                        Set2ndDateFormat();
                        this.dtpVehicleDisDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEDISCHDATE"]);
                        this.dtpVehicleDisTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEDISCHTIME"]);
                        this.dtpVehicleDisTime.Tag = Convert.ToString(dt.Rows[0]["SSHIFT"]);
                        this.txtStatusRemarks.Text = Convert.ToString(dt.Rows[0]["STATUSREMARKS"]);
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("######");
                        decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                        decimal.TryParse(this.txtVendorQty.Text, out this.VendQty);
                        this.txtVendorQty.Text = this.VendQty.ToString("###0.##");
                        this.txtQtyDiff.Text = (this.VendQty - this.NetWeight).ToString("###0.##");
                        if (Convert.ToInt32(dt.Rows[0]["YARDTYPEID"]) == -1)
                            this.cmbYards.SelectedIndex = -1;
                        else
                            this.cmbYards.SelectedValue = Convert.ToInt32(dt.Rows[0]["YARDTYPEID"]);
                        if (Convert.ToInt32(dt.Rows[0]["BARGEID"]) == -1)
                            this.cmbBarge.SelectedIndex = -1;
                        else
                            this.cmbBarge.SelectedValue = Convert.ToInt32(dt.Rows[0]["BARGEID"]);
                        if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["TRANSCODE"])))
                            this.cmbTranCode.SelectedIndex = -1;
                        else
                            this.cmbTranCode.SelectedValue = Convert.ToString(dt.Rows[0]["TRANSCODE"]);
                        decimal.TryParse(this.txtTareWeightTons.Text, out this.TareWeight);
                        // if (this.TareWeight <= 0)
                        //   this.txtPOBalQty.Text = objGRPOController.GetPOBalance(Convert.ToString(this.txtPONo.Tag), Convert.ToString(this.dtpPODate.Tag)).ToString("#,##0.00##");
                        PopulateGRPOItemGrid();
                        this.btnAdd.Text = Resource.Update;
                        if (Convert.ToInt32(dt.Rows[0]["SAPNO"]) > 0 || !string.IsNullOrEmpty(message))
                            this.mode = "Posted";
                        else
                            this.mode = "Save";
                        LockFields();
                        if (!string.IsNullOrEmpty(message))
                        {
                            this.btnAdd.Enabled = false;
                            lblLock.Text = message;
                        }
                        else
                            lblLock.Text = "";
                        SetDefaultLayout();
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
                if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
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
                    this.btnAdd.Focus();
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
                decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                decimal.TryParse(this.txtVendorQty.Text, out this.VendQty);
                this.txtQtyDiff.Text = (this.VendQty - this.NetWeight).ToString("###0.##");
                if (btnPrint.Enabled == true)
                {
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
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
                decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                decimal.TryParse(this.txtVendorQty.Text, out this.VendQty);
                this.txtQtyDiff.Text = (this.VendQty - this.NetWeight).ToString("###0.##");
                if (this.TareWeight > 0)
                {
                    Set2ndDateFormat();
                    this.dtpVehicleDisDate.Value = DateTime.Today;
                    this.dtpVehicleDisTime.Value = DateTime.Now;
                    UpdatePODetail();
                    this.dgvItemDetail.Enabled = (this.mode == "New" || this.mode == "Save") && this.TareWeight > 0 && this.AuthType == "FA";
                }
                if (btnPrint.Enabled == true)
                {
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
                }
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

        private void dgvItemDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 1 && e.RowIndex >= 0)
                {
                    this.dgvItemDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    DistributeQuantity();
                    //if ((bool)this.dgvItemDetail.CurrentCell.Value == true)
                    //{
                    //    //Use index of TimeOut column
                    //    this.dgvItemDetail.Rows[e.RowIndex].Cells[10].Value = 10;

                    //    //Set other columns values
                    //}
                    //else
                    //{
                    //    //Use index of TimeOut column
                    //    this.dgvItemDetail.Rows[e.RowIndex].Cells[10].Value = 0;

                    //    //Set other columns values
                    //}
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void txtVehicleNo_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void txtDriverName_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void txtDriverTel_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void txtDriverCNIC_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void cmbYards_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void cmbBarge_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void cmbTranCode_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void dtpDocDate_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void cmbStatus_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void dtpVehicleArrDate_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void dtpVehicleArrTime_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void dtpVehicleDisDate_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void dtpVehicleDisTime_Leave(object sender, EventArgs e)
        {
            if (btnPrint.Enabled == true)
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
            }
        }

        private void dtpVehicleDisTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
               // this.txtRemarks2.Focus();
            }
        }

        private void txtRemarks2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtStatusRemarks.Focus();
            }
        }

        private void txtRemarks1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                //this.txtRemarks2.Focus();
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

        
        private void txtDeduction_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cmbTranCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.cmbTranCode.Text) && this.cmbTranCode.Text.IndexOf(':') > 0)
                {
                    this.txtTranName.Text = this.cmbTranCode.Text.Substring(0, this.cmbTranCode.Text.IndexOf(':') - 1);
                }
                else
                {
                    this.txtTranName.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnChnageLog_Click(object sender, EventArgs e)
        {
            try
            {
                frmChangeLog frmChangeLog = new frmChangeLog("GRPO",this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnRefersh_Click(object sender, EventArgs e)
        {
            try
            {
                //DataTable dtPO = objGRPOController.GetPODetail(Convert.ToString(this.txtPONo.Tag),Convert.ToString(this.dtpPODate.Tag));
                //if (dtPO != null && dtPO.Rows.Count > 0)
                //{
                //    this.dtpPODate.Text = Convert.ToString(dtPO.Rows[0]["DOCDATE"]);
                //    this.txtItemCode.Text = Convert.ToString(dtPO.Rows[0]["ITEMCODE"]);
                //    this.txtItemName.Text = Convert.ToString(dtPO.Rows[0]["DSCRIPTION"]);
                //    this.txtWhsCode.Text = Convert.ToString(dtPO.Rows[0]["WHSCODE"]);
                //    this.txtWhsName.Text = Convert.ToString(dtPO.Rows[0]["WHSNAME"]);
                //    this.txtPOQty.Text = Convert.ToDecimal(dtPO.Rows[0]["QUANTITY"]).ToString("###0.##");
                //    this.txtPOBalQty.Text = Convert.ToDecimal(dtPO.Rows[0]["OPENQTY"]).ToString("###0.##");                    
                //    SetDefaultLayout();
                //    this.txtVehicleNo.Focus();
                //}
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

        //private void txtVehicleNo_Leave(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if(string.IsNullOrEmpty(this.txtDocNo.Text) && !string.IsNullOrEmpty(this.txtVehicleNo.Text))
        //        {
        //            this.dtDriverDetail = objGeneralController.GetDriverDetailByVehicleNo("GRPO", this.txtVehicleNo.Text);
        //            if(this.dtDriverDetail != null && this.dtDriverDetail.Rows.Count > 0)
        //            {
        //                this.txtDriverName.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERNAME"]);
        //                this.txtDriverCNIC.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERCNIC"]);
        //                this.txtDriverTel.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERTEL"]);
        //                this.txtDriverAddress.Text = Convert.ToString(dtDriverDetail.Rows[0]["DRIVERADD"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void txtLoadedton_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtCustomFee_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtTestFee_KeyPress(object sender, KeyPressEventArgs e)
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
                this.txtVehicleNo.Focus();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.GRPOLayout;
                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                objWBAReports.strLayoutName = this.cmbLayout.Text;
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
                //report.Load(path + "GRPOLayout.rpt");
                report.Load(path + this.cmbLayout.Text + ".rpt");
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

        private void txtVendorQty_Leave(object sender, EventArgs e)
        {
            try
            {
                decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                decimal.TryParse(this.txtVendorQty.Text, out this.VendQty);
                this.txtQtyDiff.Text = (this.VendQty - this.NetWeight).ToString("###0.##");
                if (btnPrint.Enabled == true)
                {
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserAuthorization.CommPort1 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTempVend_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(Resource.SureDeleteTempVend, this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int DocNum;
                    this.dtDeleteTempVendData.Rows.Clear();
                    foreach (DataGridViewRow row in dgvUnpostedGrpo.Rows)
                    {
                       if ((string.IsNullOrEmpty(Convert.ToString(row.Cells["colSAPNo"].Value)) || Convert.ToString(row.Cells["colSAPNo"].Value) == "0") && Convert.ToString(row.Cells["colCardCode"].Value) == "V-00195" && (Convert.ToString(row.Cells["colStatus"].Value)) == "Completed")
                        {
                            DocNum = Convert.ToInt32(row.Cells["colDocNo"].Value);
                            this.dtDeleteTempVendData.Rows.Add(DocNum);
                        }
                    }
                    if(this.dtDeleteTempVendData.Rows.Count > 0)
                    {
                        objGRPOController.DeleteGRPOTempData(this.dtDeleteTempVendData);
                        PopulateGRPOGrid();
                    }
                    else
                    {
                        MessageBox.Show(Resource.NoDataToDelete, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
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
                if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
                    serialPort2.Close();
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
                if (!string.IsNullOrEmpty(this.txtDocNo.Text) && string.IsNullOrEmpty(this.txtSAPNo.Text))
                {
                    if (MessageBox.Show(Resource.Sure, this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        objGRPOController.DeleteGRPOData(this.txtDocNo.Text);
                        ClearFields();
                        mode = "New";
                        LockFields();
                        PopulateGRPOGrid();
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
