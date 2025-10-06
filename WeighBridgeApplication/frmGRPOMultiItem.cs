using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmGRPOMultiItem : Form
    {
        
        private GoodsReceiptPOController objGRPOController;
        private int DocNo;
        private int index;
        private decimal GrossWeight;
        private decimal TareWeight;
        private decimal factor = 1000m;
        private decimal Weight;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode;
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b";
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
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);
                this.cmbSearchBy.Items.Add(Resource.DriverName);
                this.lblSAPNo.Text = Resource.SAPNo;
                this.lblScale1.Text = Resource.Scale + " 1";
                this.lblScale2.Text = Resource.Scale + " 2";
                this.lblScalSelection.Text = Resource.ScaleSelection;
                this.rdbScale1.Text = Resource.Scale + " 1";
                this.rdbScale2.Text = Resource.Scale + " 2";
                this.lblDocNo.Text = Resource.DocNo;
                this.lblDocDate.Text = Resource.DocDate;
                this.lblDocStatus.Text = Resource.Status;
                this.lblDriverName.Text = Resource.DriverName;
                this.lblVehicleNo.Text = Resource.VehicleNo;
                this.lblVehicle1.Text = Resource.Vehicle;
                this.lblVehicle2.Text = Resource.Vehicle;
                this.lblVehicleArrDate.Text = Resource.ArrDate;
                this.lblVehicleArrTime.Text = Resource.ArrTime;
                this.lblVehicleDisDate.Text = Resource.DisDate;
                this.lblVehicleDisTime.Text = Resource.DisTime;                
                this.lblRemarks1.Text = Resource.Remarks + " 1";
                this.lblRemarks2.Text = Resource.Remarks + " 2";
                this.lblStatusRemarks.Text = Resource.StatusRemarks;
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;                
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
                this.colISRNO.HeaderText = Resource.SRNo;
                this.colIItemCode.HeaderText = Resource.ItemCode;
                this.colIItemName.HeaderText = Resource.ItemName;
                this.colIPOList.HeaderText = Resource.POList;
                this.colIBatchNo.HeaderText = Resource.BatchNo;
                this.colGetWeight.HeaderText = Resource.GetWeight;
                this.colIGrossWeightKG.HeaderText = Resource.GrossWeight + " (KG)";
                this.colIGrossWeightTons.HeaderText = Resource.GrossWeight + " (Ton)";
                this.colITareWeightKG.HeaderText = Resource.TareWeight + " (KG)";
                this.colITareWeightTons.HeaderText = Resource.TareWeight + " (Ton)";
                this.colINetWeightKG.HeaderText = Resource.NetWeight + " (KG)";
                this.colINetWeightTons.HeaderText = Resource.NetWeight + " (Ton)";
                this.btnAdd.Text = Resource.Add;
                this.btnCancel.Text = Resource.Cancel;
                this.btnPrint.Text = Resource.Print;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.lblPostStatus.Text = Resource.PostStatus;
            }
            catch(Exception ex)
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
                for (int i = 0; i < this.dgvItemDetail.Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value)))
                    {
                        objDetailInfo = new clsDetailInfo();
                        objDetailInfo.PONo = Convert.ToInt32(this.dgvItemDetail.Rows[i].Cells["colIPONo"].Value);
                        objDetailInfo.PODocEntry = Convert.ToInt32(this.dgvItemDetail.Rows[i].Cells["colIPoDocEntry"].Value);
                        objDetailInfo.LineNum = Convert.ToInt32(this.dgvItemDetail.Rows[i].Cells["colILineNum"].Value);
                        objDetailInfo.ItemCode = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value);
                        objDetailInfo.POQty = Convert.ToDecimal(this.dgvItemDetail.Rows[i].Cells["colIPOQty"].Value);
                        objDetailInfo.POBalQty = Convert.ToDecimal(this.dgvItemDetail.Rows[i].Cells["colIPOBalQty"].Value);
                        objDetailInfo.VendorQty = Convert.ToDecimal(this.dgvItemDetail.Rows[i].Cells["colIVendorQty"].Value);
                        objDetailInfo.VendorDate = Convert.ToDateTime(this.dgvItemDetail.Rows[i].Cells["colIVendorDate"].Value);
                        objDetailInfo.BatchNo = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIBatchNo"].Value);
                        objDetailInfo.WhsCode = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIWhsCode"].Value);

                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIGrossWeightKG"].Value), out this.GrossWeight);
                        objDetailInfo.GrossWeightKgs = this.GrossWeight;
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colITareWeightKG"].Value), out this.TareWeight);
                        objDetailInfo.TareWeightKgs = this.TareWeight;
                        objDetailInfo.NetWeightKgs = this.GrossWeight - this.TareWeight;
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
                this.dtpDocDate.Enabled = (this.mode == "New" || this.mode == "Save");
                this.rdbScale1.Enabled = (this.mode == "New" || this.mode == "Save");
                this.rdbScale2.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbStatus.Enabled = (this.mode == "New" || this.mode == "Save");                
                this.txtVehicleNo.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtDriverName.Enabled = (this.mode == "New" || this.mode == "Save");
                this.dtpVehicleArrDate.Enabled = (this.mode == "New" || this.mode == "Save");
                this.dtpVehicleArrTime.Enabled = (this.mode == "New" || this.mode == "Save");
                this.dtpVehicleDisDate.Enabled = (this.mode == "New" || this.mode == "Save");
                this.dtpVehicleDisTime.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtRemarks1.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtRemarks2.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtStatusRemarks.Enabled = (this.mode == "New" || this.mode == "Save");
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save");
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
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
                this.txtCardCode.Text = "";
                this.txtCardName.Text = "";
                this.dtpDocDate.Value = DateTime.Today;
                this.rdbScale1.Checked = true;
                this.cmbStatus.SelectedIndex = 0;
                this.txtVehicleNo.Text = "";
                this.txtDriverName.Text = "";
                this.dtpVehicleArrDate.Value = DateTime.Today;
                this.dtpVehicleArrTime.Value = DateTime.Now;
                this.dtpVehicleDisDate.Value = DateTime.Today;
                this.dtpVehicleDisTime.Value = DateTime.Now;
                this.txtRemarks1.Text = "";
                this.txtRemarks2.Text = "";
                this.txtStatusRemarks.Text = "";
                this.dgvItemDetail.Rows.Clear();
                this.dgvItemDetail.Rows.Add();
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
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.VendorName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                DataTable dt = objGRPOController.GetGRPOMasterData("GRPO",cmbPostStatus.Text, this.txtSearch.Text, SearchBy);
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
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];                       
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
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
                   // objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, Message);
                    MessageBox.Show(Message);
                }
                else
                {
                    int LineNo = 0;
                    SAPbobsCOM.Documents grpo = companyObject.GetBusinessObject(BoObjectTypes.oPurchaseDeliveryNotes);
                    grpo.Series = UserAuthorization.GRPOSeries;
                    grpo.DocDate = this.dtpVehicleDisDate.Value.Date;
                    grpo.CardCode = this.txtCardCode.Text;
                    grpo.UserFields.Fields.Item("U_AppDoc").Value = this.txtDocNo.Text;
                    grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                    for (int i = 0; i < this.dgvItemDetail.Rows.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value)))
                        {
                            grpo.Lines.ItemCode = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value);
                            grpo.Lines.WarehouseCode = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIWhsCode"].Value);
                            decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colINetWeightTons"].Value), out TareWeight);
                            grpo.Lines.Quantity = Convert.ToDouble(TareWeight);
                            grpo.Lines.BaseEntry = Convert.ToInt32(this.dgvItemDetail.Rows[i].Cells["colIPoDocEntry"].Value);
                            grpo.Lines.BaseLine = Convert.ToInt32(this.dgvItemDetail.Rows[i].Cells["colILineNum"].Value);
                            grpo.Lines.BaseType = 22;
                            grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
                            grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                            grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = this.dtpVehicleArrDate.Value.Date;
                            grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = this.dtpVehicleArrTime.Text;
                            grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = this.dtpVehicleDisDate.Value.Date;
                            grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = this.dtpVehicleDisTime.Text;
                            Decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIVendorQty"].Value), out GrossWeight);
                            this.GrossWeight = Math.Round(this.GrossWeight / factor, 2);
                            grpo.Lines.UserFields.Fields.Item("U_VendorQty").Value = Convert.ToDouble(this.GrossWeight);
                            grpo.Lines.UserFields.Fields.Item("U_VendorDate").Value = Convert.ToDateTime(this.dgvItemDetail.Rows[i].Cells["colIVendorDate"].Value).Date;
                            Decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIGrossWeightTons"].Value), out GrossWeight);
                            grpo.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(this.GrossWeight);
                            Decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colITareWeightTons"].Value), out TareWeight);
                            grpo.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(this.TareWeight);
                            grpo.Lines.UserFields.Fields.Item("U_Status").Value = this.cmbStatus.Text == "Pending" ? "1" : "4";
                            grpo.Lines.UserFields.Fields.Item("U_Remarks1").Value = this.txtRemarks1.Text;
                            grpo.Lines.UserFields.Fields.Item("U_Remarks2").Value = this.txtRemarks2.Text;
                            grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = this.txtStatusRemarks.Text;
                            grpo.Lines.UserFields.Fields.Item("U_WBNum").Value = this.txtDocNo.Text;
                            grpo.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                            if (Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIManBatch"].Value) == "Y")
                            {
                                grpo.Lines.BatchNumbers.SetCurrentLine(LineNo);
                                grpo.Lines.BatchNumbers.BatchNumber = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIBatchNo"].Value);
                                decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colINetWeightTons"].Value), out TareWeight);
                                grpo.Lines.BatchNumbers.Quantity = Convert.ToDouble(TareWeight);
                            }
                            grpo.Lines.Add();
                        }
                    }
                    int grpono = grpo.Add();
                    if (grpono != 0)
                    {
                        string Message = companyObject.GetLastErrorDescription();
                       // objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text,Message);
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        if (grpo.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                        {
                            this.txtSAPNo.Text = grpo.DocNum.ToString();
                           // objGRPOController.UpdateGRPOPostStatus(this.txtDocNo.Text, "OK-" + grpo.DocNum);
                        }
                        MessageBox.Show(Resource.RecordAddMsg);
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
                if (string.IsNullOrEmpty(this.txtCardCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.WhsCodeMsg + ". \n";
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
                /*
                if (string.IsNullOrEmpty(this.txtDocNo.Text) || this.txtDocNo.Text == "0")
                {
                    if (objGRPOController.IsRecordAlreadyExists(this.dtpDocDate.Value, this.txtVehicleNo.Text.Trim().ToUpper(), this.txtDriverName.Text.Trim().ToUpper(), "GRPO") > 0)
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
        #endregion End Code for Helper Methods
        public frmGRPOMultiItem()
        {
            try
            {
                InitializeComponent();

                try
                {
                    objGRPOController = new GoodsReceiptPOController();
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
        private void frmGRPOMultiItem_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
                this.cmbSearchBy.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 2;
                this.rdbScale1.Checked = true;
                PopulateGRPOGrid();
                this.dgvItemDetail.Rows.Add();
                this.mode = "New";
                LockFields();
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
                   
                    this.txtDocNo.Text = objGRPOController.InsertGRPOData(PopulateObject());
                    if (this.cmbStatus.Text == "Completed")
                    {
                        if (MessageBox.Show("Sure you want to Post data to SAP?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            Post2SAP();
                            this.mode = "Posted";
                            LockFields();
                        }
                    }
                    else
                    {
                        ClearFields();
                    }
                    this.txtSearch.Text = "";
                    PopulateGRPOGrid();                    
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
                    int index = 0;
                    this.txtDocNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.txtDocNo.Tag = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value);
                    this.dtpDocDate.Value = Convert.ToDateTime(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocDate"].Value);
                    this.rdbScale1.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbStatus.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtCardCode.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colCardCode"].Value);
                    this.txtCardName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colCardName"].Value);
                    this.txtVehicleNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    this.dtpVehicleArrDate.Value = Convert.ToDateTime(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value);
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);
                    this.dtpVehicleDisDate.Value = Convert.ToDateTime(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisDate"].Value);
                    this.dtpVehicleDisTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisTime"].Value);
                    this.txtRemarks1.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colRemarks1"].Value);
                    this.txtRemarks2.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colRemarks2"].Value);
                    this.txtStatusRemarks.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    DataTable dtDetail = objGRPOController.GetGRPODetailtData(this.txtDocNo.Text);
                    if (dtDetail != null && dtDetail.Rows.Count > 0)
                    {
                        index = 0;
                        this.dgvItemDetail.Rows.Clear();
                        foreach (DataRow row in dtDetail.Rows)
                        {
                            this.dgvItemDetail.Rows.Add();
                            this.dgvItemDetail.Rows[index].Cells["colISRNO"].Value = (index + 1);
                            this.dgvItemDetail.Rows[index].Cells["colIPONO"].Value = row["PONO"];
                            this.dgvItemDetail.Rows[index].Cells["colIPODocEntry"].Value = row["PODOCENTRY"];
                            this.dgvItemDetail.Rows[index].Cells["colILineNum"].Value = row["LINENUM"];
                            this.dgvItemDetail.Rows[index].Cells["colIWhsCode"].Value = row["WHSCODE"];
                            this.dgvItemDetail.Rows[index].Cells["colIWhsName"].Value = row["WHSNAME"];
                            this.dgvItemDetail.Rows[index].Cells["colIPOQty"].Value = Convert.ToDecimal(row["POQTY"]).ToString("###0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIPoBalQty"].Value = Convert.ToDecimal(row["POBALQTY"]).ToString("###0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIItemCode"].Value = row["ITEMCODE"];
                            this.dgvItemDetail.Rows[index].Cells["colIItemName"].Value = row["ITEMNAME"];
                            this.dgvItemDetail.Rows[index].Cells["colIBatchNo"].Value = row["BATCHNO"];
                            this.dgvItemDetail.Rows[index].Cells["colIVendorQty"].Value = Convert.ToDecimal(row["VENDORQTY"]).ToString("###0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIVendorDate"].Value = Convert.ToDateTime(row["VENDORDATE"]).ToString("dd/MM/yyyy");
                            this.dgvItemDetail.Rows[index].Cells["colIGrossWeightKG"].Value = Convert.ToDecimal(row["GROSSWEIGHT"]).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIGrossWeightTons"].Value = (Convert.ToDecimal(row["GROSSWEIGHT"])/factor).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colITareWeightKG"].Value = Convert.ToDecimal(row["TAREWEIGHT"]).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colITareWeightTons"].Value = (Convert.ToDecimal(row["TAREWEIGHT"])/factor).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colINetWeightKG"].Value = Convert.ToDecimal(row["NETWEIGHT"]).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colINetWeightTons"].Value = (Convert.ToDecimal(row["NETWEIGHT"])/factor).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIManBatch"].Value = row["MANBATCH"];
                            index++;
                        }
                    }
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
                this.cmbSearchBy.SelectedIndex = 0;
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
                frmGRPOMultiList frmGRList = new frmGRPOMultiList("GRPO");
                frmGRList.ShowDialog(this);
                if (frmGRList.vDocNo != 0)
                {
                    this.txtDocNo.Text = frmGRList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    DataTable dt = objGRPOController.GetGRPOMasterDataByDocNum(this.txtDocNo.Text);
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
                        this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                        this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);
                        this.dtpVehicleDisDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEDISCHDATE"]);
                        this.dtpVehicleDisTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEDISCHTIME"]);
                        this.txtRemarks1.Text = Convert.ToString(dt.Rows[0]["REMARKS1"]);
                        this.txtRemarks2.Text = Convert.ToString(dt.Rows[0]["REMARKS2"]);
                        this.txtStatusRemarks.Text = Convert.ToString(dt.Rows[0]["STATUSREMARKS"]);
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("######");
                        DataTable dtDetail = objGRPOController.GetGRPODetailtData(this.txtDocNo.Text);
                        if (dtDetail != null && dtDetail.Rows.Count > 0)
                        {
                            this.dgvItemDetail.Rows.Clear();
                            foreach (DataRow row in dtDetail.Rows)
                            {
                                this.dgvItemDetail.Rows.Add();
                                this.dgvItemDetail.Rows[index].Cells["colISRNO"].Value = (index + 1);
                                this.dgvItemDetail.Rows[index].Cells["colIPONO"].Value = row["PONO"];
                                this.dgvItemDetail.Rows[index].Cells["colIPODocEntry"].Value = row["PODOCENTRY"];
                                this.dgvItemDetail.Rows[index].Cells["colILineNum"].Value = row["LINENUM"];
                                this.dgvItemDetail.Rows[index].Cells["colIWhsCode"].Value = row["WHSCODE"];
                                this.dgvItemDetail.Rows[index].Cells["colIWhsName"].Value = row["WHSNAME"];
                                this.dgvItemDetail.Rows[index].Cells["colIPOQty"].Value = Convert.ToDecimal(row["POQTY"]).ToString("###0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIPoBalQty"].Value = Convert.ToDecimal(row["POBALQTY"]).ToString("###0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIItemCode"].Value = row["ITEMCODE"];
                                this.dgvItemDetail.Rows[index].Cells["colIItemName"].Value = row["ITEMNAME"];
                                this.dgvItemDetail.Rows[index].Cells["colIBatchNo"].Value = row["BATCHNO"];
                                this.dgvItemDetail.Rows[index].Cells["colIVendorQty"].Value = Convert.ToDecimal(row["VENDORQTY"]).ToString("###0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIVendorDate"].Value = Convert.ToDateTime(row["VENDORDATE"]).ToString("dd/MM/yyyy");
                                this.dgvItemDetail.Rows[index].Cells["colIGrossWeightKG"].Value = Convert.ToDecimal(row["GROSSWEIGHT"]).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIGrossWeightTons"].Value = (Convert.ToDecimal(row["GROSSWEIGHT"]) / factor).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colITareWeightKG"].Value = Convert.ToDecimal(row["TAREWEIGHT"]).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colITareWeightTons"].Value = (Convert.ToDecimal(row["TAREWEIGHT"]) / factor).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colINetWeightKG"].Value = Convert.ToDecimal(row["NETWEIGHT"]).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colINetWeightTons"].Value = (Convert.ToDecimal(row["NETWEIGHT"]) / factor).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIManBatch"].Value = row["MANBATCH"];
                                index++;
                            }
                        }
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

        private void frmGoodsReceipt_FormClosing(object sender, FormClosingEventArgs e)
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
                PopulateGRPOGrid();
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
                this.txtRemarks1.Focus();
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

        private void txtRemarks1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtRemarks2.Focus();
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
                this.btnWhsList.Focus();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.GRPOLayout;
                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnWhsList_Click(object sender, EventArgs e)
        {
            try
            {

                frmBusinessPartner frmBPList = new frmBusinessPartner("S");
                frmBPList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmBPList.vCardCode))
                {
                    this.txtCardCode.Text = frmBPList.vCardCode;
                    this.txtCardName.Text = frmBPList.vCardName;
                    this.txtVehicleNo.Focus();
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvItemDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPOList"].ColumnIndex)
                {
                    frmOpenPOList frmPOList = new frmOpenPOList(this.txtCardCode.Text);
                    frmPOList.ShowDialog(this);
                    if (!string.IsNullOrEmpty(frmPOList.vItemCode))
                    {
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISRNO"].Value = (e.RowIndex + 1);

                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPONO"].Value = Convert.ToString(frmPOList.vPONo);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPoDocEntry"].Value = Convert.ToString(frmPOList.vPODocEntry);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colILineNum"].Value = Convert.ToString(frmPOList.vLineNum);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value = frmPOList.vItemCode;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemName"].Value = frmPOList.vItemName;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWhsCode"].Value = frmPOList.vWhsCode;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIWhsName"].Value = frmPOList.vWhsName;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPOQty"].Value = frmPOList.vQuantity.ToString("###0.##");
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPoBalQty"].Value = frmPOList.vOpenQuantity.ToString("###0.##");
                        if (e.RowIndex == this.dgvItemDetail.Rows.Count - 1)
                            this.dgvItemDetail.Rows.Add(1);
                        this.dgvItemDetail.CurrentCell = this.dgvItemDetail.Rows[e.RowIndex].Cells["colIBatchNo"];
                    }
                }
                else if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colGetWeight"].ColumnIndex)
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
                        if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)))
                        {
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value = this.txtWeight.Text;
                            decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value = (this.GrossWeight / this.factor).ToString("###0.##");
                            this.dtpVehicleArrDate.Value = DateTime.Today;
                            this.dtpVehicleArrTime.Value = DateTime.Now;
                        }
                        else
                        {
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value = this.txtWeight.Text;
                            decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightTons"].Value = (this.TareWeight / this.factor).ToString("###0.##");
                            this.cmbStatus.Text = "Completed";
                            this.dtpVehicleDisDate.Value = DateTime.Today;
                            this.dtpVehicleDisTime.Value = DateTime.Now;
                        }
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value), out this.GrossWeight);
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value), out this.TareWeight);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightKG"].Value = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightTons"].Value = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
                    }
                    else
                    {
                        MessageBox.Show("First fill PO detail",this.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                        this.dgvItemDetail.CurrentCell = this.dgvItemDetail.Rows[e.RowIndex].Cells["colIPOList"];
                    }
                            
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvItemDetail_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column1_KeyPress);
            if (this.dgvItemDetail.CurrentCell.ColumnIndex == 12) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column1_KeyPress);
                }
            }
        }

        private void Column1_KeyPress(object sender, KeyPressEventArgs e)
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

        private void frmGRPOMultiItem_Activated(object sender, EventArgs e)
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

        private void frmGRPOMultiItem_Deactivate(object sender, EventArgs e)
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
