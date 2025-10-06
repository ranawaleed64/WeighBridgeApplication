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
    public partial class frmReturns : Form
    {
        private DeliveryController objDeliveryController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsUomCodes objUomCode;
        private clsLabResults objLabResults;
        private int DocNo;
        private int PONo;
        private decimal Qty;
        private decimal GrossWeight;
        private decimal TareWeight;
        private decimal NetWeight;
        private decimal factor = 1000m;
        private decimal Weight, Density, PostedWeight, SalesPrice;
        private decimal SaleQty, InventoryQty, STDensity, STLitres;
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
                this.cmbSearchBy.Items.Add(Resource.DeliveryNo);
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
                this.lblDeliveryNo.Text = Resource.DeliveryNo;
                this.lblDeliveryDate.Text = Resource.DeliveryDate;
                this.lblDocNo.Text = Resource.DocNo;
                this.lblDocDate.Text = Resource.DocDate;
                this.lblDocStatus.Text = Resource.Status;
                this.lblDeliveryQty.Text = Resource.DeliveryQty;
                this.lblDeliveryBalQty.Text = Resource.DeliveryRemainingQty;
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
                this.lblRemarks1.Text = Resource.Remarks + " 1";
                this.lblRemarks2.Text = Resource.Remarks + " 2";
                this.lblStatusRemarks.Text = Resource.StatusRemarks;
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;
                this.colDelNo.HeaderText = Resource.DeliveryNo;
                this.colDelDate.HeaderText = Resource.DeliveryDate;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;
                this.colCardCode.HeaderText = Resource.VendorCode;
                this.colCardName.HeaderText = Resource.VendorName;
                this.colDelQty.HeaderText = Resource.DeliveryQty;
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
                this.lblDensity.Text = Resource.Density;
                this.lblPostWeight.Text = Resource.PostWeight;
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
                objHeaderInfo.VehicleArrDate = this.dtpVehicleArrDate.Value.Date;
                objHeaderInfo.VehicleArrTime = this.dtpVehicleArrTime.Text.Trim();
                objHeaderInfo.VehicleDisDate = this.dtpVehicleDisDate.Value.Date;
                objHeaderInfo.VehicleDisTime = this.dtpVehicleDisTime.Text.Trim();
                objHeaderInfo.Remarks1 = this.txtRemarks1.Text;
                objHeaderInfo.Remarks2 = this.txtRemarks2.Text;
                objHeaderInfo.StatusRemarks = this.txtStatusRemarks.Text;
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.Station = UserAuthorization.Station;

                int.TryParse(this.txtDeliveryNo.Text, out this.PONo);
                objDetailInfo.PONo = this.PONo;
                int.TryParse(Convert.ToString(this.txtDeliveryNo.Tag), out this.PONo);
                objDetailInfo.PODocEntry = this.PONo;
                int.TryParse(Convert.ToString(this.dtpDeliveryDate.Tag), out this.PONo);
                objDetailInfo.LineNum = this.PONo;
                objDetailInfo.PODate = this.dtpDeliveryDate.Value.Date;

                objDetailInfo.ItemCode = this.txtItemCode.Text;
                objDetailInfo.ItemName = this.txtItemName.Text;
                decimal.TryParse(this.txtDeliveryQty.Text, out this.Qty);
                objDetailInfo.POQty = this.Qty;
                decimal.TryParse(this.txtSOBalQty.Text, out this.Qty);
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
                decimal.TryParse(this.txtPostedWeight.Text, out this.PostedWeight);
                objDetailInfo.PostedWeight = this.PostedWeight;
                decimal.TryParse(this.txtDensity.Text, out this.Density);
                objDetailInfo.Density = this.Density;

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
                this.dtpVehicleArrDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleArrTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleDisDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleDisTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtGrossWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtTareWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtRemarks1.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtRemarks2.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtStatusRemarks.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnSOList.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnDPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnGetWeight.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.txtDensity.Enabled = Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual" && (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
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
                this.txtDeliveryNo.Text = "";
                this.txtDeliveryNo.Tag = "";
                this.dtpDeliveryDate.Tag = "";
                this.dtpDeliveryDate.Value = DateTime.Today;
                this.txtCardCode.Text = "";
                this.txtCardName.Text = "";
                this.txtItemCode.Text = "";
                this.txtItemCode.Tag = "";
                this.txtItemName.Text = "";
                this.txtDeliveryQty.Text = "";
                this.txtSOBalQty.Text = "";
                this.txtSOBalQty.Tag = "0";
                this.txtWhsCode.Text = "";
                this.txtWhsName.Text = "";
                this.txtVehicleNo.Text = "";
                this.txtDriverName.Text = "";
                this.dtpVehicleArrDate.Value = DateTime.Today;
                this.dtpVehicleArrTime.Value = DateTime.Now;
                this.dtpVehicleDisDate.Value = DateTime.Today;
                this.dtpVehicleDisTime.Value = DateTime.Now;
                this.txtGrossWeightKG.Text = "";
                this.txtGrossWeightTons.Text = "";
                this.txtTareWeightKG.Text = "";
                this.txtTareWeightTons.Text = "";
                this.txtNetWeightKG.Text = "";
                this.txtNetWeightTons.Text = "";
                this.txtPostedWeight.Text = "";
                this.txtDensity.Text = "1";
                this.txtDensity.Tag = "N";
                this.txtRemarks1.Text = "";
                this.txtRemarks2.Text = "";
                this.txtStatusRemarks.Text = "";
                this.lblPostUom.Text = "";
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
                else if (this.cmbSearchBy.Text == Resource.DeliveryNo)
                    SearchBy = "DELNO";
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

                DataTable dt = objDeliveryController.GetReturnData(cmbPostStatus.Text, this.txtSearch.Text, SearchBy,strOperator,this.dtpDateFrom.Value,this.dtpDateTo.Value);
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
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        row.Cells["colDELNO"].Value = dr["DELNO"];
                        row.Cells["colDELDocEntry"].Value = dr["DELDOCENTRY"];
                        row.Cells["colLineNum"].Value = dr["LINENUM"];
                        row.Cells["colDELDate"].Value = Convert.ToDateTime(dr["DELDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colDELQty"].Value = Convert.ToDecimal(dr["DELQty"]).ToString("###0.##");
                        row.Cells["colDELBALQty"].Value = Convert.ToDecimal(dr["DELBALQty"]).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                        row.Cells["colPostedWeight"].Value = Convert.ToDecimal(dr["POSTEDWEIGHT"]).ToString("###0.##");
                        row.Cells["colDensity"].Value = dr["DENSITY"];
                        row.Cells["colUomCode"].Value = dr["UOMCODE"];
                        row.Cells["colDENSITYCALCULATION"].Value = dr["DENSITYCALCULATION"];
                        row.Cells["colSalesPrice"].Value = dr["SALESPRICE"];

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /*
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
        */

        private string PrepareRequestBody()
        {
            try
            {
                string status = this.cmbStatus.Text == "Pending" ? "1" : "4";
                Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                Decimal.TryParse(this.txtNetWeightTons.Text, out NetWeight);
                Decimal.TryParse(this.txtPostedWeight.Text, out PostedWeight);
                Decimal.TryParse(this.txtDensity.Text, out Density);
                this.SaleQty = this.PostedWeight;
                string strAddional = "";
                if (Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                {
                    objUomCode = objDeliveryController.GetDeliveryUomDetail(this.txtDeliveryNo.Text, Convert.ToString(this.dtpDeliveryDate.Tag), this.txtItemCode.Text);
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
                        decimal.TryParse(Convert.ToString(this.txtSOBalQty.Tag), out this.SalesPrice);
                        strAddional = "\"UnitPrice\":\"" + Convert.ToDouble(this.SalesPrice) + "\",\"UoMEntry\":\"-1\",\"MeasureUnit\":\"Manual\",\"UnitsOfMeasurment\":\"1\"," +
                        "\"InventoryQuantity\":\"" + this.InventoryQty + "\",\"ChangeInventoryQuantityIndependently\":\"Y\",";
                    }
                }
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string body = "{\"Series\":\"74\",\"CardCode\":\"" + this.txtCardCode.Text + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"U_AppDoc\":\"" + this.txtDocNo.Text + "\",\"U_Calculation\":\"1\"," +
                    "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + this.txtItemCode.Text + "\",\"WarehouseCode\":\"" + this.txtWhsCode.Text + "\",\"Quantity\":\"" + Convert.ToDouble(this.SaleQty) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.txtDeliveryNo.Tag) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dtpDeliveryDate.Tag) + "\",\"BaseType\":\"15\"," +
                    strAddional +
                    "\"U_VehicleNo\":\"" + this.txtVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\",\"U_ArrivalDate\":\"" + arrdate + "\"," +
                    "\"U_ArrivalTime\":\"" + this.dtpVehicleArrTime.Text.Substring(0, 5) + "\",\"U_DispatchDate\":\"" + disdate + "\",\"U_DispatchTime\":\"" + this.dtpVehicleDisTime.Text.Substring(0, 5) + "\"," +
                    "\"U_GrossWeight\":\"" + this.GrossWeight + "\"," +
                    "\"U_TareWeight\":\"" + TareWeight + "\",\"U_Status\":\"" + status + "\",\"U_Remarks1\":\"" + this.txtRemarks1.Text + "\"," +
                    "\"U_Remarks2\":\"" + this.txtRemarks2.Text + "\",\"U_StatusRemarks\":\"" + this.txtStatusRemarks.Text + "\",\"U_WBNum\":\"" + this.txtDocNo.Text + "\"," +
                    "\"U_SalesUom\":\"" + this.lblPostUom.Text + "\",\"U_Density\":\"" + Convert.ToDouble(this.Density) + "\",\"U_STDensity\":\"" + Convert.ToDouble(this.STDensity) + "\"," +
                    "\"U_STLitres\":\"" + Convert.ToDouble(this.STLitres) + "\",\"U_Calculation\":\"1\"}]}"; 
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
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://10.10.10.15:50000/b1s/v1/" + url);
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
        private void Post2SAP()
        {
            try
            {
                string Type = UserAuthorization.PostMethod;
                CalculateSTLitres();
                if (Type == "ServiceLayer")
                {
                    string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                    SendRequest("Login", "POST", body);
                    body = PrepareRequestBody();
                    SendRequest("Returns", "POST", body);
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
                        SAPbobsCOM.Documents odln = companyObject.GetBusinessObject(BoObjectTypes.oReturns);
                        odln.Series = 74;
                        odln.DocDate = this.dtpVehicleDisDate.Value.Date;
                        odln.CardCode = this.txtCardCode.Text;
                        odln.UserFields.Fields.Item("U_AppDoc").Value = this.txtDocNo.Text;
                        odln.UserFields.Fields.Item("U_Calculation").Value = "1";
                        odln.Lines.ItemCode = this.txtItemCode.Text;
                        odln.Lines.WarehouseCode = this.txtWhsCode.Text;
                        Decimal.TryParse(this.txtPostedWeight.Text, out PostedWeight);
                        this.SaleQty = this.PostedWeight;
                        Decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);                        
                        odln.Lines.BaseEntry = Convert.ToInt32(this.txtDeliveryNo.Tag);
                        odln.Lines.BaseLine = Convert.ToInt32(this.dtpDeliveryDate.Tag);
                        odln.Lines.BaseType = 15;
                        if (Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                        {
                            objUomCode = objDeliveryController.GetDeliveryUomDetail(this.txtDeliveryNo.Text, Convert.ToString(this.dtpDeliveryDate.Tag), this.txtItemCode.Text);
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
                        odln.Lines.Quantity = Convert.ToDouble(this.SaleQty);
                        odln.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
                        odln.Lines.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                        odln.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = this.dtpVehicleArrDate.Value.Date;
                        odln.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = this.dtpVehicleArrTime.Text;
                        odln.Lines.UserFields.Fields.Item("U_DispatchDate").Value = this.dtpVehicleDisDate.Value.Date;
                        odln.Lines.UserFields.Fields.Item("U_DispatchTime").Value = this.dtpVehicleDisTime.Text;
                        Decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                        odln.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(this.GrossWeight);
                        Decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                        odln.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(this.TareWeight);
                        odln.Lines.UserFields.Fields.Item("U_Status").Value = this.cmbStatus.Text == "Pending" ? "1" : "4";
                        odln.Lines.UserFields.Fields.Item("U_Remarks1").Value = this.txtRemarks1.Text;
                        odln.Lines.UserFields.Fields.Item("U_Remarks2").Value = this.txtRemarks2.Text;
                        odln.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = this.txtStatusRemarks.Text;
                        odln.Lines.UserFields.Fields.Item("U_WBNum").Value = this.txtDocNo.Text;
                        odln.Lines.UserFields.Fields.Item("U_SalesUom").Value = this.lblPostUom.Text;
                        decimal.TryParse(this.txtDensity.Text, out this.Density);
                        odln.Lines.UserFields.Fields.Item("U_Density").Value = Convert.ToDouble(this.Density);
                        odln.Lines.UserFields.Fields.Item("U_STDensity").Value = Convert.ToDouble(this.STDensity);
                        odln.Lines.UserFields.Fields.Item("U_STLitres").Value = Convert.ToDouble(this.STLitres);
                        odln.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                        int odlnno = odln.Add();
                        if (odlnno != 0)
                        {
                            string Message = companyObject.GetLastErrorDescription();
                            objDeliveryController.UpdateReturnPostStatus(this.txtDocNo.Text, Message);
                            MessageBox.Show(Message);
                        }
                        else
                        {
                            if (odln.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                            {
                                this.txtSAPNo.Text = odln.DocNum.ToString();
                                objDeliveryController.UpdateReturnPostStatus(this.txtDocNo.Text, "OK-" + odln.DocNum);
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
                if (string.IsNullOrEmpty(this.txtDeliveryNo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.SONoMsg + ". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtVehicleNo.Text.Trim()))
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
                decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                if (TareWeight < 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.TareWeightMsg + ". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtDensity.Text, out Density);
                if (Density == 1 && Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.DensityMsg + ". \n";
                    Counter++;
                }
                if (Density != 1 && (Convert.ToString(this.txtDensity.Tag) == "N" || Convert.ToString(this.txtItemCode.Tag) != "Manual"))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.DensityMsg1 + ". \n";
                    Counter++;
                }
                if (Density != 0 && Density <= .4m && Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.Density4 + ". \n";
                    Counter++;
                }
                if (Density != 0 && Density > 1 && Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.DensityLess1 + ". \n";
                    Counter++;
                }
                if (GrossWeight != 0 && TareWeight != 0 && Density == 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.DensityZero + ". \n";
                    Counter++;
                }
                /*
                if (string.IsNullOrEmpty(this.txtDocNo.Text) || this.txtDocNo.Text == "0")
                {
                    if (objDeliveryController.IsRecordAlreadyExists(this.dtpDocDate.Value, this.txtVehicleNo.Text.Trim().ToUpper(), this.txtDriverName.Text.Trim().ToUpper(), "Return") > 0)
                    {
                        strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.AlreadyExist + ". \n";
                        Counter++;
                    }
                }
                */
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
        private void CalculatePostedWeight()
        {
            try
            {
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void CalculateSTLitres()
        {
            try
            {
                objLabResults = objGeneralController.GetLabResults(this.txtItemCode.Text, this.dtpVehicleDisDate.Value.Date);
                this.STDensity = objLabResults.STDensity;
                if (this.STDensity != 0)
                {
                    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                    this.STLitres = Math.Round(this.NetWeight / this.STDensity, 0);
                }
                else
                {
                    this.STLitres = 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion End Code for Helper Methods
        public frmReturns()
        {
            try
            {
                InitializeComponent();

                try
                {
                    objDeliveryController = new DeliveryController();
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
                InitializeBranches();
                path = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                this.cmbSearchBy.SelectedIndex = 3;
                this.cmbOperator.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 2;
                this.dtpDateFrom.Value = DateTime.Today;
                this.dtpDateTo.Value = DateTime.Today;
                this.txtDensity.Text = "1";
                this.txtDensity.Tag = "N";
                this.txtSOBalQty.Tag = "0";
                this.rdbScale1.Checked = true;
                if (this.cmbBranch.Items.Count > 0)
                    cmbBranch.SelectedIndex = 0;
                PopulateReturnGrid();
                this.AuthType = objAController.GetAuthenticationType("Sales Return");
                this.mode = "New";
                LockFields();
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
                DataTable dt = objGeneralController.GetAllBranches();
                if (dt != null && dt.Rows.Count > 0)
                {
                    cmbBranch.DataSource = dt.DefaultView;
                    cmbBranch.BindingContext = new BindingContext();
                    cmbBranch.DisplayMember = "BPLName";
                    cmbBranch.ValueMember = "BPLId";

                    //cmbTrfBranch.DataSource = dt.DefaultView;
                    //cmbTrfBranch.BindingContext = new BindingContext();
                    //cmbTrfBranch.DisplayMember = "BPLName";
                    //cmbTrfBranch.ValueMember = "BPLId";
                }
            }
            catch (Exception ex)
            {

                throw ex;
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
                    this.dtpVehicleArrDate.Value = DateTime.Today;
                    this.dtpVehicleArrTime.Value = DateTime.Now;
                }
                else
                {
                    this.txtTareWeightKG.Text = this.txtWeight.Text;
                    decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                    this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                    this.cmbStatus.Text = "Completed";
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
                CalculatePostedWeight();
                if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                    this.btnSOList.Focus();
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
                    this.txtDocNo.Text = objDeliveryController.InsertReturnsData(PopulateObject());
                    decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                    if (this.TareWeight > 0)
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
                            report.Load(path + "ReturnLayout.rpt");
                            report.RecordSelectionFormula = "";
                            report.RecordSelectionFormula += "{Command_1.DOCNO} = " + Convert.ToInt32(this.txtDocNo.Text);
                            SetReportDatabaseConnection(report);
                            report.Refresh();
                            report.PrintToPrinter(1, false, 1, 1);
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
                frmOpenDeliveryList frmSOList = new frmOpenDeliveryList();
                frmSOList.ShowDialog(this);
                if (frmSOList.vDeliveryNo != 0)
                {
                    this.txtDeliveryNo.Text = Convert.ToString(frmSOList.vDeliveryNo);
                    this.txtDeliveryNo.Tag = Convert.ToString(frmSOList.vDeliveryDocEntry);
                    this.dtpDeliveryDate.Tag = Convert.ToString(frmSOList.vLineNum);
                    this.dtpDeliveryDate.Text = frmSOList.vDeliveryDate;
                    this.txtCardCode.Text = frmSOList.vCardCode;
                    this.txtCardName.Text = frmSOList.vCardName;
                    this.txtItemCode.Text = frmSOList.vItemCode;
                    this.txtItemName.Text = frmSOList.vItemName;
                    this.txtWhsCode.Text = frmSOList.vWhsCode;
                    this.txtWhsName.Text = frmSOList.vWhsName;
                    this.txtDeliveryQty.Text = frmSOList.vQuantity.ToString("###0.##");
                    this.txtSOBalQty.Text = frmSOList.vOpenQuantity.ToString("###0.##");
                    this.lblPostUom.Text = frmSOList.vUomCode;
                    this.txtDensity.Tag = frmSOList.vDensityCalculation;
                    this.txtSOBalQty.Tag = frmSOList.vSALESPRICE;
                    this.txtVehicleNo.Text = frmSOList.vVehicleNo;
                    this.txtDriverName.Text = frmSOList.vDriverName;
                    this.txtItemCode.Tag = objDeliveryController.GetDeliveryUomCode(this.txtDeliveryNo.Text, Convert.ToString(this.dtpDeliveryDate.Tag), this.txtItemCode.Text);
                    this.txtDensity.Enabled = Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual";
                    if (!(Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual"))
                        this.txtDensity.Text = "1";
                    CalculatePostedWeight();
                    //this.txtPostedWeight.Text = "0";
                    this.dtpDocDate.Focus();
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
                frmReturnsList frmReturnList = new frmReturnsList();
                frmReturnList.ShowDialog(this);
                if (frmReturnList.vDocNo != 0)
                {
                    this.txtDocNo.Text = frmReturnList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    DataTable dt = objDeliveryController.GetReturnDATAByDocNo(this.txtDocNo.Text);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                        rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                        rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                        this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);
                        this.txtDeliveryNo.Text = Convert.ToString(dt.Rows[0]["DELNO"]);
                        this.txtDeliveryNo.Tag = Convert.ToString(dt.Rows[0]["DELDOCENTRY"]);
                        this.dtpDeliveryDate.Tag = Convert.ToString(dt.Rows[0]["LINENUM"]);
                        this.dtpDeliveryDate.Value = Convert.ToDateTime(dt.Rows[0]["DELDATE"]);
                        this.txtCardCode.Text = Convert.ToString(dt.Rows[0]["CARDCODE"]);
                        this.txtCardName.Text = Convert.ToString(dt.Rows[0]["CARDNAME"]);
                        this.txtItemCode.Text = Convert.ToString(dt.Rows[0]["ITEMCODE"]);
                        this.txtItemName.Text = Convert.ToString(dt.Rows[0]["ITEMNAME"]);
                        this.txtDeliveryQty.Text = Convert.ToDecimal(dt.Rows[0]["DELQTY"]).ToString("###0.##");
                        this.txtSOBalQty.Text = Convert.ToDecimal(dt.Rows[0]["DELBALQTY"]).ToString("###0.##");
                        this.txtWhsCode.Text = Convert.ToString(dt.Rows[0]["WHSCODE"]);
                        this.txtWhsName.Text = Convert.ToString(dt.Rows[0]["WHSNAME"]);
                        this.txtVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.txtGrossWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                        this.txtGrossWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]) / factor).ToString("###0.##");
                        this.txtTareWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                        this.txtTareWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]) / factor).ToString("###0.##");
                        this.txtNetWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]).ToString("###0.##");
                        this.txtNetWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]) / factor).ToString("###0.##");
                        this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                        this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);
                        this.dtpVehicleDisDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEDISDATE"]);
                        this.dtpVehicleDisTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEDISTIME"]);
                        this.txtRemarks1.Text = Convert.ToString(dt.Rows[0]["REMARKS1"]);
                        this.txtRemarks2.Text = Convert.ToString(dt.Rows[0]["REMARKS2"]);
                        this.txtStatusRemarks.Text = Convert.ToString(dt.Rows[0]["STATUSREMARKS"]);
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("######");
                        this.txtPostedWeight.Text = Convert.ToDecimal(dt.Rows[0]["POSTEDWEIGHT"]).ToString("###0.##");
                        this.txtDensity.Text = Convert.ToDecimal(dt.Rows[0]["DENSITY"]).ToString("###0.####");
                        this.lblPostUom.Text = Convert.ToString(dt.Rows[0]["UOMCODE"]);
                        this.txtDensity.Tag = Convert.ToString(dt.Rows[0]["DENSITYCALCULATION"]);
                        this.txtSOBalQty.Tag = Convert.ToString(dt.Rows[0]["SALESPRICE"]);
                        this.txtItemCode.Tag = objDeliveryController.GetDeliveryUomCode(this.txtDeliveryNo.Text, Convert.ToString(this.dtpDeliveryDate.Tag), this.txtItemCode.Text);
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
                    this.dtpDocDate.Value = Convert.ToDateTime(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocDate"].Value);
                    this.rdbScale1.Checked = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtDeliveryNo.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDELNo"].Value);
                    this.txtDeliveryNo.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDELDocEntry"].Value);
                    this.dtpDeliveryDate.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colLineNum"].Value);
                    this.dtpDeliveryDate.Value = Convert.ToDateTime(this.dgvDelivery.Rows[e.RowIndex].Cells["colDELDate"].Value);
                    this.txtCardCode.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.txtItemCode.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    this.txtItemName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colItemName"].Value);
                    this.txtDeliveryQty.Text = Convert.ToDecimal(this.dgvDelivery.Rows[e.RowIndex].Cells["colDELQty"].Value).ToString();
                    this.txtSOBalQty.Text = Convert.ToDecimal(this.dgvDelivery.Rows[e.RowIndex].Cells["colDELBALQty"].Value).ToString();
                    this.txtWhsCode.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    this.txtWhsName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    this.txtVehicleNo.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.txtGrossWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightTons"].Value);
                    this.txtTareWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightTons"].Value);
                    this.txtNetWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colNetWeightKG"].Value);
                    this.txtNetWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colNetWeightTons"].Value);
                    this.dtpVehicleArrDate.Value = Convert.ToDateTime(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value);
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    this.dtpVehicleDisDate.Value = Convert.ToDateTime(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleDisDate"].Value);
                    this.dtpVehicleDisTime.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleDisTime"].Value);
                    this.txtRemarks1.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colRemarks1"].Value);
                    this.txtRemarks2.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colRemarks2"].Value);
                    this.txtStatusRemarks.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    this.txtPostedWeight.Text = Convert.ToDecimal(this.dgvDelivery.Rows[e.RowIndex].Cells["colPostedWeight"].Value).ToString("###0.##");
                    this.txtDensity.Text = Convert.ToDecimal(this.dgvDelivery.Rows[e.RowIndex].Cells["colDensity"].Value).ToString("###0.####");
                    this.lblPostUom.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colUomCode"].Value);
                    this.txtDensity.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDENSITYCALCULATION"].Value);
                    this.txtSOBalQty.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colSalesPrice"].Value);
                    this.txtItemCode.Tag = objDeliveryController.GetDeliveryUomCode(this.txtDeliveryNo.Text, Convert.ToString(this.dtpDeliveryDate.Tag), this.txtItemCode.Text);
                    this.btnAdd.Text = Resource.Update;
                    if (Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colSAPNo"].Value) > 0)
                        this.mode = "Posted";
                    else
                        this.mode = "Save";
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
                this.txtVehicleNo.Focus();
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
                this.dtpVehicleDisTime.Focus();
            }
        }

        private void dtpVehicleLoadTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtRemarks1.Focus();
            }
        }

        private void txtRemarks1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtRemarks2.Focus();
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.ReturnsLayout;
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

        private void btnDPrint_Click(object sender, EventArgs e)
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(path + "ReturnLayout.rpt");
                report.RecordSelectionFormula = "";
                report.RecordSelectionFormula += "{Command_1.DOCNO} = " + Convert.ToInt32(this.txtDocNo.Text);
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

        private void txtTareWeightKG_KeyPress_1(object sender, KeyPressEventArgs e)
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

        private void txtDensity_Enter(object sender, EventArgs e)
        {
            try
            {
                this.txtDensity.ReadOnly = !(Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDensity_Leave(object sender, EventArgs e)
        {
            try
            {
                //if (Convert.ToString(this.txtDensity.Tag) == "Y" && Convert.ToString(this.txtItemCode.Tag) == "Manual")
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

        private void frmReturns_Activated(object sender, EventArgs e)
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
                PopulateReturnGrid();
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
                PopulateReturnGrid();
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
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmReturns_Deactivate(object sender, EventArgs e)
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
