using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmInventoryPost2SAP : Form
    {
        private DataTable dtUnpostedDatail;
        string strForm, SAPDocNum,Session;
        private decimal factor = 1000m, Price, GrossWeight,TotalGrossWeight, TareWeight,TotalTareWeight, NetWeight;
        private InventoryController objInventoryController;
        private GeneralController objGeneralController;
        public frmInventoryPost2SAP()
        {
            InitializeComponent();
            objInventoryController = new InventoryController();
            objGeneralController = new GeneralController();
        }
        public frmInventoryPost2SAP(string strform)
        {
            InitializeComponent();
            this.strForm = strform;
            objInventoryController = new InventoryController();
            objGeneralController = new GeneralController();
            if (strform == "GoodsReceipt")
                this.Text = "Post Goods Receipt Data To SAP";
            else if (strform == "GoodsIssue")
                this.Text = "Post Goods Issue Data To SAP";
            else
                this.Text = "Post Goods Tranfer Data To SAP";
        }

        private void frmInventoryPost2SAP_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);                
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.DocNo);
                this.cmbSearchBy.Items.Add(Resource.VehicleNo);
                this.cmbSearchBy.Items.Add(Resource.DriverName);
                this.colSelect.HeaderText = Resource.Select;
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
                this.colVehicleLoadDate.HeaderText = Resource.Vehicle + " " + Resource.DisDate;
                this.colVehicleLoadTime.HeaderText = Resource.Vehicle + " " + Resource.DisTime;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 0;
                PopulateUnpostedData(strForm,this.txtSearch.Text,this.cmbSearchBy.Text);
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PrepareRequestBody(int index)
        {
            try
            {
                string body = "";
                string InvUom;
                string itemdetail = "";
                string detailline = "";
                string branch = "";
                this.TotalTareWeight = 0;
                this.TotalGrossWeight = 0;
                if (strForm == "GoodsTransfer")
                    detailline = "StockTransferLines";
                else
                    detailline = "DocumentLines";                
                string disdate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value).Year.ToString() + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value).Month.ToString().PadLeft(2, '0') + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value).Day.ToString().PadLeft(2, '0');
                string arrdate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value).Year.ToString() + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value).Month.ToString().PadLeft(2, '0') + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value).Day.ToString().PadLeft(2, '0');
                //decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightTons"].Value), out TotalTareWeight);
                //decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightTons"].Value), out TotalGrossWeight);
                DataRow[] drarr = dtUnpostedDatail.Select("DOCNO = " + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                foreach (DataRow d in drarr)
                {
                    decimal.TryParse(Convert.ToString(d["NetWeight"]), out NetWeight);
                    if (!string.IsNullOrEmpty(Convert.ToString(d["ItemCode"])) && this.NetWeight > 0)
                    {
                        InvUom = objGeneralController.GetInventoryUOM(Convert.ToString(d["ItemCode"]));
                        if (InvUom.ToUpper().Contains("KG"))
                        {                           
                            decimal.TryParse(Convert.ToString(d["GrossWeight"]), out GrossWeight);
                            decimal.TryParse(Convert.ToString(d["TareWeight"]), out TareWeight);
                        }
                        else
                        {
                            this.NetWeight = this.NetWeight / factor;
                            this.TareWeight = this.TareWeight / factor;
                            this.GrossWeight = this.GrossWeight / factor;
                        }
                        TotalGrossWeight += GrossWeight;
                        TotalTareWeight += TareWeight;
                        if (strForm == "GoodsReceipt")
                        {
                            decimal.TryParse(Convert.ToString(d["Price"]), out Price);
                            itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(d["ItemCode"]) + "\",\"WarehouseCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.NetWeight) + "\",\"UnitPrice\":\"" + Convert.ToDouble(this.Price) + "\"},";
                        }
                        else if (strForm == "GoodsIssue")
                            itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(d["ItemCode"]) + "\",\"WarehouseCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.NetWeight) + "\"},";
                        else
                            itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(d["ItemCode"]) + "\",\"WarehouseCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colToWhsCode"].Value) +
                                                         "\",\"FromWarehouseCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.NetWeight) + "\"},";
                    }
                }
                if (strForm != "GoodsTransfer")
                {
                    branch = "\"BPL_IDAssignedToInvoice\":\""+ Convert.ToString(this.dgvGrpo.Rows[index].Cells["colBPLID"].Value) + "\",";
                }
                else
                    branch = "";
                body = "{"+branch+"\"DocDate\":\"" + disdate + "\"," +
                             "\"U_VehicleNo\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value) + "\",\"U_DriverName\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.TotalGrossWeight) + "\",\"U_2ndWeight\":\"" + Convert.ToDouble(this.TotalTareWeight) + "\",\"U_AppDoc\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\"," +
                  "\""+detailline+"\": [";


                itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
                body = body + itemdetail;
                return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        void SendRequest(string url, string method, string body,string docno)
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
                    else if (!string.IsNullOrEmpty(result) && url == "InventoryGenEntries" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objInventoryController.UpdateGoodsReceiptPostStatus(docno, "OK-" + SAPDocNum);
                    }
                    else if (!string.IsNullOrEmpty(result) && url == "InventoryGenExits" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objInventoryController.UpdateGoodsIssuePostStatus(docno, "OK-" + SAPDocNum);
                    }
                    else if (!string.IsNullOrEmpty(result) && url == "StockTransfers" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objInventoryController.UpdateGoodsTransferPostStatus(docno, "OK-" + SAPDocNum);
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
                if (url == "InventoryGenEntries")
                {
                    objInventoryController.UpdateGoodsReceiptPostStatus(docno, result);
                }
                else if (url == "InventoryGenExits")
                {
                    objInventoryController.UpdateGoodsIssuePostStatus(docno, result);
                }
                else
                    objInventoryController.UpdateGoodsTransferPostStatus(docno, result);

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
                    SendRequest("Login", "POST", body,"");
                    string docno = "";
                    for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                    {
                        if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                        {
                            docno = docno + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value)+ ",";
                        }
                    }
                    docno = docno.Substring(0, docno.Length - 1);
                    dtUnpostedDatail = objInventoryController.GetUnpostedDetailData(strForm, docno);

                    for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                    {
                        
                        if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                        {
                            body = PrepareRequestBody(index);
                            if (strForm == "GoodsReceipt")
                                SendRequest("InventoryGenEntries", "POST", body, Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                            else if (strForm == "GoodsIssue")
                                SendRequest("InventoryGenExits", "POST", body, Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                            else
                                SendRequest("StockTransfers", "POST", body, Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                        }                        
                    }
                    SendRequest("Logout", "POST", "","");
                }
                else
                {
                    int grpono;
                    this.btnPost2SAP.Enabled = false;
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
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        string docno = "";
                        int LineNo;
                        for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                        {
                            if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                            {
                                docno = docno + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + ",";
                            }
                        }
                        docno = docno.Substring(0, docno.Length - 1);
                        DataTable dtUnpostedDatail = objInventoryController.GetUnpostedDetailData(strForm, docno);

                        if (strForm != "GoodsTransfer")
                        {
                            SAPbobsCOM.Documents grpo = null;
                            if (this.strForm == "GoodsReceipt")
                            {
                                grpo = companyObject.GetBusinessObject(BoObjectTypes.oInventoryGenEntry);
                                grpo.Series = UserAuthorization.GoodsReceiptSeries;
                            }
                            else
                            {
                                grpo = companyObject.GetBusinessObject(BoObjectTypes.oInventoryGenExit);
                                grpo.Series = UserAuthorization.GoodsIssueSeries;
                            }
                            for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                            {

                                LineNo = 0;
                                if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                                {
                                    grpo.DocDate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value);
                                    grpo.UserFields.Fields.Item("U_AppDoc").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value);
                                    grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                                    DataRow[] drarr = dtUnpostedDatail.Select("DOCNO = " + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), "ORDER BY ID_COL");
                                    foreach (DataRow dr in drarr)
                                    {
                                        grpo.Lines.ItemCode = Convert.ToString(dr["ITEMCODE"]);
                                        grpo.Lines.WarehouseCode = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value);
                                        grpo.Lines.Quantity = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["NETWEIGHT"]) / factor, 2));
                                        if (strForm == "GoodsReceipt")
                                            grpo.Lines.Price = Convert.ToDouble(dr["Price"]);
                                        grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrTime"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadTime"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["GROSSWEIGHT"]) / factor, 2));
                                        grpo.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["TAREWEIGHT"]) / factor, 2));
                                        grpo.Lines.UserFields.Fields.Item("U_Status").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatus"].Value) == "Pending" ? "1" : "4";
                                        grpo.Lines.UserFields.Fields.Item("U_Remarks1").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks1"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_Remarks2").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks2"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatusRemarks"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_WBNum").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                                        if (Convert.ToString(dr["MANBATCH"]) == "Y")
                                        {
                                            grpo.Lines.BatchNumbers.SetCurrentLine(LineNo);
                                            grpo.Lines.BatchNumbers.BatchNumber = Convert.ToString(dr["BATCHNO"]);
                                            grpo.Lines.BatchNumbers.Quantity = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["NETWEIGHT"]) / factor, 2));
                                        }
                                        grpo.Lines.Add();
                                    }
                                    grpono = grpo.Add();
                                    if (grpono != 0)
                                    {
                                        string Message = companyObject.GetLastErrorDescription();
                                        if (this.strForm == "GoodsReceipt")
                                            objInventoryController.UpdateGoodsReceiptPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message);
                                        else
                                            objInventoryController.UpdateGoodsIssuePostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message);
                                    }
                                    else
                                    {
                                        string Message = "OK";
                                        if (this.strForm == "GoodsReceipt")
                                            objInventoryController.UpdateGoodsReceiptPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message);
                                        else
                                            objInventoryController.UpdateGoodsIssuePostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message);
                                    }
                                }
                            }
                        }
                        else
                        {
                            SAPbobsCOM.StockTransfer grpo;
                            grpo = companyObject.GetBusinessObject(BoObjectTypes.oStockTransfer);
                            grpo.Series = UserAuthorization.GoodsTransferSeries;
                            for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                            {
                                LineNo = 0;
                                if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                                {
                                    grpo.DocDate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value);
                                    grpo.UserFields.Fields.Item("U_AppDoc").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value);
                                    grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                                    grpo.FromWarehouse = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value);
                                    grpo.ToWarehouse = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colToWhsCode"].Value);
                                    DataRow[] drarr = dtUnpostedDatail.Select("DOCNO = " + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), "ORDER BY ID_COL");
                                    foreach (DataRow dr in drarr)
                                    {
                                        grpo.Lines.ItemCode = Convert.ToString(dr["ITEMCODE"]);
                                        grpo.Lines.FromWarehouseCode = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value);
                                        grpo.Lines.WarehouseCode = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colToWhsCode"].Value);
                                        grpo.Lines.Quantity = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["NETWEIGHT"]) / factor, 2));
                                        grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrTime"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadTime"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["GROSSWEIGHT"]) / factor, 2));
                                        grpo.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["TAREWEIGHT"]) / factor, 2));
                                        grpo.Lines.UserFields.Fields.Item("U_Status").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatus"].Value) == "Pending" ? "1" : "4";
                                        grpo.Lines.UserFields.Fields.Item("U_Remarks1").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks1"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_Remarks2").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks2"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatusRemarks"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_WBNum").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value);
                                        grpo.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                                        if (Convert.ToString(dr["MANBATCH"]) == "Y")
                                        {
                                            grpo.Lines.BatchNumbers.SetCurrentLine(LineNo);
                                            grpo.Lines.BatchNumbers.BatchNumber = Convert.ToString(dr["BATCHNO"]);
                                            grpo.Lines.BatchNumbers.Quantity = Convert.ToDouble(Math.Round(Convert.ToDecimal(dr["NETWEIGHT"]) / factor, 2));
                                        }
                                        grpo.Lines.Add();
                                    }
                                    grpono = grpo.Add();
                                    if (grpono != 0)
                                    {
                                        string Message = companyObject.GetLastErrorDescription();
                                        objInventoryController.UpdateGoodsTransferPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message);
                                    }
                                    else
                                    {
                                        objInventoryController.UpdateGoodsTransferPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), "OK");
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.btnPost2SAP.Enabled = true;
                throw ex;
            }
        }
        private void PopulateUnpostedData(string status, string Search, string SearchBy)
        {
            try
            {
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                DataTable dt = objInventoryController.GetUnpostedData(strForm, Search, SearchBy);
                dgvGrpo.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvGrpo.Rows.Add();
                        var row = dgvGrpo.Rows[rowIndex];
                        row.Cells["colReason"].Value = dr["POSTSTATUS"];
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];
                        row.Cells["colVehicleLoadDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colVehicleLoadTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];                        
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        if (strForm != "GoodsTransfer")
                        {
                            row.Cells["colToWhsCode"].Value = "";
                        }
                        else
                        {
                            row.Cells["colToWhsCode"].Value = dr["TOWHSCODE"];
                        }
                        row.Cells["colBPLID"].Value = dr["BPLID"];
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
                if (this.dgvGrpo.Rows.Count == 0)
                {
                    MessageBox.Show(Resource.PostError, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                {
                    if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                    {
                        return true;
                    }
                }
                MessageBox.Show(Resource.PostError, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateUnpostedData(this.strForm,this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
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
                PopulateUnpostedData(this.strForm, "", Resource.DocNo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnPost2SAP_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    Post2SAP();
                    PopulateUnpostedData(this.strForm, this.txtSearch.Text, this.cmbSearchBy.Text);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
