using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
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
    public partial class frmDelivery : Form
    {
        private OpenFileDialog open = null;
        private DeliveryController objDeliveryController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private int DocNo,count,mcount;
        private int PONo, itime, ishift;
        private Int32 Id_Col;
        private decimal Qty,LoadQty;
        private decimal GrossWeight, PrevGrossWeight, GrossWeightTag, perTon, TotalLog;
        private decimal TareWeight, TareWeightTag, PrevTareWeight;
        private decimal NetWeight, SOBalance, TotalSOBalance, StdNetWeight, StdNetWeightRow,LineSOBalQty,TotalLineDisQty;
        private decimal factor = 1000m;
        private decimal Weight,Density,PostedWeight,SalesPrice;
        private decimal SaleQty, Tolerance,SODifference, InventoryQty,STDensity,STLitres;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode, path, Session,AppDoc,sMSONO;
        string SAPDocNum = "";
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b",AuthType;
        private DateTime vdate;
        private List<string> lstSO = new List<string>();
        private List<string> lstBulkerSerials = new List<string>();
        private DataTable dtShift;
        private bool _suppress;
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

        private void GetArabicPortionFromText()
        {
            try
            {
                string text = this.txtDriverDoc.Text;
                int startindex = 0;
                int endindex = 0;
                int index = 0;
                bool flag = false;
                foreach (char character in text.ToCharArray())
                {
                    if (character >= 0x600 && character <= 0x6ff)
                        flag = true;
                    if (character >= 0x750 && character <= 0x77f)
                        flag = true;
                    if (character >= 0xfb50 && character <= 0xfc3f)
                        flag = true;
                    if (character >= 0xfe70 && character <= 0xfefc)
                        flag = true;
                    index++;
                    if (startindex == 0 && flag == true)
                        startindex = index;
                    if (startindex != 0 && flag == true)
                        endindex = index;
                    flag = false;
                }
                if (startindex > 0 && endindex > 0 && text.Length > endindex)
                    try
                    {
                        this.txtDriverName.Text = text.Substring(startindex - 1, (endindex - startindex) + 1);
                    }
                    catch(Exception ex)
                    {

                    }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void SetDataFromResources()
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.DocNo);
                this.cmbSearchBy.Items.Add(Resource.SONo);
                this.cmbSearchBy.Items.Add(Resource.ItemName);
                this.cmbSearchBy.Items.Add(Resource.CustName);
                //this.cmbSearchBy.Items.Add(Resource.CustRef);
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
                /*
                this.lblSONo.Text = Resource.SONo;
                this.lblSODate.Text = Resource.SODate;
                */
                this.lblDocNo.Text = Resource.DocNo;
                this.lblDocDate.Text = Resource.DocDate;
                this.lblDriverName.Text = Resource.DriverName;
                this.lblVehicleNo.Text = Resource.VehicleNo;
                this.lblVehicleArrDate.Text = Resource.ArrDate;
                this.lblVehicleArrTime.Text = Resource.ArrTime;
                this.lblVehicleLoadDate.Text = Resource.LoadDate;
                this.lblVehicleLoadTime.Text = Resource.LoadTime;
                this.lblGrossWeightKg.Text = Resource.GrossWeight;
                this.lblTareWeightKg.Text = Resource.TareWeight;
                this.lblNetWeightKg.Text = Resource.NetWeight;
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
        private int GetShift(string Time)
        {
            try
            {
                string[] arr = new string[2];
                arr = Time.Split(' ')[0].Split(':');
                if (arr.Length >= 2)
                {
                    itime = (Convert.ToInt32(arr[0]) * 60) + Convert.ToInt32(arr[1]);
                    foreach (DataRow d in this.dtShift.Rows)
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CalculateSODiffrence()
        {
            try
            {
                decimal.TryParse(this.txtGrossWeightTons.Text, out this.GrossWeight);
                decimal.TryParse(this.txtTareWeightTons.Text, out this.TareWeight);
                decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);
                if (GrossWeight > 0 && TareWeight > 0)
                {
                    //this.txtSODifference.Text = (this.LoadQty - NetWeight).ToString("#,##0.###");
                    this.txtSODifference.Text = (this.NetWeight - this.LoadQty).ToString("#,##0.###");
                }
                else
                    this.txtSODifference.Text = "0";
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void DistributeQuantity()
        {
            try
            {
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    dgvr.Cells["colIReceivedQty"].Value = "0";
                }
                decimal.TryParse(this.txtGrossWeightTons.Text, out this.GrossWeight);
                decimal.TryParse(this.txtTareWeightTons.Text, out this.TareWeight);
                decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                if (this.txtItemName.Text.Trim().ToLower().Contains("bulk"))
                {
                    if (GrossWeight > 0 && TareWeight > 0)
                        this.txtLoadQty.Text = this.txtNetWeightTons.Text;
                }
                decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);                
                this.TotalSOBalance = 0;
                if (this.dgvItemDetail != null && this.dgvItemDetail.Rows.Count > 0)
                {
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)) && this.LoadQty > 0)
                        {
                            decimal.TryParse(Convert.ToString(dgvr.Cells["colISoBalQty"].Value), out this.SOBalance);
                            if (this.SOBalance >= this.LoadQty)
                            {
                                dgvr.Cells["colIReceivedQty"].Value = this.LoadQty.ToString("#,##0.###");
                                this.LoadQty = 0;
                            }
                            else
                            {
                                dgvr.Cells["colIReceivedQty"].Value = this.SOBalance.ToString("#,##0.###");
                                this.LoadQty -= this.SOBalance;
                            }
                        }
                    }
                }
                CalculateSODiffrence();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CalculateSoBalance()
        {
            try
            {
                this.TotalSOBalance = 0;
                if (this.dgvItemDetail != null && this.dgvItemDetail.Rows.Count > 0)
                {
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))
                        {
                            decimal.TryParse(Convert.ToString(dgvr.Cells["colISOBalQty"].Value), out this.SOBalance);
                            this.TotalSOBalance += this.SOBalance;
                        }
                    }
                }
                this.txtBalQty.Text = this.TotalSOBalance.ToString("#,##0.####");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void SetDefaultLayout()
        {
            try
            {
                string item = "";
                if (this.dgvItemDetail != null && this.dgvItemDetail.Rows.Count > 0)
                {
                    foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))
                        {
                            item = item + "'" + Convert.ToString(dgvr.Cells["colIItemCode"].Value) + "',";
                        }
                    }
                    if (item.Length > 0)
                        item = item.Substring(0, item.Length - 1);
                    string DefLayout = objGeneralController.GetDefaultLayout("ODLN", this.txtCardCode.Text, item);
                    if (!string.IsNullOrEmpty(DefLayout))
                    {
                        this.cmbLayout.Text = DefLayout;
                    }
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
                objHeaderInfo.SOItemCode = this.txtItemCode.Text;
                objHeaderInfo.VehcileNo = this.txtVehicleNo.Text;
                objHeaderInfo.DriverName = this.txtDriverName.Text;
                objHeaderInfo.DriverCNIC = this.cmbDriverCNIC.SelectedIndex != -1 ? Convert.ToString(this.cmbDriverCNIC.SelectedValue) : "";
                objHeaderInfo.DriverDoc = this.txtDriverDoc.Text;
                objHeaderInfo.VehicleArrDate = this.dtpVehicleArrDate.Value.Date;
                objHeaderInfo.VehicleArrTime = this.dtpVehicleArrTime.Value.ToString("HH:mm:ss");
                if (!string.IsNullOrEmpty(this.dtpVehicleLoadTime.Text.Trim()))
                {
                    objHeaderInfo.VehicleDisDate = this.dtpVehicleLoadDate.Value.Date;
                    objHeaderInfo.VehicleDisTime = this.dtpVehicleLoadTime.Value.ToString("HH:mm:ss");
                }
                else
                {
                    objHeaderInfo.VehicleDisDate = Convert.ToDateTime("01/01/1900");
                    objHeaderInfo.VehicleDisTime = "00:00:00";
                }
                objHeaderInfo.FShift = Convert.ToInt16(this.dtpVehicleArrTime.Tag);
                objHeaderInfo.SShift = Convert.ToInt16(this.dtpVehicleLoadTime.Tag);
                //Set Promotion
                objHeaderInfo.ISPROMOTION = Convert.ToString(checkBox1.Checked);
                decimal prom;
                objHeaderInfo.PROMWEIGHT = decimal.TryParse(this.txtPromWe.Text, out  prom) ? prom : 0;

                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                objHeaderInfo.TareWeight = this.TareWeight;
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                objHeaderInfo.GrossWeight = this.GrossWeight;
                decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                objHeaderInfo.NetWeight = this.NetWeight;
                decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);
                objHeaderInfo.LoadQty = this.LoadQty;
                objHeaderInfo.PackerId = this.cmbPackerNo.SelectedIndex != -1 ? Convert.ToInt16(this.cmbPackerNo.SelectedValue) : -1;
                objHeaderInfo.BargeId = this.cmbBarge.SelectedIndex != -1 ? Convert.ToInt16(this.cmbBarge.SelectedValue) : -1;
                objHeaderInfo.TransCode = this.cmbTranCode.SelectedIndex != -1 ? Convert.ToString(this.cmbTranCode.SelectedValue) : "";
                if (this.txtItemName.Text.Trim().ToLower().Contains("bulk"))
                {
                    decimal.TryParse(this.txtNetWeightTons.Text, out this.LoadQty);
                }
                else
                    decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);
                objHeaderInfo.TotalDispatchQty = this.LoadQty;
                decimal.TryParse(this.txtBalQty.Text, out this.LoadQty);
                objHeaderInfo.BalanceQty = this.LoadQty;
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.Station = UserAuthorization.Station;
                objHeaderInfo.Remarks1 = "";
                objHeaderInfo.Remarks2 = "";
                objHeaderInfo.StatusRemarks = "";
                sMSONO = "";
                mcount = 0;
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out this.PostedWeight);
                    if (!string.IsNullOrEmpty(Convert.ToString(dgvr.Cells["colIItemCode"].Value)))
                    {
                        objDetailInfo = new clsDetailInfo();
                        objDetailInfo.ItemCode = Convert.ToString(dgvr.Cells["colIItemCode"].Value);
                        objDetailInfo.PONo = Convert.ToInt32(dgvr.Cells["colISONO"].Value);
                        objDetailInfo.PODocEntry = Convert.ToInt32(dgvr.Cells["colISODocEntry"].Value);
                        objDetailInfo.POQty = Convert.ToDecimal(dgvr.Cells["colISOQty"].Value);
                        objDetailInfo.POBalQty = Convert.ToDecimal(dgvr.Cells["colISOBalQty"].Value);
                        objDetailInfo.LineNum = Convert.ToInt32(dgvr.Cells["colILineNum"].Value);                       
                        objDetailInfo.PostedWeight = this.PostedWeight;
                        objDetailInfo.WhsCode = Convert.ToString(dgvr.Cells["colIWhsCode"].Value);


                        objDetailInfo.IsPromotion = Convert.ToString(dgvr.Cells["Promotion"].Value);
                        objDetailInfo.IsPromotionWeig = Convert.ToString(dgvr.Cells["PrmWeight"].Value);
                        objDetailInfo.noOfBg = Convert.ToString(dgvr.Cells["colNoBags"].Value);


                        objDetailInfo.LoadQty = Convert.ToDecimal(dgvr.Cells["colLoading"].Value);
                        objDetailInfo.NetWeight = Convert.ToDecimal(dgvr.Cells["colINetWeightKG"].Value);
                        objDetailInfo.TareWeight = Convert.ToDecimal(dgvr.Cells["colITareWeightKG"].Value);
                        objDetailInfo.GrossWeight = Convert.ToDecimal(dgvr.Cells["colIGrossWeightKG"].Value);


                        objDetailInfo.TareWeightTon = Convert.ToDecimal(dgvr.Cells["colITareWeightTons"].Value);
                        objDetailInfo.NetWeightTon = Convert.ToDecimal(dgvr.Cells["colINetWeightTons"].Value);
                        objDetailInfo.GrossWeightTon = Convert.ToDecimal(dgvr.Cells["colIGrossWeightTons"].Value);


                        Int32.TryParse(Convert.ToString(dgvr.Cells["colId_Col"].Value), out Id_Col);
                        objDetailInfo.Id_Col = Id_Col;
                        lst.Add(objDetailInfo);
                        if (this.PostedWeight > 0)
                        {
                            mcount += 1;
                            sMSONO = sMSONO + Convert.ToInt32(dgvr.Cells["colISONO"].Value) + ",";
                        }
                    }
                }
                if (sMSONO.Length > 0)
                    objHeaderInfo.MSONO = sMSONO.Substring(0, sMSONO.Length - 1);
                else
                    objHeaderInfo.MSONO = sMSONO;
                if (mcount > 1)
                    objHeaderInfo.FlgMulti = 1;
                else
                    objHeaderInfo.FlgMulti = 0;
                objHeaderInfo.LstDetailInfo = lst;
                objHeaderInfo.ClstBulkerSeals = lstBulkerSerials;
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
                decimal.TryParse(this.txtGrossWeightTons.Text, out this.GrossWeight); 
                this.dtpDocDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y"; 
                this.rdbScale1.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.rdbScale2.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbStatus.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtVehicleNo.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtDriverName.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbDriverCNIC.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbPackerNo.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.dtpVehicleArrDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleArrTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleLoadDate.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.dtpVehicleLoadTime.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtGrossWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.txtTareWeightKG.Enabled = (this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y";
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnItemSOList.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnCustList.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnDPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnChangeLog.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnGetWeight.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y") && this.AuthType == "FA";
                this.dgvItemDetail.Enabled = (this.mode == "New" || this.mode == "Save") && this.AuthType == "FA";
                this.btnChooseSO.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.txtLoadQty.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbPackerNo.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbBarge.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.cmbTranCode.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.AuthType == "FA";
                this.btnDelete.Enabled = false; //this.mode == "Save" && UserAuthorization.SuperUser == "Y" && txtSAPNo.Text.Trim() == "";
                this.btnTable.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes") && this.txtItemName.Text.Trim().ToLower().Contains("bulk") && this.AuthType == "FA";
                this.btnDriverDoc.Enabled = (this.mode == "New" || this.mode == "Save") && (this.GrossWeight == 0 || UserAuthorization.SuperUser == "Y" || UserAuthorization.IsSupervisor == "Yes")  && this.AuthType == "FA";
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
                this.txtVehicleNo.Text = "";
                this.txtDriverName.Text = "";
                this.txtDriverName.Text = "";
                this.cmbDriverCNIC.SelectedIndex = -1;
                this.txtDriverDoc.Text = "";
                this.txtDriverDoc.Tag = "";
                this.dtpVehicleArrDate.Value = DateTime.Today;
                this.dtpVehicleArrTime.Value = DateTime.Now;
                this.dtpVehicleArrTime.Tag = 0;
                this.dtpVehicleLoadTime.Tag = 0;
                this.txtGrossWeightKG.Text = "";
                this.txtGrossWeightKG.Tag = "";
                this.txtGrossWeightTons.Text = "";
                this.txtTareWeightKG.Text = "";
                this.txtTareWeightKG.Tag = "";
                this.txtTareWeightTons.Text = "";
                this.txtNetWeightKG.Text = "";
                this.txtNetWeightTons.Text = "";
                this.txtLoadQty.Text = "";
                this.txtBalQty.Text = "";
                this.txtSODifference.Text = "";
                this.cmbPackerNo.SelectedIndex = -1;
                this.cmbBarge.SelectedIndex = -1;
                this.cmbTranCode.SelectedIndex = -1;
                this.txtTranName.Text = "";
                this.txtItemCode.Text = "";
                this.txtItemName.Text = "";
                this.txtItemGroup.Text = "";
                this.checkBox1.Checked = false;
                this.txtPromWe.Text = "";
                this.txtDaySRNO.Text = "";
                this.lstBulkerSerials.Clear();
                this.dgvItemDetail.Rows.Clear();
                this.dgvItemDetail.Rows.Add(1);
                this.btnAdd.Text = "Add";
                this.lblLock.Text = "";
                Set2ndDateFormat();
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
                decimal SecWeight = 0;
                decimal.TryParse(this.txtGrossWeightKG.Text, out SecWeight);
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
                    this.dtpVehicleLoadTime.Format = DateTimePickerFormat.Custom;
                    this.dtpVehicleLoadTime.CustomFormat = "hh:mm tt";
                }
            }
            catch (Exception ex)
            {
                throw ex;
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
                else if (this.cmbSearchBy.Text == Resource.CustName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                else if (this.cmbSearchBy.Text == Resource.SONo)
                    SearchBy = "MSONO";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ITEMNAME";

                if (this.cmbOperator.Text == Resource.StartsWith)
                    strOperator = "StartsWith";
                else if (this.cmbOperator.Text == Resource.EndsWith)
                    strOperator = "EndsWith";
                else if (this.cmbOperator.Text == Resource.Contains)
                    strOperator = "Contains";
                else if (this.cmbOperator.Text == Resource.EqualTo)
                    strOperator = "EqualTo";


                DataTable dt = objDeliveryController.GetDeliveryData(cmbPostStatus.Text, this.txtSearch.Text, SearchBy,strOperator,this.dtpDateFrom.Value.Date, this.dtpDateTo.Value.Date);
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
                        row.Cells["colVehicleLoadDate"].Value = Convert.ToDateTime(dr["VEHICLELOADDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverDOC"].Value = dr["DRIVERDOC"];
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];                        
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
                        row.Cells["colLoadQty"].Value = Convert.ToDecimal(dr["LOADQTY"]).ToString("###0.##");
                        row.Cells["colBalQty"].Value = Convert.ToDecimal(dr["BALQTY"]).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                        row.Cells["colItemCode"].Value = dr["ITEMCODE"];
                        row.Cells["colItemName"].Value = dr["ITEMNAME"];
                        row.Cells["colItemGroup"].Value = dr["ITEMGROUP"];
                        row.Cells["colPackerId"].Value = dr["PackerId"];
                        row.Cells["colBargeId"].Value = dr["BargeId"];
                        row.Cells["colTransCode"].Value = dr["TransCode"];
                        row.Cells["colDaySerialNo"].Value = dr["DAYSERIALNO"];
                        row.Cells["colFShift"].Value = dr["FSHIFT"];
                        row.Cells["colSShift"].Value = dr["SSHIFT"];
                        if (Convert.ToString(dr["STATUS"]) == "Canceled")
                            row.Cells["colPostStatus"].Value = "Canceled";
                        else if (!string.IsNullOrEmpty(Convert.ToString(dr["SAPNO"])) && Convert.ToInt32(dr["SAPNO"]) > 0)
                            row.Cells["colPostStatus"].Value = "Posted";
                        else
                            row.Cells["colPostStatus"].Value = "Unposted";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateDeliveryItemDetailGrid()
        {
            try
            {
                this.dgvItemDetail.Rows.Clear();
                DataTable dtDetail = objDeliveryController.GetDeliveryDetailData(this.txtDocNo.Text);
                if(dtDetail != null && dtDetail.Rows.Count > 0)
                {
                    int RowIndex = 0;
                   // if (mode == "Posted")
                        this.dgvItemDetail.Rows.Add(dtDetail.Rows.Count);
                    //else
                    //  this.dgvItemDetail.Rows.Add(dtDetail.Rows.Count + 1);
                    LineSOBalQty = 0;
                    foreach (DataRow dr in dtDetail.Rows)
                    {
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISRNO"].Value = (RowIndex + 1);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISONO"].Value = Convert.ToString(dr["SONO"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISoDocEntry"].Value = Convert.ToString(dr["SODocEntry"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colILineNum"].Value = Convert.ToString(dr["LineNum"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIItemCode"].Value = Convert.ToString(dr["ItemCode"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIItemName"].Value = Convert.ToString(dr["ItemName"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsCode"].Value = Convert.ToString(dr["WhsCode"]);
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISOQty"].Value = Convert.ToDecimal(dr["SOQty"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colISoBalQty"].Value = Convert.ToDecimal(dr["SOBalQty"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIReceivedQty"].Value = Convert.ToDecimal(dr["DISPATCHQTY"]).ToString("#,##0.####");
                        if (!string.IsNullOrEmpty(dr["ISPROMOTION"].ToString()))
                        {
                            this.dgvItemDetail.Rows[RowIndex].Cells["Promotion"].Value = Convert.ToBoolean(dr["ISPROMOTION"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["PrmWeight"].Value = Convert.ToString(dr["PROMWEIGHT"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colNoBags"].Value = Convert.ToString(dr["NOOFBG"]);

                        }
                        this.dgvItemDetail.Rows[RowIndex].Cells["colLoading"].Value = Convert.ToDecimal(dr["LOADQTY"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colINetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colITareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("#,##0.####");


                        this.dgvItemDetail.Rows[RowIndex].Cells["colINetWeightTons"].Value = Convert.ToDecimal(dr["NetWeighTon"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colIGrossWeightTons"].Value = Convert.ToDecimal(dr["GrossWeighTon"]).ToString("#,##0.####");
                        this.dgvItemDetail.Rows[RowIndex].Cells["colITareWeightTons"].Value = Convert.ToDecimal(dr["TareWeighTon"]).ToString("#,##0.####");

                        this.dgvItemDetail.Rows[RowIndex].Cells["colId_Col"].Value = Convert.ToString(dr["IID_Col"]);
                        RowIndex = RowIndex + 1;
                        LineSOBalQty += Convert.ToDecimal(dr["SOBalQty"]);
                    }
                    this.txtBalQty.Text = LineSOBalQty.ToString("#,##0.#####");
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        private void PopulateDeliveryBulkerSeals()
        {
            try
            {
                this.lstBulkerSerials.Clear();
                DataTable dtDetail = objDeliveryController.GetDeliveryBulkerSealsData(this.txtDocNo.Text);
                if (dtDetail != null && dtDetail.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtDetail.Rows)
                    {
                        lstBulkerSerials.Add(Convert.ToString(dr["BulkerSeal"]));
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
                    SendRequest("DeliveryNotes", "POST", body);                    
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
                        odln.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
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

        private string PrepareRequestBody()
        {
            try
            {
                string body = "";
                Decimal.TryParse(this.txtGrossWeightKG.Text, out GrossWeight);
                Decimal.TryParse(this.txtTareWeightKG.Text, out TareWeight);
                Decimal.TryParse(this.txtNetWeightKG.Text, out NetWeight);
                string PackerId = Convert.ToInt16(this.cmbPackerNo.SelectedValue) == -1 ? "" : Convert.ToString(this.cmbPackerNo.SelectedValue);
                string TransCode = Convert.ToString(this.cmbTranCode.SelectedValue);
                string itemdetail = "";
                foreach (DataGridViewRow dr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dr.Cells["colIReceivedQty"].Value), out PostedWeight);
                    if (!string.IsNullOrEmpty(Convert.ToString(dr.Cells["colIItemCode"].Value)) && this.PostedWeight > 0)
                    {
                        itemdetail = itemdetail + "{\"ItemCode\":\"" + Convert.ToString(dr.Cells["colIItemCode"].Value) + "\",\"WarehouseCode\":\"" + Convert.ToString(dr.Cells["colIWhsCode"].Value) + "\",\"Quantity\":\"" + PostedWeight + "\"," +
                "\"BaseEntry\":\"" + Convert.ToInt32(dr.Cells["colISODocEntry"].Value) + "\",\"BaseLine\":\"" + Convert.ToInt32(dr.Cells["colILineNum"].Value) + "\",\"BaseType\":\"17\"," +
                "\"U_Packer\":\"" + PackerId + "\",\"U_Trnstyp\":\"" + Convert.ToString(this.cmbBarge.Text) + "\",\"U_Trnsprtr\":\"" + TransCode + "\"," +
                 "\"U_WeghRef\":\"" + this.txtDocNo.Text + "\",\"U_VehcleNo\":\"" + this.txtVehicleNo.Text + "\"," +
                 "\"U_Driver\":\"" + this.txtDriverName.Text + "\",\"U_Dcnic\":\"" + Convert.ToString(this.cmbDriverCNIC.Text) + "\"," +
                 "\"U_FrstWght\":\"" + Convert.ToDouble(TareWeight) + "\",\"U_ScndWght\":\"" + Convert.ToDouble(GrossWeight) + "\"},";
                    }
                }
                string disdate = this.dtpVehicleLoadDate.Value.Date.Year.ToString() + this.dtpVehicleLoadDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleLoadDate.Value.Date.Day.ToString().PadLeft(2, '0');
                body = "{\"Series\":\"101\",\"CardCode\":\"" + this.txtCardCode.Text + "\",\"DocDate\":\"" + disdate + "\"," +
                              "\"DocumentLines\": [";

                itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
                body = body + itemdetail;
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
                string address = "https://" + UserAuthorization.IP + ":50000/b1s/v1/" + url;
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(address);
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
                    else if (!string.IsNullOrEmpty(result) && (url == "DeliveryNotes") && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        this.txtSAPNo.Text = SAPDocNum;
                        objDeliveryController.UpdateDeliveryPostStatus(this.txtDocNo.Text, "OK-" + SAPDocNum,"0");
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
                if (url == "DeliveryNotes")
                {
                    objDeliveryController.UpdateDeliveryPostStatus(this.txtDocNo.Text, result,"0");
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
                    strMessage = strMessage + Convert.ToString(Counter) + ". Customer can't be blank. \n";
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
                decimal.TryParse(this.txtTareWeightTons.Text, out TareWeight);
                if (TareWeight <= 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.TareWeightMsg + ". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtGrossWeightTons.Text, out GrossWeight);
                if (GrossWeight < 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.GrossWeightMsg + ". \n";
                    Counter++;
                }
                decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);
                if (LoadQty <= 0)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Load Qty should be gretaer than zero. \n";
                    Counter++;
                }

                decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);
                decimal.TryParse(this.txtBalQty.Text, out this.TotalSOBalance);
                if (this.LoadQty > this.TotalSOBalance)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Quantity("+LoadQty.ToString("#,##0.###")+") cannot be gretaer than Balance quantity("+ TotalSOBalance.ToString("#,##0.###") + "). \n";
                    Counter++;
                }
                this.TotalLineDisQty = 0;
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                    this.TotalLineDisQty += PostedWeight;                    
                }
                if (this.LoadQty != this.TotalLineDisQty)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Quantity(" + LoadQty.ToString("#,##0.###") + ") should be equal to Tolal Detail Dispatch Quantity(" + TotalLineDisQty.ToString("#,##0.###") + "). \n";
                    Counter++;
                }
                decimal.TryParse(this.txtSODifference.Text, out this.SODifference);
                if (this.SODifference != 0)
                {
                    this.Tolerance = objGeneralController.GetTolerance(this.txtItemGroup.Text);
                    if (this.Tolerance >= 0)
                    {

                        if (Math.Abs(this.SODifference)  > (this.LoadQty * (this.Tolerance/100)))
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + ". SO Difference " + (this.SODifference) + " Tons is greater than allowed Tolrerance " + (this.LoadQty * (this.Tolerance / 100)) + ". \n";
                            Counter++;
                        }
                    }

                }
                decimal.TryParse(this.txtNetWeightTons.Text, out this.NetWeight);
                if (this.txtItemName.Text.Trim().ToLower().Contains("bag") && this.GrossWeight > 0 && this.LoadQty != this.NetWeight-this.SODifference)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Load Quantity("+this.LoadQty.ToString("#,##0.###")+") should be equal to Net Weight("+this.NetWeight.ToString("#,##0.###")+ ") and So Difference(" + this.SODifference.ToString("#,##0.###") + "). \n";
                    Counter++;
                }
                //if (this.txtItemName.Text.Trim().ToLower().Contains("bulk") && (lstBulkerSerials == null || lstBulkerSerials.Count == 0) && this.GrossWeight > 0)
                //{
                //    strMessage = strMessage + Convert.ToString(Counter) + ". Please enter Bulker Seals. \n";
                //    Counter++;
                //}


                List<bool> lisBool = new List<bool>();
                foreach (DataGridViewRow r in dgvItemDetail.Rows)
                {
                    if (r.IsNewRow) continue;
                    bool isChecked = false;
                    var cell = r.Cells["Promotion"]?.Value;
                    if (cell != null && cell != DBNull.Value) isChecked = Convert.ToBoolean(cell);
                    if (isChecked)
                    {
                        lisBool.Add(isChecked);
                    }
                }
                if (lisBool.Count > 1)
                {
                    strMessage = "You can not select Two Items For Promotion..";
                    Counter++;
                }

                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colISoBalQty"].Value), out LineSOBalQty);
                    if (PostedWeight > LineSOBalQty)
                    {
                        strMessage = strMessage + Convert.ToString(Counter) + ". For SO "+ Convert.ToString(dgvr.Cells["colISoNo"].Value) + " Dispatch Qty "+ PostedWeight.ToString("#,##0.####")+" is greater than SO Balance "+ LineSOBalQty.ToString("#,##0.####") + " . \n";
                        Counter++;
                        break;
                    }
                }
                foreach (DataGridViewRow dgvr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dgvr.Cells["colIReceivedQty"].Value), out PostedWeight);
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
                if (this.GrossWeight > 0 && this.TareWeight > 0 && this.cmbStatus.Text != "Canceled")
                {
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
                        strMessage = strMessage + Convert.ToString(Counter) + ". Please check Delivered Quantity in Detail. \n";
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
        #endregion End Code for Helper Methods
        public frmDelivery()
        {
            try
            {
                InitializeComponent();
                open = new OpenFileDialog();
                //open.Filter = "[PNG]|*.png";
                open.Title = "Open for Driver ID Picture";
                //open.InitialDirectory = @"C:\";
                open.InitialDirectory = @"N:\Driver ID Card";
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
                        //string data = PortData.Substring(index + 4, 6);
                        string data = PortData.Substring(index + 3, 6).Trim();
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
        private void Delivery_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
                path = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";

                DataTable dtPackers = objGeneralController.GetPackerDetail();
                this.cmbPackerNo.DataSource = dtPackers;
                this.cmbPackerNo.DisplayMember = "Name";
                this.cmbPackerNo.ValueMember = "ID";
                this.cmbPackerNo.SelectedIndex = -1;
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

                DataTable dtDestinationDetail = objGeneralController.GetDestinationDetail();
                this.cmbDriverCNIC.DataSource = dtDestinationDetail;
                this.cmbDriverCNIC.DisplayMember = "Name";
                this.cmbDriverCNIC.ValueMember = "ID";
                this.cmbDriverCNIC.SelectedIndex = -1;

                this.cmbSearchBy.SelectedIndex = 4;
                this.cmbOperator.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 4;
                this.cmbPrintType.SelectedIndex = 0;            
                this.rdbScale1.Checked = true;
                this.dtpDateFrom.Value = DateTime.Today;
                this.dtpDateTo.Value = DateTime.Today;
                dtShift = objGeneralController.GeAlltShifts();
                PopulateDeliveryGrid();
                this.dgvItemDetail.Rows.Add();
                this.mode = "New";
                Set2ndDateFormat();
                this.btnDelete.Visible = false;//UserAuthorization.SuperUser == "Y";
               

                this.AuthType = objAController.GetAuthenticationType("Delivery");
                List<string> lstLayout = objGeneralController.GetLayoutNames("ODLN");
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
                this.WindowState = FormWindowState.Maximized;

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
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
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
                    
                    decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                    
                    //else
                    //{
                        this.txtGrossWeightKG.Text = this.txtWeight.Text;
                    //}
                    this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                    this.cmbStatus.Text = "Completed";
                    Set2ndDateFormat();
                    this.dtpVehicleLoadDate.Value = DateTime.Today;
                    this.dtpVehicleLoadTime.Value = DateTime.Now;
                }
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight); 
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);


               // this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");

                //Promotion weight comment By waleed For Line Level
             //   if (!string.IsNullOrEmpty(this.txtPromWe.Text) && checkBox1.Checked == true)
             //   {
                    //decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                    //decimal pText = Convert.ToDecimal(this.txtPromWe.Text) * 1000;
                  
                    //this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight - pText).ToString("###0.##");
                    //this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight-pText) / factor).ToString("###0.##");
              // }
                //else
               // {
                    this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                    this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");

                //}

               // DistributeQuantity();
                               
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
                //Change by Waleed for Testing
                //this.txtDocNo.Text = objDeliveryController.InsertDeliveryData(PopulateObject());
                if (ValidateData())
                {
                    decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                    if (string.IsNullOrEmpty(this.txtDocNo.Text))
                    {
                        this.PrevTareWeight = objDeliveryController.GetFirstWeightOfPrevoiuseDocument();
                        if (this.TareWeight == this.PrevTareWeight)
                        {
                            if (MessageBox.Show("Tare Weight is Equal to Previous Document Tare Weight.Do You Want to Continue?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                            {
                                return;
                            }
                        }
                    }
                    decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                    if (!string.IsNullOrEmpty(this.txtDocNo.Text) && this.GrossWeight > 0)
                    {

                        this.PrevGrossWeight = objDeliveryController.GetSecondWeightOfPrevoiuseDocument(this.txtDocNo.Text);
                        if (this.GrossWeight == this.PrevGrossWeight)
                        {
                            if (MessageBox.Show("Gross Weight is Equal to Previous Document Gross Weight.Do You Want to Continue?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                            {
                                return;
                            }
                        }
                    }
                    decimal.TryParse(Convert.ToString(this.txtTareWeightKG.Tag), out this.TareWeightTag);
                    decimal.TryParse(Convert.ToString(this.txtGrossWeightKG.Tag), out this.GrossWeightTag);
                    if (this.TareWeight != this.TareWeightTag)
                    {
                        this.dtpDocDate.Value = DateTime.Today;
                        this.dtpVehicleArrDate.Value = DateTime.Today;
                        this.dtpVehicleArrTime.Value = DateTime.Now;
                        this.dtpVehicleArrTime.Tag = GetShift(this.dtpVehicleArrTime.Value.ToString("HH:mm"));
                    }
                    
                    if (this.GrossWeight != this.GrossWeightTag)
                    {
                        this.dtpVehicleLoadDate.Value = DateTime.Today;
                        this.dtpVehicleLoadTime.Value = DateTime.Now;
                        this.dtpVehicleLoadTime.Tag = GetShift(this.dtpVehicleLoadTime.Value.ToString("HH:mm"));
                    }
                    this.txtDocNo.Text = objDeliveryController.InsertDeliveryData(PopulateObject());
                    try
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)) && (this.TareWeight != this.TareWeightTag || this.GrossWeight != this.GrossWeightTag))
                        {
                            objDeliveryController.UpdateReportFlag(this.txtDocNo.Text, "0");        
                        }
                        if (cmbPrintType.SelectedIndex == 1 || cmbPrintType.SelectedIndex == 2)
                        {
                            ReportDocument report = new ReportDocument();
                            report.Load(path + this.cmbLayout.Text + ".rpt");
                            report.Refresh();
                            ParameterFields fields = new ParameterFields();
                            ParameterFieldDefinitions fielDef = report.DataDefinition.ParameterFields;
                            ParameterDiscreteValue discVal1 = new ParameterDiscreteValue();
                            ParameterFieldDefinition fielLoc1;
                            ParameterValues paraVals1;
                            fielLoc1 = fielDef["DocNum"];
                            paraVals1 = new ParameterValues();
                            paraVals1 = fielLoc1.CurrentValues;
                            discVal1.Value = txtDocNo.Text;
                            paraVals1.Add(discVal1);
                            fielLoc1.ApplyCurrentValues(paraVals1);
                            SetReportDatabaseConnection(report);
                            if (cmbPrintType.SelectedIndex == 2)
                            {
                                if (this.GrossWeight == 0 || this.txtItemName.Text.Trim().ToLower().Contains("bulk"))
                                {
                                    report.PrintToPrinter(1, false, 1, 1);
                                }
                            }
                            else
                            {
                                string rptpath = @"C:\PrintLayouts\" + txtDocNo.Text + "_Dispatch.pdf";
                                report.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, rptpath);
                                System.Diagnostics.Process.Start(rptpath);
                            }
                            report.Close();
                            report.Dispose();
                            if (this.GrossWeight > 0)
                            {
                                report = new ReportDocument();
                                report.Load(path + "Delivery Note" + ".rpt");
                                report.Refresh();
                                fields = new ParameterFields();
                                fielDef = report.DataDefinition.ParameterFields;
                                discVal1 = new ParameterDiscreteValue();
                                fielLoc1 = fielDef["DocNum"];
                                paraVals1 = new ParameterValues();
                                paraVals1 = fielLoc1.CurrentValues;
                                discVal1.Value = txtDocNo.Text;
                                paraVals1.Add(discVal1);
                                fielLoc1.ApplyCurrentValues(paraVals1);
                                SetReportDatabaseConnection(report);
                                if (cmbPrintType.SelectedIndex == 2)
                                {
                                    for (int a = 1; a <= 2; a++)
                                    {
                                        report.PrintToPrinter(1, false, 1, 1);
                                    }
                                }
                                else
                                {
                                    string rptpath = @"C:\PrintLayouts\" + txtDocNo.Text + "_DeliveryNote.pdf";
                                    report.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, rptpath);
                                    System.Diagnostics.Process.Start(rptpath);
                                }
                                report.Close();
                                report.Dispose();
                            }
                        }
                        else
                        {
                            frmWBAReports objWBAReports = new frmWBAReports();
                            objWBAReports.reportName = WBAReportsName.DeliveryLayout;
                            objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                            objWBAReports.strLayoutName = this.cmbLayout.Text;
                            objWBAReports.Show();
                            if (this.GrossWeight > 0)
                            {
                                objWBAReports = new frmWBAReports();
                                objWBAReports.reportName = WBAReportsName.DeliveryNote;
                                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                                objWBAReports.strLayoutName = "Delivery Note";
                                objWBAReports.Show();

                            }
                        }

                        objDeliveryController.UpdateReportFlag(this.txtDocNo.Text, "1");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    ClearFields();
                    this.mode = "New";
                    LockFields();
                    PopulateDeliveryGrid();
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
                if (!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                    objDeliveryController.LockUnLockRecord(this.txtDocNo.Text, "");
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
                this.cmbSearchBy.SelectedIndex = 3;
                this.cmbOperator.SelectedIndex = 0;
                this.txtSearch.Text = "";
                PopulateDeliveryGrid();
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
                frmDeliveryList frmDeliveryList = new frmDeliveryList();
                frmDeliveryList.ShowDialog(this);
                if (frmDeliveryList.vDocNo != 0)
                {
                    if (!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                        objDeliveryController.LockUnLockRecord(this.txtDocNo.Text, "");
                    this.txtDocNo.Text = frmDeliveryList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    string message = objDeliveryController.LockUnLockRecord(this.txtDocNo.Text, "L");
                    PopulareRecordByDocNo(message);
                    this.btnAdd.Text = Resource.Update;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulareRecordByDocNo(string message)
        {
            try
            {                
                DataTable dt = objDeliveryController.GetDeliveryDATAByDocNo(this.txtDocNo.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                    rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                    rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);
                    this.txtCardCode.Text = Convert.ToString(dt.Rows[0]["CARDCODE"]);
                    this.txtCardName.Text = Convert.ToString(dt.Rows[0]["CARDNAME"]);
                    this.txtVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                    this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                    if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["DRIVERCNIC"])))
                        this.cmbDriverCNIC.SelectedIndex = -1;
                    else
                        this.cmbDriverCNIC.SelectedValue = Convert.ToString(dt.Rows[0]["DRIVERCNIC"]);

                    this.txtGrossWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                    this.txtGrossWeightKG.Tag = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                    this.txtGrossWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]) / factor).ToString("###0.##");
                    this.txtTareWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                    this.txtTareWeightKG.Tag = Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]).ToString("###0.##");
                    this.txtTareWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["TAREWEIGHT"]) / factor).ToString("###0.##");
                    this.txtNetWeightKG.Text = Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]).ToString("###0.##");
                    this.txtNetWeightTons.Text = (Convert.ToDecimal(dt.Rows[0]["NETWEIGHT"]) / factor).ToString("###0.##");
                    this.txtLoadQty.Text = Convert.ToDecimal(dt.Rows[0]["LOADQTY"]).ToString("###0.##");
                    this.txtBalQty.Text = Convert.ToDecimal(dt.Rows[0]["BALQTY"]).ToString("###0.##");
                    this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                    this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);
                    this.dtpVehicleArrTime.Tag = Convert.ToString(dt.Rows[0]["FSHIFT"]);

                    if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["ISPROMOTION"])))
                    {
                        checkBox1.Checked = Convert.ToBoolean(Convert.ToString(dt.Rows[0]["ISPROMOTION"]));
                        txtPromWe.Text = Convert.ToDecimal(dt.Rows[0]["PROMWEIGHT"]).ToString("###0.##");
                    }
                    else
                    {
                        checkBox1.Checked = false;
                        txtPromWe.Text = "0";
                    }

                    Set2ndDateFormat();
                    this.dtpVehicleLoadDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLELOADDATE"]);
                    this.dtpVehicleLoadTime.Text = Convert.ToString(dt.Rows[0]["VEHICLELOADTIME"]);
                    this.dtpVehicleLoadTime.Tag = Convert.ToString(dt.Rows[0]["SSHIFT"]);
                    this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("#######");
                    this.txtItemCode.Text = Convert.ToString(dt.Rows[0]["ITEMCODE"]);
                    this.txtItemName.Text = Convert.ToString(dt.Rows[0]["ITEMNAME"]);
                    this.txtItemGroup.Text = Convert.ToString(dt.Rows[0]["ITEMGROUP"]);
                    this.txtDriverDoc.Text = Convert.ToString(dt.Rows[0]["DRIVERDOC"]);
                    this.txtDriverDoc.Tag = Convert.ToString(dt.Rows[0]["DRIVERDOC"]);
                    if (Convert.ToInt32(dt.Rows[0]["PACKERID"]) == -1)
                        this.cmbPackerNo.SelectedIndex = -1;
                    else
                        this.cmbPackerNo.SelectedValue = Convert.ToInt32(dt.Rows[0]["PACKERID"]);
                    if (Convert.ToInt32(dt.Rows[0]["BARGEID"]) == -1)
                        this.cmbBarge.SelectedIndex = -1;
                    else
                        this.cmbBarge.SelectedValue = Convert.ToInt32(dt.Rows[0]["BARGEID"]);
                    if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["TRANSCODE"])))
                        this.cmbTranCode.SelectedIndex = -1;
                    else
                        this.cmbTranCode.SelectedValue = Convert.ToString(dt.Rows[0]["TRANSCODE"]);
                    if (Convert.ToInt32(dt.Rows[0]["SAPNO"]) > 0 || !string.IsNullOrEmpty(message))
                        this.mode = "Posted";
                    else
                    {                       
                        this.mode = "Save";
                    }
                    PopulateDeliveryBulkerSeals();
                    PopulateDeliveryItemDetailGrid();
                    CalculateSODiffrence();
                    SetDefaultLayout();
                    LockFields();
                    if (!string.IsNullOrEmpty(message))
                    {
                        this.btnAdd.Enabled = false;
                        lblLock.Text = message;
                    }
                    else
                        lblLock.Text = "";
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        private void Delivery_FormClosing(object sender, FormClosingEventArgs e)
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

        private void dgvDelivery_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    if (!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                      objDeliveryController.LockUnLockRecord(this.txtDocNo.Text,"");
                    this.txtDocNo.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.txtDocNo.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    string message = objDeliveryController.LockUnLockRecord(this.txtDocNo.Text, "L");
                    PopulareRecordByDocNo(message);
                    this.btnAdd.Text = Resource.Update;
                    /*
                    vdate = DateTime.MinValue;
                    DateTime.TryParseExact(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDocDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpDocDate.Value = vdate;
                    this.rdbScale1.Checked = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtCardCode.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.txtItemCode.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    this.txtItemName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colItemName"].Value);
                    this.txtItemGroup.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colItemGroup"].Value);
                    this.txtVehicleNo.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    if (string.IsNullOrEmpty(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverCNIC"].Value)))
                        this.cmbDriverCNIC.SelectedIndex = -1;
                    else
                        this.cmbDriverCNIC.SelectedValue = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverCNIC"].Value);

                    this.txtDriverDoc.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverDoc"].Value);
                    this.txtDriverDoc.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDriverDoc"].Value);
                    this.txtGrossWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightKG.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightKG"].Value);
                    this.txtGrossWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colGrossWeightTons"].Value);
                    this.txtTareWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightKG.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightKG"].Value);
                    this.txtTareWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTareWeightTons"].Value);
                    this.txtNetWeightKG.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colNetWeightKG"].Value);
                    this.txtNetWeightTons.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colNetWeightTons"].Value);
                    this.txtLoadQty.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colLoadQty"].Value);
                    this.txtDaySRNO.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colDaySerialNo"].Value);
                    DateTime.TryParseExact(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleArrDate.Value = vdate;
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    this.dtpVehicleArrTime.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colFSHIFT"].Value);
                    Set2ndDateFormat();
                    DateTime.TryParseExact(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleLoadDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleLoadDate.Value = vdate;
                    this.dtpVehicleLoadTime.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colVehicleLoadTime"].Value);
                    this.dtpVehicleLoadTime.Tag = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colSSHIFT"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    this.txtBalQty.Text = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colBalQty"].Value);
                    if (Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colPackerId"].Value) == -1)
                        this.cmbPackerNo.SelectedIndex = -1;
                    else
                        this.cmbPackerNo.SelectedValue = Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colPackerId"].Value);
                    if (Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colBargeId"].Value) == -1)
                        this.cmbBarge.SelectedIndex = -1;
                    else
                        this.cmbBarge.SelectedValue = Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colBargeId"].Value);
                    if (string.IsNullOrEmpty(Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTransCode"].Value)))
                        this.cmbTranCode.SelectedIndex = -1;
                    else
                        this.cmbTranCode.SelectedValue = Convert.ToString(this.dgvDelivery.Rows[e.RowIndex].Cells["colTransCode"].Value);

                    this.btnAdd.Text = Resource.Update;
                    if (Convert.ToInt32(this.dgvDelivery.Rows[e.RowIndex].Cells["colSAPNo"].Value) > 0)
                        this.mode = "Posted";
                    else
                        this.mode = "Save";
                    PopulateDeliveryBulkerSeals();
                    PopulateDeliveryItemDetailGrid();
                    CalculateSODiffrence();
                    SetDefaultLayout();
                    LockFields();   
                    */
                }
            }
            catch (Exception ex)
            {
                btnAdd.Enabled = false;
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTareWeightKG_Leave(object sender, EventArgs e)
        {
            try
            {
                if (btnPrint.Enabled == true)
                {
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
                }
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtTareWeightTons.Text = (this.TareWeight / this.factor).ToString("###0.##");
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                //DistributeQuantity();                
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
                if (btnPrint.Enabled == true)
                {
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
                }
                
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                //if (!string.IsNullOrEmpty(this.txtPromWe.Text) && checkBox1.Checked == true)
                //{
                //    decimal pText = Convert.ToDecimal(this.txtPromWe.Text) * 1000;
                //    this.GrossWeight = this.GrossWeight - pText;
                //}


                decimal prmWeight = 0m;
                string selectedPromotionItemCode = "";
                int index = 0;
                // loop through grid rows
                foreach (DataGridViewRow row in dgvItemDetail.Rows)
                {
                    if (row.IsNewRow) continue;

                    var chkCell = row.Cells["Promotion"] as DataGridViewCheckBoxCell;

                    bool isChecked = chkCell != null && chkCell.Value != null && Convert.ToBoolean(chkCell.Value);

                    if (isChecked) // only one will be checked
                    {
                        index++;
                        selectedPromotionItemCode = row.Cells["colIItemCode"].Value.ToString();
                        var cellVal = row.Cells["PrmWeight"].Value;
                        if (cellVal != null)
                        {
                            decimal.TryParse(cellVal.ToString(), out prmWeight);
                        }
                        break; 
                    }
                }

                
                decimal pText = prmWeight * 1000;
                //if (pText > 0 && !string.IsNullOrEmpty(txtGrossWeightKG.Text))
                //{
                //    this.GrossWeight = this.GrossWeight - pText;
                //}

                this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                if (this.GrossWeight > 0)
                {
                    Set2ndDateFormat();
                    this.dtpVehicleLoadDate.Value = DateTime.Today;
                    this.dtpVehicleLoadTime.Value = DateTime.Now;
                }



                string oNetWeight = txtNetWeightTons.Text;
                string oQty = txtGrossWeightTons.Text;
                string Region = cmbDriverCNIC.Text; 
                string CardCode = txtCardCode.Text;
                string dt = dtpDocDate.Text;
                DateTime date = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture);

               // DataTable dtRG = objDeliveryController.Promotion(selectedPromotionItemCode, oNetWeight, Region, CardCode, date.ToString("yyyy-MM-dd"));

                if(prmWeight > 0)

                {

                    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                    this.txtNetWeightKG.Text = (this.NetWeight - prmWeight * 1000).ToString("###0.##");
                    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                    this.txtNetWeightTons.Text = ((this.NetWeight) / factor).ToString("###0.##");
                }
                //if(dtRG.Rows.Count > 0)
                //{

                //    DataRow rg = dtRG.Rows[0];


                //    decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);

                    
                //    if (rg.Table.Columns.Contains("AllowedQty"))
                //        decimal.TryParse(Convert.ToString(rg["AllowedQty"]), out pText);
                //    if (pText > 0 && !string.IsNullOrEmpty(oNetWeight))
                //    {
                //        dgvItemDetail.Rows[index].Cells["PrmWeight"].Value = pText;
                //        this.txtNetWeightKG.Text = (this.NetWeight - pText * 1000).ToString("###0.##");
                //        decimal.TryParse(this.txtNetWeightKG.Text, out this.NetWeight);
                //        this.txtNetWeightTons.Text = ((this.NetWeight) / factor).ToString("###0.##");
                //    }
                //    else
                //    {
                //        dgvItemDetail.Rows[index].Cells["PrmWeight"].Value = 0m;
                //    }
                //}
                // DistributeQuantity();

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

        private void btnRefereshGrid_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateDeliveryGrid();
                if(!string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                {
                    string message = objDeliveryController.LockUnLockRecord(this.txtDocNo.Text, "L");
                    PopulareRecordByDocNo(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dgvItemDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{

            //    if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colbtnGetweight"].ColumnIndex)
            //    {
            //        if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value)))
            //        {
            //            if (rdbScale1.Checked == true)
            //            {
            //                this.txtWeight.Text = txtWeight1.Text;
            //            }
            //            else
            //            {
            //                this.txtWeight.Text = txtWeight2.Text;
            //            }
            //            string getLoadWeight = txtLoadQty.Text;

            //            if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
            //            {
                            


            //                this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value = this.txtWeight.Text;
            //                decimal.TryParse(this.txtWeight.Text, out this.TareWeight);



            //                this.dgvItemDetail.Rows[e.RowIndex].Cells["colLoading"].Value = this.txtLoadQty.Text;


            //                this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightTons"].Value = (this.TareWeight / this.factor).ToString("###0.##");


            //                this.dtpVehicleArrDate.Value = DateTime.Today;
            //                this.dtpVehicleArrTime.Value = DateTime.Now;
            //            }
            //            else
            //            {
                           





            //                decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);

            //                //else
            //                //{
            //                this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value = this.txtWeight.Text;
            //                //}
            //                this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value = (this.GrossWeight / this.factor).ToString("###0.##");
            //                this.cmbStatus.Text = "Completed";
            //                Set2ndDateFormat();
            //                this.dtpVehicleLoadDate.Value = DateTime.Today;
            //                this.dtpVehicleLoadTime.Value = DateTime.Now;



            //            }






            //            string ee = Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value);
            //            decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value), out this.GrossWeight);
            //            decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value), out this.TareWeight);
            //            this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightKG"].Value = (this.GrossWeight - this.TareWeight).ToString("###0.##");
            //            this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightTons"].Value = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
            //        }
            //        else
            //        {
            //            MessageBox.Show("First fill PO detail", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        }

            //    }


            //}
            //catch (Exception ex)
            //{
            //}
        }

        private void dgvItemDetail_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            try {
                //if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"].ColumnIndex && (this.mode == "New" || this.mode == "Save"))
                //{
                //    dgvItemDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
                //    string  getVal = Convert.ToString(dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"].Value);
                //    if (!string.IsNullOrEmpty(getVal))
                //    {

                //        string getNetweight = txtNetWeightKG.Text.ToString();
                //        double totalweight = Convert.ToDouble(getNetweight) - Convert.ToDouble(getVal);
                //        txtNetWeightKG.Text = totalweight.ToString();
                //    }





                //}
            }
            catch(Exception ex) { }
        }

        private void checkBox1_Click(object sender, EventArgs e)
        {
            try
            {
                bool isCheck = checkBox1.Checked;
                if(isCheck == true)
                {
                    txtPromWe.ReadOnly = false;
                }
                else
                {
                    txtPromWe.ReadOnly = true;
                }
            }
            catch(Exception ex)
            {

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvItemDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
          //      if (e.RowIndex >= 0 && dgvItemDetail.Columns[e.ColumnIndex].Name == "Promotion")
          //      {
          //          bool isChecked = Convert.ToBoolean(
          //    dgvItemDetail.Rows[e.RowIndex].Cells["Promotion"].EditedFormattedValue ?? false
          //);

          //          var targetCell = dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"];
          //          targetCell.ReadOnly = !isChecked;
          //          if (!isChecked) targetCell.Value = null;
          //          else
          //          {
          //              string colIItemCode = dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value?.ToString();
          //              // string oQty = dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value?.ToString();
          //              string oQty = txtTareWeightTons.Text;
          //              string Region = cmbDriverCNIC.Text;
          //              string CardCode = txtCardCode.Text;
          //              string dt = dtpDocDate.Text;
          //              DateTime date = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture);

          //              DataTable dtRG = objDeliveryController.Promotion(colIItemCode, oQty, Region, CardCode, date.ToString("yyyy-MM-dd"));


          //              // Check if DataTable has rows and the AllowQty column exists
          //              if (dtRG != null && dtRG.Rows.Count > 0 && dtRG.Columns.Contains("AllowQty"))
          //              {

          //                  object allowQtyValue = dtRG.Rows[0]["AllowQty"];


          //                  if (allowQtyValue != null && allowQtyValue != DBNull.Value)
          //                  {
                                 
          //                      dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"].Value = allowQtyValue;
          //                  }
          //              }
          //          }

          //          dgvItemDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
          //      }
            }
            catch (Exception ex)
            {

            }
        }

        private bool ValidateLine()
        {
            bool Value = true;
            try 
            {
                List<bool> lisBool = new List<bool>();
                foreach (DataGridViewRow r in dgvItemDetail.Rows)
                {
                    if (r.IsNewRow) continue;
                    bool isChecked = false;
                    var cell = r.Cells["Promotion"]?.Value;
                    if (cell != null && cell != DBNull.Value) isChecked = Convert.ToBoolean(cell);
                    if (isChecked)
                    {
                        lisBool.Add(isChecked);
                    }
                }
                if(lisBool.Count > 1)
                {
                    return false;
                }

                return Value;
            }
            catch(Exception ex)
            {
                return Value;
            }
        }

        private void dgvItemDetail_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {


                decimal Qty = 0;
                if (e.RowIndex >= 0 && dgvItemDetail.Columns[e.ColumnIndex].Name == "colIReceivedQty")
                {
                    int index = 0;
                    foreach (DataGridViewRow r in dgvItemDetail.Rows)
                    {
                        string cell = Convert.ToString(dgvItemDetail.Rows[index].Cells["colIReceivedQty"].Value);

                        Qty = Convert.ToDecimal(cell) + Qty;
                        index++;
                    }
                    txtLoadQty.Text = Qty.ToString();
                }


                //if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["Promotion"].ColumnIndex && (this.mode == "New" || this.mode == "Save"))
                //{
                //    dgvItemDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
                //    if (ValidateLine() == false)
                //    {
                //        MessageBox.Show("You can not select multiple Items...");
                //        dgvItemDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
                //        bool a = Convert.ToBoolean(dgvItemDetail.Rows[e.RowIndex].Cells["Promotion"].Value);

                //        dgvItemDetail.Rows[e.RowIndex].Cells["Promotion"].Value = false;
                //        return;
                //    }


                //    bool isChecked = Convert.ToBoolean(dgvItemDetail.Rows[e.RowIndex].Cells["Promotion"].Value);
                //    //string isChecked = (string)((DataGridViewCheckBoxCell)dgvItemDetail.Rows[e.RowIndex].Cells["Promotion"]).EditedFormattedValue;
                //    if (isChecked == true)
                //    {
                //        string colIItemCode = dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value?.ToString();
                //        // string oQty = dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value?.ToString();
                //        string dt = dtpDocDate.Text;
                //        DateTime date = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                //        string oQty = txtTareWeightTons.Text;
                //        string Region = cmbDriverCNIC.Text;
                //        string CardCode = txtCardCode.Text;
                //        DataTable dtRG = objDeliveryController.Promotion(colIItemCode, oQty, Region, CardCode, date.ToString("yyyy-MM-dd"));

                        


                //        // Check if DataTable has rows and the AllowQty column exists
                //        if (dtRG != null && dtRG.Rows.Count > 0 && dtRG.Columns.Contains("AllowedQty"))
                //        {
                //            // Get the AllowQty value from the first row
                //            object allowQtyValue = dtRG.Rows[0]["AllowedQty"];

                //            // Set the value to PrmWeight field (assuming it's a TextBox or similar control)
                //            if (allowQtyValue != null && allowQtyValue != DBNull.Value)
                //            {
                //                dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"].Value = allowQtyValue;

                //                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                //                if (!string.IsNullOrEmpty(allowQtyValue.ToString()))
                //                {
                //                    decimal pText = Convert.ToDecimal(allowQtyValue) * 1000;
                //                    this.GrossWeight = this.GrossWeight - pText;

                //                }
                //                this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                //                decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                //                this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                //                this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                //                if (this.GrossWeight > 0)
                //                {
                //                    Set2ndDateFormat();
                //                    this.dtpVehicleLoadDate.Value = DateTime.Today;
                //                    this.dtpVehicleLoadTime.Value = DateTime.Now;
                //                }
                //                //DistributeQuantity();

                //            }
                //        }

                //        dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"].ReadOnly = false;
                //    }
                //    else
                //    {
                //        dgvItemDetail.Rows[e.RowIndex].Cells["PrmWeight"].ReadOnly = true;

                //        decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);

                //        this.txtGrossWeightTons.Text = (this.GrossWeight / this.factor).ToString("###0.##");
                //        decimal.TryParse(this.txtTareWeightKG.Text, out this.TareWeight);
                //        this.txtNetWeightKG.Text = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                //        this.txtNetWeightTons.Text = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                //        if (this.GrossWeight > 0)
                //        {
                //            Set2ndDateFormat();
                //            this.dtpVehicleLoadDate.Value = DateTime.Today;
                //            this.dtpVehicleLoadTime.Value = DateTime.Now;
                //        }

                //    }

                //}
            }
            catch(Exception ex)
            {

            }
        }

        private void dgvItemDetail_CellErrorTextNeeded(object sender, DataGridViewCellErrorTextNeededEventArgs e)
        {

        }

        private void dgvItemDetail_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {

                if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colbtnGetweight"].ColumnIndex)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value)))
                    {
                        if (rdbScale1.Checked == true)
                        {
                            this.txtWeight.Text = txtWeight1.Text;
                        }
                        else
                        {
                            this.txtWeight.Text = txtWeight2.Text;
                        }
                        string getLoadWeight = txtLoadQty.Text;

                        if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                        {
                            //this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value = this.txtWeight.Text;
                            //decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                            //this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value = (this.GrossWeight / this.factor).ToString("###0.##");



                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value = this.txtWeight.Text;
                            decimal.TryParse(this.txtWeight.Text, out this.TareWeight);



                           // this.dgvItemDetail.Rows[e.RowIndex].Cells["colLoading"].Value = this.txtLoadQty.Text;


                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightTons"].Value = (this.TareWeight / this.factor).ToString("###0.##");


                            this.dtpVehicleArrDate.Value = DateTime.Today;
                            this.dtpVehicleArrTime.Value = DateTime.Now;
                        }
                        else
                        {
                            //this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value = this.txtWeight.Text;
                            //decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                            //this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightTons"].Value = (this.TareWeight / this.factor).ToString("###0.##");
                            //this.cmbStatus.Text = "Completed";
                            // this.dtpVehicleDisDate.Value = DateTime.Today;
                            //  this.dtpVehicleDisTime.Value = DateTime.Now;





                            decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);

                            //else
                            //{
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value = this.txtWeight.Text;
                            //}
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value = (this.GrossWeight / this.factor).ToString("###0.##");
                            this.cmbStatus.Text = "Completed";
                            Set2ndDateFormat();
                            this.dtpVehicleLoadDate.Value = DateTime.Today;
                            this.dtpVehicleLoadTime.Value = DateTime.Now;



                        }






                        string ee = Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value);
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value), out this.GrossWeight);
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value), out this.TareWeight);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightKG"].Value = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightTons"].Value = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                    }
                    else
                    {
                        MessageBox.Show("First fill PO detail", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // this.dgvItemDetail.CurrentCell = this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPOList"];
                    }

                }


            }
            catch (Exception ex)
            {
            }
        }

        private void dgvItemDetail_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvItemDetail.IsCurrentCellDirty &&
        dgvItemDetail.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvItemDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvItemDetail_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

            if (e.RowIndex < 0) return;
            if (dgvItemDetail.Columns[e.ColumnIndex].Name != "Promotion") return;

            bool newValue = false;
            bool.TryParse(Convert.ToString(e.FormattedValue), out newValue);

            if (newValue && !ValidateLine())
            {
                MessageBox.Show("You can not select multiple Items...");
                e.Cancel = true; // cancels the edit; stays unchecked
            }
        }

        private void btnProm_Click(object sender, EventArgs e)
        {
            try 
            {
                string Regions = cmbDriverCNIC.Text;
                string Customer = txtCardCode.Text;
                int ItemList = dgvItemDetail.RowCount;
                if (!string.IsNullOrEmpty(Regions) && !string.IsNullOrEmpty(Customer) && ItemList > 0)
                {
                   
                    var itemDict = new Dictionary<string, PromotionItem>();
                    int sr = 1;

                    foreach (DataGridViewRow row in dgvItemDetail.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string itemCode = Convert.ToString(row.Cells["colIItemCode"].Value);
                        string itemName = Convert.ToString(row.Cells["colIItemName"].Value);
                        decimal qty = 0;
                        decimal.TryParse(Convert.ToString(row.Cells["colIReceivedQty"].Value), out qty);

                        if (!string.IsNullOrEmpty(itemCode))
                        {
                            if (!itemDict.ContainsKey(itemCode))
                            {
                                itemDict[itemCode] = new PromotionItem
                                {
                                    SrNo = sr++,
                                    ItemCode = itemCode,
                                    ItemName = itemName,
                                    Qty = qty
                                };
                            }
                            else
                            {
                                // Consolidate qty
                                itemDict[itemCode].Qty += qty;
                            }
                        }
                    }

                    // Open form and pass data
                    frmPromotionSelection frmPrmLis = new frmPromotionSelection(itemDict.Values.ToList());
                    frmPrmLis.ShowDialog(this);
                    string selectedPromotionItemCode = null;
                    string selectItemName = null;



                    if (!string.IsNullOrEmpty(frmPrmLis.SelectedItemCode))
                    {
                        selectedPromotionItemCode = frmPrmLis.SelectedItemCode;
                        selectItemName = frmPrmLis.ItemName;
                        string oQty = txtTareWeightTons.Text;
                        string Region = cmbDriverCNIC.Text; 
                        string CardCode = txtCardCode.Text; 
                        string dt = dtpDocDate.Text;
                        DateTime date = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                        DataTable dtRG = objDeliveryController.Promotion(selectedPromotionItemCode, frmPrmLis.Quantity, Region, CardCode, date.ToString("yyyy-MM-dd"));

                        

                        if (dtRG != null && dtRG.Rows.Count > 0)
                        {
                            // take top-1 result from dtRG
                            DataRow rg = dtRG.Rows[0];

                            decimal prmWeight = 0m;
                            decimal allowedQty = 0m;

                            // safe conversions
                            if (rg.Table.Columns.Contains("PrmWeight")) 
                                decimal.TryParse(Convert.ToString(rg["PrmWeight"]), out prmWeight);
                            if (rg.Table.Columns.Contains("AllowedQty"))
                                decimal.TryParse(Convert.ToString(rg["AllowedQty"]), out allowedQty);

                            bool firstMatchedRowSet = false;

                            foreach (DataGridViewRow r in dgvItemDetail.Rows)

                            {

                                if (r.IsNewRow) continue;

                                string itemCodeInRow = Convert.ToString(r.Cells["colIItemCode"]?.Value);


                                var promoCell = r.Cells["Promotion"] as DataGridViewCheckBoxCell;

                                if (promoCell != null) promoCell.Value = false;

                                r.Cells["PrmWeight"].Value = 0m;
                                r.Cells["colNoBags"].Value = 0m;


                            }

                            foreach (DataGridViewRow r in dgvItemDetail.Rows)

                            {

                                if (r.IsNewRow) continue;

                                string itemCodeInRow = Convert.ToString(r.Cells["colIItemCode"]?.Value);
                                if (string.Equals(itemCodeInRow, selectedPromotionItemCode, StringComparison.OrdinalIgnoreCase))
                                {
                                    // match found; set only the first one as checked + values, others unchecked + cleared
                                    var promoCell = r.Cells["Promotion"] as DataGridViewCheckBoxCell;
                                    if (!firstMatchedRowSet)
                                    {
                                        if (promoCell != null) promoCell.Value = true;

                                        
                                        r.Cells["PrmWeight"].Value = allowedQty;
                                        if (selectItemName.Contains("Bag"))
                                        {
                                            r.Cells["colNoBags"].Value = allowedQty * 1000 / 50;
                                        }
                                        

                                        firstMatchedRowSet = true;
                                    }
                                    else
                                    {
                                        if (promoCell != null) promoCell.Value = false;

                                        // clear/zero for non-top rows
                                        r.Cells["PrmWeight"].Value = 0m;
                                        r.Cells["colNoBags"].Value = 0m;
                                        //r.Cells["AllowedQty"].Value = 0m;
                                    }
                                }
                            }

                            
                        }
                        else
                        {
                            foreach (DataGridViewRow r in dgvItemDetail.Rows)
                            {
                                if (r.IsNewRow) continue;

                                string itemCodeInRow = Convert.ToString(r.Cells["colIItemCode"]?.Value);
                               // if (string.Equals(itemCodeInRow, selectedPromotionItemCode, StringComparison.OrdinalIgnoreCase))
                               // {
                                    var promoCell = r.Cells["Promotion"] as DataGridViewCheckBoxCell;
                                    if (promoCell != null) promoCell.Value = false;

                                    r.Cells["PrmWeight"].Value = 0m;
                                    r.Cells["colNoBags"].Value = 0m;
                                  
                                //}
                            }

                            MessageBox.Show("No promotion data found for the selected item.", "Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }


                    }

                }
                else
                {
                    MessageBox.Show("Please select a Region, enter a Customer, and add at least one Item before proceeding.",
                                    "Missing Information",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
            catch(Exception ex)
            {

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
                objWBAReports.strLayoutName = this.cmbLayout.Text;
                objWBAReports.Show();
                decimal.TryParse(this.txtGrossWeightKG.Text, out this.GrossWeight);
                if (this.GrossWeight > 0)
                {
                    objWBAReports = new frmWBAReports();
                    objWBAReports.reportName = WBAReportsName.DeliveryNote;
                    objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                    objWBAReports.strLayoutName = "Delivery Note";
                    objWBAReports.Show();
                }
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
                PopulateDeliveryGrid();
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
                ReportDocument report = new ReportDocument();
                report.Load(path + this.cmbLayout.Text + ".rpt");
                report.Refresh();
                ParameterFields fields = new ParameterFields();
                ParameterFieldDefinitions fielDef = report.DataDefinition.ParameterFields;
                ParameterDiscreteValue discVal1 = new ParameterDiscreteValue();
                ParameterFieldDefinition fielLoc1;
                ParameterValues paraVals1;
                fielLoc1 = fielDef["DocNum"];
                paraVals1 = new ParameterValues();
                paraVals1 = fielLoc1.CurrentValues;
                discVal1.Value = txtDocNo.Text;
                paraVals1.Add(discVal1);
                fielLoc1.ApplyCurrentValues(paraVals1);
                SetReportDatabaseConnection(report);
                report.PrintToPrinter(1, false, 1, 1);
                report.Close();
                report.Dispose();
                if (this.GrossWeight > 0)
                {
                    report = new ReportDocument();
                    report.Load(path + "Delivery Note" + ".rpt");
                    report.Refresh();
                    fields = new ParameterFields();
                    fielDef = report.DataDefinition.ParameterFields;
                    discVal1 = new ParameterDiscreteValue();
                    fielLoc1 = fielDef["DocNum"];
                    paraVals1 = new ParameterValues();
                    paraVals1 = fielLoc1.CurrentValues;
                    discVal1.Value = txtDocNo.Text;
                    paraVals1.Add(discVal1);
                    fielLoc1.ApplyCurrentValues(paraVals1);
                    SetReportDatabaseConnection(report);
                    report.PrintToPrinter(1, false, 1, 1);
                    report.Close();
                    report.Dispose();
                }
                /*
                ReportDocument report = new ReportDocument();
                report.Load(path + this.cmbLayout.Text + ".rpt");
                report.Refresh();
                ParameterFields fields = new ParameterFields();
                ParameterFieldDefinitions fielDef = report.DataDefinition.ParameterFields;
                ParameterDiscreteValue discVal1 = new ParameterDiscreteValue();
                ParameterFieldDefinition fielLoc1;
                ParameterValues paraVals1;
                fielLoc1 = fielDef["DocNum"];
                paraVals1 = new ParameterValues();
                paraVals1 = fielLoc1.CurrentValues;
                discVal1.Value = Convert.ToInt32(txtDocNo.Text);
                paraVals1.Add(discVal1);
                fielLoc1.ApplyCurrentValues(paraVals1);
                SetReportDatabaseConnection(report);
                report.PrintToPrinter(1, false, 1, 1);
                report.Close();
                report.Dispose();
                */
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

        private void btnItemSOList_Click(object sender, EventArgs e)
        {
            try
            {
                frmDeliveryItemList frmBPList = new frmDeliveryItemList(this.txtCardCode.Text);
                frmBPList.ShowDialog(this);
                double RemainingQty = 0;
                if (frmBPList.SelectedItems.Count > 0)
                {
                    dgvItemDetail.Rows.Clear();

                    foreach (var d in frmBPList.SelectedItems)
                    {
                        //if (!string.IsNullOrEmpty(frmBPList.vItemCode))
                        //{
                            //this.txtItemCode.Text = frmBPList.vItemCode;
                            //this.txtItemName.Text = frmBPList.vItemName;
                            //this.txtItemGroup.Text = frmBPList.vItemGroup;
                            //this.txtBalQty.Text = frmBPList.vSOBalQty;
                            //this.txtLoadQty.Text = frmBPList.vLoadQty;

                            this.txtItemCode.Text = d.ItemCode;
                            this.txtItemName.Text = d.ItemName;
                            this.txtItemGroup.Text = d.ItemGroup;
                            this.txtBalQty.Text = d.SOBalQty.ToString();
                            this.txtLoadQty.Text = d.LoadQty;


                            frmBPList.vItemCode = d.ItemCode;
                            frmBPList.vItemName = d.ItemName;
                            frmBPList.vItemGroup = d.ItemGroup;
                            frmBPList.vSOBalQty = d.SOBalQty.ToString();
                            frmBPList.vLoadQty = d.LoadQty;

                            int i = 0;
                            //this.dgvItemDetail.Rows.Clear();
                            DataTable vOpenSOdt = objDeliveryController.GetOpenSOS(this.txtCardCode.Text, this.txtItemCode.Text);
                            if (vOpenSOdt != null && vOpenSOdt.Rows.Count > 0)
                            {
                                decimal remaining = 0m;
                                // Use InvariantCulture if the string uses "." as decimal separator
                                decimal.TryParse(frmBPList.vLoadQty, NumberStyles.Any, CultureInfo.InvariantCulture, out remaining);


                                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                foreach (DataGridViewRow gr in dgvItemDetail.Rows)
                                {
                                    if (gr.IsNewRow) continue;
                                    var so = Convert.ToString(gr.Cells["colISONO"]?.Value);
                                    var item = Convert.ToString(gr.Cells["colIItemCode"]?.Value);
                                    if (!string.IsNullOrWhiteSpace(so) && !string.IsNullOrWhiteSpace(item))
                                        existing.Add($"{so}|{item}");
                                }
                                double divdedQty = 0;
                                if (vOpenSOdt.Rows.Count > 1 && !string.IsNullOrEmpty(frmBPList.vLoadQty))
                                {
                                    divdedQty = Convert.ToDouble(frmBPList.vLoadQty) / 2;

                                }
                                foreach (DataRow r in vOpenSOdt.Rows)
                                {
                                    var so = Convert.ToString(r["DOCNUM"]);
                                    var item = Convert.ToString(r["ItemCode"]);
                                    if (string.IsNullOrWhiteSpace(so) || string.IsNullOrWhiteSpace(item))
                                        continue;

                                    var key = $"{so}|{item}";
                                    if (existing.Contains(key))
                                        continue; 
                                                  
                                    int idx = dgvItemDetail.Rows.Add();
                                    var row = dgvItemDetail.Rows[idx];


                                    
                                    int srNo = dgvItemDetail.Rows
                                        .Cast<DataGridViewRow>()
                                        .Count(rr => !rr.IsNewRow);


                                    row.Cells["colISRNO"].Value = srNo;
                                    row.Cells["colISONO"].Value = so;

                                    //this.dgvItemDetail.Rows.Add(vOpenSOdt.Rows.Count);

                                    //this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value = (i + 1);
                                    //this.dgvItemDetail.Rows[i].Cells["colISONO"].Value = Convert.ToString(r["DOCNUM"]);
                                    //this.dgvItemDetail.Rows[i].Cells["colISoDocEntry"].Value = Convert.ToString(r["DocEntry"]);
                                    //this.dgvItemDetail.Rows[i].Cells["colILineNum"].Value = Convert.ToString(r["LineNum"]);
                                    //this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value = Convert.ToString(r["ItemCode"]);
                                    //this.dgvItemDetail.Rows[i].Cells["colIItemName"].Value = Convert.ToString(r["DSCRIPTION"]);
                                    //this.dgvItemDetail.Rows[i].Cells["colIWhsCode"].Value = Convert.ToString(r["WhsCode"]);
                                    //this.dgvItemDetail.Rows[i].Cells["colISOQty"].Value = Convert.ToDecimal(r["QUANTITY"]).ToString("#,##0.00##");
                                    //this.dgvItemDetail.Rows[i].Cells["colISoBalQty"].Value = Convert.ToDecimal(r["OPENQty"]).ToString("#,##0.00##");
                                    //this.dgvItemDetail.Rows[i].Cells["colIReceivedQty"].Value = "0";


                                    row.Cells["colISRNO"].Value = srNo;
                                    row.Cells["colISONO"].Value = so;
                                    row.Cells["colISoDocEntry"].Value = Convert.ToString(r["DocEntry"]);
                                    row.Cells["colILineNum"].Value = Convert.ToString(r["LineNum"]);
                                    row.Cells["colIItemCode"].Value = item;
                                    row.Cells["colIItemName"].Value = Convert.ToString(r["DSCRIPTION"]);
                                    row.Cells["colIWhsCode"].Value = Convert.ToString(r["WhsCode"]);

                                    var qty = r["QUANTITY"] == DBNull.Value ? 0m : Convert.ToDecimal(r["QUANTITY"]);
                                    var openQty = r["OPENQty"] == DBNull.Value ? 0m : Convert.ToDecimal(r["OPENQty"]);


                                    object oq = row.Cells["colLoading"].Value;
                                    decimal open = (oq == null || oq == DBNull.Value) ? 0m : Convert.ToDecimal(oq);

                                    // Allocate for this row (0 when remaining <= 0)
                                    decimal take = (remaining > 0m) ? Math.Min(remaining, openQty) : 0m;
                                    row.Cells["colLoading"].Value = take;
                                row.Cells["colIReceivedQty"].Value = take;
                                remaining -= take;


                                    row.Cells["colISOQty"].Value = qty.ToString("#,##0.00##");
                                    row.Cells["colISoBalQty"].Value = openQty.ToString("#,##0.00##");
                                    //row.Cells["colIReceivedQty"].Value = "0";

                                // remember it so duplicates in the same batch are also skipped colIReceivedQty
                                existing.Add(key);

                                    i++;
                                }
                            }
                            //CalculateSoBalance();
                            this.btnPrint.Enabled = false;
                            this.btnDPrint.Enabled = false;
                            this.btnTable.Enabled = (this.mode == "New" || this.mode == "Save") && this.txtItemName.Text.Trim().ToLower().Contains("bulk") && this.AuthType == "FA";
                            this.txtLoadQty.Focus();
                        //}

                    }
                    double totalSOBalQty = frmBPList.SelectedItems.Sum(x => x.SOBalQty);
                    this.txtBalQty.Text = totalSOBalQty.ToString();
                    string allItemCodes = string.Join(",", frmBPList.SelectedItems.Select(x => x.ItemCode));
                    this.txtItemCode.Text = allItemCodes;
                    string allItemGroup = string.Join(",", frmBPList.SelectedItems.Select(x => x.ItemGroup));

                    this.txtItemGroup.Text = allItemGroup;

                    // Sum LoadQty (convert string -> double, treat invalid as 0)
                    double totalLoadQty = frmBPList.SelectedItems
                        .Sum(x => double.TryParse(x.LoadQty, out double val) ? val : 0);

                    this.txtLoadQty.Text = totalLoadQty.ToString();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtLoadQty_Leave(object sender, EventArgs e)
        {
            try
            {
                this.btnPrint.Enabled = false;
                this.btnDPrint.Enabled = false;
                decimal.TryParse(this.txtLoadQty.Text, out this.LoadQty);
                decimal.TryParse(this.txtBalQty.Text, out this.TotalSOBalance);
                if(this.LoadQty <= 0)
                {
                    MessageBox.Show("Load Qty should be greater than zero", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.txtLoadQty.Focus();
                }
                if (this.LoadQty > this.TotalSOBalance)
                {
                    MessageBox.Show("Load Qty can't be greater than SO Balance Qty", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.txtLoadQty.Focus();
                }
              //  else
                   // DistributeQuantity();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDriverDoc_Click(object sender, EventArgs e)
        {
            DialogResult result =  open.ShowDialog();
            if (result == DialogResult.OK) // Test result.
            {
                this.txtDriverDoc.Text = open.FileName;
                if (string.IsNullOrEmpty(this.txtDriverName.Text.Trim()))
                    GetArabicPortionFromText();
            }
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            try
            {
                frmBulkerSeals frmBulkerSeals = new frmBulkerSeals();
                frmBulkerSeals.vlstBulkerSerials.Clear();
                frmBulkerSeals.vlstBulkerSerials.AddRange(lstBulkerSerials);
                frmBulkerSeals.ShowDialog(this);
                lstBulkerSerials.Clear();
                lstBulkerSerials.AddRange(frmBulkerSeals.vlstBulkerSerials);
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

        private void btnRef_Click(object sender, EventArgs e)
        {

        }

        private void btnChangeLog_Click(object sender, EventArgs e)
        {
            try
            {
                frmChangeLog frmChangeLog = new frmChangeLog("Delivery", this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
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
                if(ex.Message != "The port 'COM1' does not exist.")
                {
                    MessageBox.Show(UserAuthorization.CommPort1 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            try
            {
                if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
                    serialPort2.Open();
            }
            catch (Exception ex)
            {

                if (ex.Message != "The port 'COM2' does not exist.")
                {
                    MessageBox.Show(UserAuthorization.CommPort2 + " " + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvItemDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colISOList"].ColumnIndex && (this.mode == "New" || this.mode == "Save"))
                //{
                //    frmOpenSOList frmPOList = new frmOpenSOList(this.txtCardCode.Text,"Single");
                //    frmPOList.ShowDialog(this);
                //    if (!string.IsNullOrEmpty(frmPOList.vItemCode))
                //    {
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISRNO"].Value = (e.RowIndex + 1);
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISONO"].Value = Convert.ToString(frmPOList.vSONo);
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISoDocEntry"].Value = Convert.ToString(frmPOList.vSODocEntry);
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colILineNum"].Value = Convert.ToString(frmPOList.vLineNum);
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value = frmPOList.vItemCode;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemName"].Value = frmPOList.vItemName;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWhsCode"].Value = frmPOList.vWhsCode;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWhsName"].Value = frmPOList.vWhsName;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISOQty"].Value = frmPOList.vQuantity.ToString("###0.##");
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISoBalQty"].Value = frmPOList.vOpenQuantity.ToString("###0.##");
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIReceivedQty"].Value = frmPOList.vOpenQuantity.ToString("###0.##");
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIUOM"].Value = frmPOList.vUomCode;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISubArea"].Value = frmPOList.vSubArea;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIBagsBulk"].Value = frmPOList.vBagsBulk;
                //        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWeight"].Value = frmPOList.vWeight.ToString("###0.##");
                //        if (e.RowIndex == this.dgvItemDetail.Rows.Count - 1)
                //            this.dgvItemDetail.Rows.Add(1);
                //    }
                //}
                //else if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colISRNo"].ColumnIndex && (this.mode == "New" || this.mode == "Save"))
                //{
                //    if (!dgvItemDetail.Rows[e.RowIndex].IsNewRow)
                //    {
                //        this.dgvItemDetail.Rows.RemoveAt(e.RowIndex);
                //        for(int i = 0; i< this.dgvItemDetail.Rows.Count; i++)
                //        {
                //            this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value = (i + 1);
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChooseSO_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCardCode.Text.Trim()))
                {
                    frmOpenSOList frmPOList = new frmOpenSOList(this.txtCardCode.Text,"Multi");
                    frmPOList.ShowDialog(this);
                    if (frmPOList.vOpenSOdt != null && frmPOList.vOpenSOdt.Rows.Count > 0)
                    {
                        this.dgvItemDetail.Rows.Clear();
                        int RowIndex = 0;
                        this.dgvItemDetail.Rows.Add(frmPOList.vOpenSOdt.Rows.Count + 1);
                        foreach (DataRow dr in frmPOList.vOpenSOdt.Rows)
                        {
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISRNO"].Value = (RowIndex + 1);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISONO"].Value = Convert.ToString(dr["SONO"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISoDocEntry"].Value = Convert.ToString(dr["SODocEntry"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colILineNum"].Value = Convert.ToString(dr["SOLineNum"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIItemCode"].Value = Convert.ToString(dr["ItemCode"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIItemName"].Value = Convert.ToString(dr["ItemName"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsCode"].Value = Convert.ToString(dr["WhsCode"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIWhsName"].Value = Convert.ToString(dr["WhsName"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISOQty"].Value = Convert.ToDecimal(dr["SOQty"]).ToString("#,##0.00##");
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISoBalQty"].Value = Convert.ToDecimal(dr["SOBalQty"]).ToString("#,##0.00##");
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIReceivedQty"].Value = Convert.ToDecimal(dr["SOBalQty"]).ToString("#,##0.00##");
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIWeight"].Value = Convert.ToDecimal(dr["WEIGHT"]).ToString("#,##0.00##");
                            this.dgvItemDetail.Rows[RowIndex].Cells["colIUOM"].Value = Convert.ToString(dr["UOMCODE"]);
                            this.dgvItemDetail.Rows[RowIndex].Cells["colISubArea"].Value = Convert.ToString(dr["SUBAREA"]);
                            RowIndex = RowIndex + 1;
                        }
                        SetDefaultLayout();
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
                    this.txtItemCode.Text = "";
                    this.txtItemName.Text = "";
                    this.txtItemGroup.Text = "";
                    this.txtBalQty.Text = "";
                    this.txtLoadQty.Text = "";
                    this.btnPrint.Enabled = false;
                    this.btnDPrint.Enabled = false;
                    this.dgvItemDetail.Rows.Clear();
                    this.btnItemSOList.Focus();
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
                PopulateDeliveryGrid();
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
                        PopulateDeliveryGrid();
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
                if (!string.IsNullOrEmpty(UserAuthorization.CommPort2))
                    serialPort2.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
