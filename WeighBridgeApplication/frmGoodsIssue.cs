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

namespace WeighBridgeApplication
{
    public partial class frmGoodsIssue : Form
    {
        
        private InventoryController objInventoryController;
        private GeneralController objGeneralController;
        private int DocNo, count, Id_Col;
        private int index;
        private decimal GrossWeight, TotalGrossWeight;
        private decimal TareWeight, TotalTareWeight, NetWeight, TotalNetWeight, Quantity;
        private decimal factor = 1000m;
        private decimal Weight,Price;
        private SerialPort serialPort1;
        private SerialPort serialPort2;
        private string mode, Session, SAPDocNum;
        private delegate void SetTextDeleg1(string text);
        private delegate void SetTextDeleg2(string text);
        private string allowedCharacterSet = "1234567890.\b";
        DateTime vdate;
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
                this.lblScale1.Text = Resource.LeftScale;
                this.lblScale2.Text = Resource.RightScale;
                this.rdbScale1.Text = Resource.LeftScale;
                this.rdbScale2.Text = Resource.RightScale;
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
                this.colItemList.HeaderText = Resource.ItemList;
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
        private void Set2ndDateFormat()
        {
            try
            {
                if (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)) || this.dtpVehicleDisDate.Value == Convert.ToDateTime("01/01/1900"))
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
                clsDetailInfo objDetailInfo = null;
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
                objHeaderInfo.VehcileNo = this.txtVehicleNo.Text;
                objHeaderInfo.DriverName = this.txtDriverName.Text;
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
                objHeaderInfo.Remarks1 = this.txtRemarks1.Text;
                objHeaderInfo.Remarks2 = this.txtRemarks2.Text;
                objHeaderInfo.StatusRemarks = this.txtStatusRemarks.Text;
                objHeaderInfo.UserCode = UserAuthorization.UserCode;
                objHeaderInfo.AddUser = UserAuthorization.AddUser;
                objHeaderInfo.IsTrfRequired = Convert.ToString(this.cmbIsTrfRequired.Text);
                objHeaderInfo.TrfBPLId = Convert.ToString(this.cmbTrfBranch.SelectedValue);

                for (int i = 0; i < this.dgvItemDetail.Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value)))
                    {
                        objDetailInfo = new clsDetailInfo();
                        objDetailInfo.WhsCode = this.txtWhsCode.Text;
                        objDetailInfo.ToWhsCode = this.txtTrfWhsCode.Text;
                        objDetailInfo.LineNum = Convert.ToInt32(this.dgvItemDetail.Rows[i].Cells["colISRNO"].Value);
                        objDetailInfo.ItemCode = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value);
                        objDetailInfo.BatchNo = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIBatchNo"].Value);
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIGrossWeightKG"].Value), out this.GrossWeight);
                        objDetailInfo.GrossWeightKgs = this.GrossWeight;
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colITareWeightKG"].Value), out this.TareWeight);
                        objDetailInfo.TareWeightKgs = this.TareWeight;
                        objDetailInfo.NetWeightKgs = this.GrossWeight - this.TareWeight;
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIQuantity"].Value), out this.Quantity);
                        objDetailInfo.Quantity = this.Quantity;
                        objDetailInfo.UOM = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIUOM"].Value);
                        Int32.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colId_Col"].Value), out Id_Col);
                        objDetailInfo.Id_Col = Id_Col;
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
                this.cmbBranch.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbIsTrfRequired.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbTrfBranch.Enabled = (this.mode == "New" || this.mode == "Save") && Convert.ToString(this.cmbIsTrfRequired.Text) == "Yes";
                this.btnTrfWhsCodeList.Enabled = (this.mode == "New" || this.mode == "Save") && Convert.ToString(this.cmbIsTrfRequired.Text) == "Yes";
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save");
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.btnChangeLog.Enabled = (this.mode == "Posted" || this.mode == "Save");
                this.txtWeight1.ReadOnly = !((this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y");
                this.txtWeight2.ReadOnly = !((this.mode == "New" || this.mode == "Save") && UserAuthorization.SuperUser == "Y");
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
                this.rdbScale1.Checked = true;
                this.cmbStatus.SelectedIndex = 0;
                this.txtVehicleNo.Text = "";
                this.txtDriverName.Text = "";
                this.txtWhsCode.Text = "";
                this.txtWhsName.Text = "";
                this.txtTrfWhsCode.Text = "";
                this.txtTrfWhsName.Text = "";
                this.cmbIsTrfRequired.SelectedIndex = 0;
                this.cmbTrfBranch.SelectedIndex = -1;
                this.dtpVehicleArrDate.Value = DateTime.Today;
                this.dtpVehicleArrTime.Value = DateTime.Now;                
                this.txtRemarks1.Text = "";
                this.txtRemarks2.Text = "";
                this.txtStatusRemarks.Text = "";
                this.dgvItemDetail.Rows.Clear();
                this.dgvItemDetail.Rows.Add();
                Set2ndDateFormat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateGoodsIssueGrid()
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.WhsCode)
                    SearchBy = "WHSCODE";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                DataTable dt = objInventoryController.GetGoodsIssueData(cmbPostStatus.Text, this.txtSearch.Text, SearchBy);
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
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colSAPNo"].Value = dr["SAPNO"];
                        row.Cells["colBPLID"].Value = dr["BPLID"];
                        row.Cells["colISTRFREQUIRED"].Value = dr["ISTRFREQUIRED"];
                        row.Cells["colTRFBPLID"].Value = dr["TRFBPLID"];
                        row.Cells["colTrfWhsCode"].Value = dr["TrfWhsCode"];
                        row.Cells["colTRFWhsName"].Value = dr["TrfWhsName"];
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
        private string PrepareRequestBodyIGE()
        {
            try
            {
                string body = "";
                string itemdetail = "";
                this.TotalGrossWeight = 0;
                this.TotalTareWeight = 0;
                this.TotalNetWeight = 0;
                foreach (DataGridViewRow dr in this.dgvItemDetail.Rows)
                {
                    decimal.TryParse(Convert.ToString(dr.Cells["colINetWeightKG"].Value), out NetWeight);
                    decimal.TryParse(Convert.ToString(dr.Cells["colIQuantity"].Value), out Quantity);
                    if (!string.IsNullOrEmpty(Convert.ToString(dr.Cells["colIItemCode"].Value)) && (this.NetWeight > 0 || Quantity > 0))
                    {
                        decimal.TryParse(Convert.ToString(dr.Cells["colIGrossWeightKG"].Value), out GrossWeight);
                        decimal.TryParse(Convert.ToString(dr.Cells["colITareWeightKG"].Value), out TareWeight);
                        if (Convert.ToString(dr.Cells["colIUOM"].Value).ToUpper() == "KG")
                            Quantity = NetWeight;
                        itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(dr.Cells["colIItemCode"].Value) + "\",\"WarehouseCode\":\"" + this.txtWhsCode.Text + "\",\"Quantity\":\"" + Convert.ToDouble(this.Quantity) + "\"},";

                        this.TotalGrossWeight += GrossWeight;
                        this.TotalTareWeight += TareWeight;
                        this.TotalNetWeight += NetWeight;
                    }
                }
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                body = "{\"Series\":\"20\",\"BPL_IDAssignedToInvoice\":\""+this.cmbBranch.SelectedValue+"\",\"DocDate\":\"" + disdate + "\"," +
                              "\"Comments\":\"" + txtStatusRemarks.Text + "\",\"U_VehicleNo\":\"" + this.txtVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.TotalGrossWeight) + "\",\"U_NetWeight\":\"" + Convert.ToDouble(this.TotalNetWeight) + "\",\"U_2ndWeight\":\"" + Convert.ToDouble(this.TotalTareWeight) + "\",\"U_AppDoc\":\"" + this.txtDocNo.Text + "\"," +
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
        private string PrepareRequestBodyIGN()
        {
            try
            {
                string body = "";
                string InvUom;
                string itemdetail = "";
                this.TotalGrossWeight = 0;
                this.TotalTareWeight = 0;
                this.TotalNetWeight = 0;
                foreach (DataGridViewRow dr in this.dgvItemDetail.Rows)
                {
                    InvUom = objGeneralController.GetInventoryUOM(Convert.ToString(dr.Cells["colIItemCode"].Value));
                    decimal.TryParse(Convert.ToString(dr.Cells["colINetWeightKG"].Value), out NetWeight);
                    decimal.TryParse(Convert.ToString(dr.Cells["colIQuantity"].Value), out Quantity);
                    if (!string.IsNullOrEmpty(Convert.ToString(dr.Cells["colIItemCode"].Value)) && (this.NetWeight > 0 || Quantity > 0))
                    {
                        decimal.TryParse(Convert.ToString(dr.Cells["colIGrossWeightKG"].Value), out GrossWeight);
                        decimal.TryParse(Convert.ToString(dr.Cells["colITareWeightKG"].Value), out TareWeight);
                        if (Convert.ToString(dr.Cells["colIUOM"].Value).ToUpper() == "KG")
                            Quantity = NetWeight;
                        this.Price = objInventoryController.GetItemPrice(Convert.ToString(dr.Cells["colIItemCode"].Value), this.txtWhsCode.Text);
                        itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(dr.Cells["colIItemCode"].Value) + "\",\"WarehouseCode\":\"" +
                            this.txtTrfWhsCode.Text + "\",\"Quantity\":\"" + Convert.ToDouble(this.Quantity) + "\",\"UnitPrice\":\"" + Convert.ToDouble(this.Price) + "\"},";

                        this.TotalGrossWeight += GrossWeight;
                        this.TotalTareWeight += TareWeight;
                        this.TotalNetWeight += NetWeight;
                    }
                }
                string remarks = "Goods Receipt Based on SAP Goods Issue # " + txtSAPNo.Text + " & App Doc # " + this.txtDocNo.Text + " - " + this.txtStatusRemarks.Text;
                if (remarks.Length > 253)
                    remarks = remarks.Substring(0, 253);
                string disdate = this.dtpVehicleDisDate.Value.Date.Year.ToString() + this.dtpVehicleDisDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleDisDate.Value.Date.Day.ToString().PadLeft(2, '0');
                string arrdate = this.dtpVehicleArrDate.Value.Date.Year.ToString() + this.dtpVehicleArrDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpVehicleArrDate.Value.Date.Day.ToString().PadLeft(2, '0');
                body = "{\"Series\":\"19\",\"BPL_IDAssignedToInvoice\":\"" + this.cmbTrfBranch.SelectedValue + "\",\"DocDate\":\"" + disdate + "\"," +
                              "\"Comments\":\"" + remarks +  "\",\"U_VehicleNo\":\"" + this.txtVehicleNo.Text + "\",\"U_DriverName\":\"" + this.txtDriverName.Text + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.TotalGrossWeight) + "\",\"U_NetWeight\":\"" + Convert.ToDouble(this.TotalNetWeight) + "\",\"U_2ndWeight\":\"" + Convert.ToDouble(this.TotalTareWeight) + "\",\"U_AppDoc\":\"" + this.txtDocNo.Text + "\"," +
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
                    else if (!string.IsNullOrEmpty(result) && url == "InventoryGenExits" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        this.txtSAPNo.Text = SAPDocNum;
                        objInventoryController.UpdateGoodsIssuePostStatus(this.txtDocNo.Text, "OK-" + SAPDocNum);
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
                if (url == "InventoryGenExits")
                {
                    objInventoryController.UpdateGoodsIssuePostStatus(this.txtDocNo.Text, result);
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
                    body = PrepareRequestBodyIGE();
                    SendRequest("InventoryGenExits", "POST", body);
                    if(Convert.ToString(this.cmbIsTrfRequired.Text) == "Yes" && !string.IsNullOrEmpty(this.txtSAPNo.Text) && this.txtSAPNo.Text != "0")
                    {
                        body = PrepareRequestBodyIGN();
                        SendRequest("InventoryGenEntries", "POST", body);
                    }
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
                        objInventoryController.UpdateGoodsIssuePostStatus(this.txtDocNo.Text, Message);
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        int LineNo = 0;
                        SAPbobsCOM.Documents grpo = companyObject.GetBusinessObject(BoObjectTypes.oInventoryGenExit);
                        grpo.Series = UserAuthorization.GoodsIssueSeries;
                        grpo.DocDate = this.dtpVehicleDisDate.Value.Date;
                        grpo.UserFields.Fields.Item("U_AppDoc").Value = this.txtDocNo.Text;
                        grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                        for (int i = 0; i < this.dgvItemDetail.Rows.Count; i++)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value)))
                            {
                                grpo.Lines.ItemCode = Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value);
                                grpo.Lines.WarehouseCode = this.txtWhsCode.Text;
                                decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colINetWeightTons"].Value), out TareWeight);
                                grpo.Lines.Quantity = Convert.ToDouble(TareWeight);
                                grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = this.txtVehicleNo.Text;
                                grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = this.txtDriverName.Text;
                                grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = this.dtpVehicleArrDate.Value.Date;
                                grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = this.dtpVehicleArrTime.Text;
                                grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = this.dtpVehicleDisDate.Value.Date;
                                grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = this.dtpVehicleDisTime.Text;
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
                                if (Convert.ToString(this.dgvItemDetail.Rows[i].Cells["colIItemCode"].Value) == "Y")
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
                            objInventoryController.UpdateGoodsIssuePostStatus(this.txtDocNo.Text, Message);
                            MessageBox.Show(Message);
                        }
                        else
                        {
                            if (grpo.GetByKey(Convert.ToInt32(companyObject.GetNewObjectKey())))
                            {
                                this.txtSAPNo.Text = grpo.DocNum.ToString();
                                objInventoryController.UpdateGoodsIssuePostStatus(this.txtDocNo.Text, "OK-" + grpo.DocNum);
                            }
                            MessageBox.Show(Resource.RecordAddMsg);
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
                if (string.IsNullOrEmpty(this.txtWhsCode.Text.Trim()))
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
                if (this.cmbTrfBranch.SelectedText == "Yes" && this.cmbTrfBranch.SelectedIndex == -1)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Please select Transfer branch. \n";
                    Counter++;
                }
                if (this.cmbTrfBranch.SelectedText == "Yes" && string.IsNullOrEmpty(this.txtTrfWhsCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". Please enter Transfer Warehouse \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDocNo.Text) || this.txtDocNo.Text == "0")
                {
                    if (objInventoryController.IsRecordAlreadyExists(this.dtpDocDate.Value.Date, this.txtVehicleNo.Text.Trim().ToUpper(), this.txtDriverName.Text.Trim().ToUpper(), "GoodsIssue") > 0)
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
        public frmGoodsIssue()
        {
            try
            {
                InitializeComponent();

                try
                {
                    objInventoryController = new InventoryController();
                    objGeneralController = new GeneralController();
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
                //txtWeight2.Text = data.Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show("si_DataReceived catch 2" + ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                    cmbTrfBranch.DataSource = dt.DefaultView;
                    cmbTrfBranch.BindingContext = new BindingContext();
                    cmbTrfBranch.DisplayMember = "BPLName";
                    cmbTrfBranch.ValueMember = "BPLId";
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void frmGoodsIssue_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
                InitializeBranches();
                this.cmbSearchBy.SelectedIndex = 0;
                this.cmbStatus.SelectedIndex = 0;
                this.cmbIsTrfRequired.SelectedIndex = 0;
                this.cmbPostStatus.SelectedIndex = 2;
                if (this.cmbBranch.Items.Count > 0)
                    cmbBranch.SelectedIndex = 0;
                this.rdbScale1.Checked = true;
                PopulateGoodsIssueGrid();
                this.dgvItemDetail.Rows.Add();
                this.mode = "New";
                LockFields();
                Set2ndDateFormat();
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

                    this.txtDocNo.Text = objInventoryController.InsertGoodsIssueData(PopulateObject());
                    if (this.cmbStatus.Text == "Completed")
                    {
                        if (MessageBox.Show("Sure you want to Post data to SAP?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            Post2SAP();
                            this.mode = "Posted";
                            LockFields();
                        }
                    }
                    ClearFields();
                    this.mode = "New";
                    LockFields();
                    this.txtSearch.Text = "";
                    PopulateGoodsIssueGrid();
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
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDocDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpDocDate.Value = vdate;
                    this.rdbScale1.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale1";
                    this.rdbScale2.Checked = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colScale"].Value) == "Scale2";
                    this.cmbBranch.SelectedValue = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colBPLID"].Value);
                    this.cmbStatus.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.txtWhsCode.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    this.txtWhsName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    this.txtVehicleNo.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleNo"].Value);
                    this.txtDriverName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colDriverName"].Value);
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleArrDate.Value = vdate;
                    this.dtpVehicleArrTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleArrTime"].Value);                    
                    DateTime.TryParseExact(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    this.dtpVehicleDisDate.Value = vdate;
                    this.dtpVehicleDisTime.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colVehicleDisTime"].Value);
                    Set2ndDateFormat();
                    this.txtRemarks1.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colRemarks1"].Value);
                    this.txtRemarks2.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colRemarks2"].Value);
                    this.txtStatusRemarks.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colStatusRemarks"].Value);
                    this.txtSAPNo.Text = Convert.ToInt32(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colSAPNo"].Value).ToString("######");
                    this.cmbIsTrfRequired.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colIsTrfRequired"].Value);
                    if (this.cmbIsTrfRequired.Text == "Yes" && !string.IsNullOrEmpty(Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTrfBPLID"].Value)))
                        this.cmbTrfBranch.SelectedValue = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTrfBPLID"].Value);
                    else
                        this.cmbTrfBranch.SelectedIndex = -1;
                    this.txtTrfWhsCode.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTrfWhsCode"].Value);
                    this.txtTrfWhsName.Text = Convert.ToString(this.dgvUnpostedGrpo.Rows[e.RowIndex].Cells["colTrfWhsName"].Value);
                    DataTable dtDetail = objInventoryController.GetGoodsIssueDetailData(this.txtDocNo.Text);
                    if (dtDetail != null && dtDetail.Rows.Count > 0)
                    {
                        index = 0;
                        this.dgvItemDetail.Rows.Clear();
                        foreach (DataRow row in dtDetail.Rows)
                        {
                            this.dgvItemDetail.Rows.Add();
                            this.dgvItemDetail.Rows[index].Cells["colISRNO"].Value = (index + 1);
                            this.dgvItemDetail.Rows[index].Cells["colIItemCode"].Value = row["ITEMCODE"];
                            this.dgvItemDetail.Rows[index].Cells["colIItemName"].Value = row["ITEMNAME"];
                            this.dgvItemDetail.Rows[index].Cells["colIBatchNo"].Value = row["BATCHNO"];
                            this.dgvItemDetail.Rows[index].Cells["colIGrossWeightKG"].Value = Convert.ToDecimal(row["GROSSWEIGHT"]).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIGrossWeightTons"].Value = (Convert.ToDecimal(row["GROSSWEIGHT"])/factor).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colITareWeightKG"].Value = Convert.ToDecimal(row["TAREWEIGHT"]).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colITareWeightTons"].Value = (Convert.ToDecimal(row["TAREWEIGHT"])/factor).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colINetWeightKG"].Value = Convert.ToDecimal(row["NETWEIGHT"]).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colINetWeightTons"].Value = (Convert.ToDecimal(row["NETWEIGHT"])/factor).ToString("#,##0.##");
                            this.dgvItemDetail.Rows[index].Cells["colIManBatch"].Value = row["MANBATCH"];
                            this.dgvItemDetail.Rows[index].Cells["colIQuantity"].Value = Convert.ToDecimal(row["QTY"]).ToString("#,##0.######");
                            this.dgvItemDetail.Rows[index].Cells["colIUOM"].Value = row["UOM"];
                            this.dgvItemDetail.Rows[index].Cells["colId_Col"].Value = row["IID_Col"];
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
                PopulateGoodsIssueGrid();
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
                PopulateGoodsIssueGrid();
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
                frmGoodsIssueList frmGRList = new frmGoodsIssueList();
                frmGRList.ShowDialog(this);
                if (frmGRList.vDocNo != 0)
                {
                    this.txtDocNo.Text = frmGRList.vDocNo.ToString();
                    this.txtDocNo.Tag = this.txtDocNo.Text;
                    DataTable dt = objInventoryController.GetGoodsIssueDATAByDocNo(this.txtDocNo.Text);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                        rdbScale1.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale1";
                        rdbScale2.Checked = Convert.ToString(dt.Rows[0]["SCALE"]) == "Scale2";
                        this.cmbBranch.SelectedValue = Convert.ToString(dt.Rows[0]["BPLID"]);
                        this.cmbStatus.Text = Convert.ToString(dt.Rows[0]["STATUS"]);
                        this.txtWhsCode.Text = Convert.ToString(dt.Rows[0]["WHSCODE"]);
                        this.txtWhsName.Text = Convert.ToString(dt.Rows[0]["WHSNAME"]);
                        this.txtVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                        this.txtDriverName.Text = Convert.ToString(dt.Rows[0]["DRIVERNAME"]);
                        this.dtpVehicleArrDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEARRDATE"]);
                        this.dtpVehicleArrTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEARRTIME"]);                        
                        this.dtpVehicleDisDate.Value = Convert.ToDateTime(dt.Rows[0]["VEHICLEDISCHDATE"]);
                        this.dtpVehicleDisTime.Text = Convert.ToString(dt.Rows[0]["VEHICLEDISCHTIME"]);
                        Set2ndDateFormat();
                        this.txtRemarks1.Text = Convert.ToString(dt.Rows[0]["REMARKS1"]);
                        this.txtRemarks2.Text = Convert.ToString(dt.Rows[0]["REMARKS2"]);
                        this.txtStatusRemarks.Text = Convert.ToString(dt.Rows[0]["STATUSREMARKS"]);
                        this.txtSAPNo.Text = Convert.ToInt32(dt.Rows[0]["SAPNO"]).ToString("######");
                        this.cmbIsTrfRequired.Text = Convert.ToString(dt.Rows[0]["IsTrfRequired"]);
                        if (this.cmbIsTrfRequired.Text == "Yes" && !string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["TrfBPLID"])))
                            this.cmbTrfBranch.SelectedValue = Convert.ToString(dt.Rows[0]["TrfBPLID"]);
                        else
                            this.cmbTrfBranch.SelectedIndex = -1;
                        this.txtTrfWhsCode.Text = Convert.ToString(dt.Rows[0]["TrfWhsCode"]);
                        this.txtTrfWhsName.Text = Convert.ToString(dt.Rows[0]["TrfWhsName"]);
                        DataTable dtDetail = objInventoryController.GetGoodsIssueDetailData(this.txtDocNo.Text);
                        if (dtDetail != null && dtDetail.Rows.Count > 0)
                        {
                            index = 0;
                            this.dgvItemDetail.Rows.Clear();
                            foreach (DataRow row in dtDetail.Rows)
                            {
                                this.dgvItemDetail.Rows.Add();
                                this.dgvItemDetail.Rows[index].Cells["colISRNO"].Value = (index + 1);
                                this.dgvItemDetail.Rows[index].Cells["colIItemCode"].Value = row["ITEMCODE"];
                                this.dgvItemDetail.Rows[index].Cells["colIItemName"].Value = row["ITEMNAME"];
                                this.dgvItemDetail.Rows[index].Cells["colIBatchNo"].Value = row["BATCHNO"];
                                this.dgvItemDetail.Rows[index].Cells["colIGrossWeightKG"].Value = Convert.ToDecimal(row["GROSSWEIGHT"]).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIGrossWeightTons"].Value = (Convert.ToDecimal(row["GROSSWEIGHT"]) / factor).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colITareWeightKG"].Value = Convert.ToDecimal(row["TAREWEIGHT"]).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colITareWeightTons"].Value = (Convert.ToDecimal(row["TAREWEIGHT"]) / factor).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colINetWeightKG"].Value = Convert.ToDecimal(row["NETWEIGHT"]).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colINetWeightTons"].Value = (Convert.ToDecimal(row["NETWEIGHT"]) / factor).ToString("#,##0.##");
                                this.dgvItemDetail.Rows[index].Cells["colIManBatch"].Value = row["MANBATCH"];
                                this.dgvItemDetail.Rows[index].Cells["colIQuantity"].Value = Convert.ToDecimal(row["QTY"]).ToString("#,##0.######");
                                this.dgvItemDetail.Rows[index].Cells["colIUOM"].Value = row["UOM"];
                                this.dgvItemDetail.Rows[index].Cells["colId_Col"].Value = row["IID_Col"];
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
                //serialPort1.Close();
                //serialPort2.Close();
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
                PopulateGoodsIssueGrid();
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

        private void btnChangeLog_Click(object sender, EventArgs e)
        {
            try
            {
                frmChangeLog frmChangeLog = new frmChangeLog("GoodsIssue", this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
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
                this.btnWhsList.Focus();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.GoodsIssueLayout;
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
                
                frmWhsList frmWhsList = new frmWhsList(Convert.ToString(this.cmbBranch.SelectedValue));
                frmWhsList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmWhsList.vWhsCode))
                {
                    this.txtWhsCode.Text = frmWhsList.vWhsCode;
                    this.txtWhsName.Text = frmWhsList.vWhsName;
                    this.txtVehicleNo.Focus();
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTrfWhsCodeList_Click(object sender, EventArgs e)
        {
            try
            {

                frmWhsList frmWhsList = new frmWhsList(Convert.ToString(this.cmbTrfBranch.SelectedValue));
                frmWhsList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmWhsList.vWhsCode))
                {
                    this.txtTrfWhsCode.Text = frmWhsList.vWhsCode;
                    this.txtTrfWhsName.Text = frmWhsList.vWhsName;
                    this.btnAdd.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbIsTrfRequired_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.cmbTrfBranch.Enabled = Convert.ToString(this.cmbIsTrfRequired.Text) == "Yes";
                this.btnTrfWhsCodeList.Enabled = Convert.ToString(this.cmbIsTrfRequired.Text) == "Yes";
                if(Convert.ToString(this.cmbIsTrfRequired.Text) == "No")
                {
                    this.cmbTrfBranch.SelectedIndex = -1;
                    this.txtTrfWhsCode.Text = "";
                    this.txtTrfWhsName.Text = "";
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
                if (e.ColumnIndex == this.dgvItemDetail.Rows[e.RowIndex].Cells["colItemList"].ColumnIndex)
                {
                    frmItemList frmItemList = new frmItemList();
                    frmItemList.ShowDialog(this);
                    if (!string.IsNullOrEmpty(frmItemList.vItemCode))
                    {
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colISRNO"].Value = (e.RowIndex + 1);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemCode"].Value = frmItemList.vItemCode;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIItemName"].Value = frmItemList.vItemName;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIManBatch"].Value = frmItemList.vManBatch;
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colIUOM"].Value = frmItemList.vUOM;
                        if (e.RowIndex == this.dgvItemDetail.Rows.Count - 1)
                            this.dgvItemDetail.Rows.Add(1);
                        this.dgvItemDetail.CurrentCell = this.dgvItemDetail.Rows[e.RowIndex].Cells["colGetWeight"];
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
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value = this.txtWeight.Text;
                            decimal.TryParse(this.txtWeight.Text, out this.TareWeight);
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightTons"].Value = (this.TareWeight / this.factor).ToString("###0.##");
                            this.dtpVehicleArrDate.Value = DateTime.Today;
                            this.dtpVehicleArrTime.Value = DateTime.Now;
                        }
                        else
                        {
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value = this.txtWeight.Text;
                            decimal.TryParse(this.txtWeight.Text, out this.GrossWeight);
                            this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightTons"].Value = (this.GrossWeight / this.factor).ToString("###0.##");
                            this.cmbStatus.Text = "Completed";
                            this.dtpVehicleDisDate.Value = DateTime.Today;
                            this.dtpVehicleDisTime.Value = DateTime.Now;
                            Set2ndDateFormat();
                        }
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colIGrossWeightKG"].Value), out this.GrossWeight);
                        decimal.TryParse(Convert.ToString(this.dgvItemDetail.Rows[e.RowIndex].Cells["colITareWeightKG"].Value), out this.TareWeight);
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightKG"].Value = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                        this.dgvItemDetail.Rows[e.RowIndex].Cells["colINetWeightTons"].Value = ((this.GrossWeight - this.TareWeight) / factor).ToString("###0.##");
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
                                this.dgvItemDetail.Rows[0].Cells["colIQuantity"].Value = (this.GrossWeight - this.TareWeight).ToString("###0.##");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("First fill item detail",this.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                        this.dgvItemDetail.CurrentCell = this.dgvItemDetail.Rows[e.RowIndex].Cells["colItemList"];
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

        private void frmGoodsIssue_Activated(object sender, EventArgs e)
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

        private void frmGoodsIssue_Deactivate(object sender, EventArgs e)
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
