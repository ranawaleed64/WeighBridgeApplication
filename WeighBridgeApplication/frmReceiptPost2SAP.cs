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
    public partial class frmReceiptPost2SAP : Form
    {
        string strForm, strUomCode;
        private decimal factor = 1000m;
        private decimal Qty;
        string SAPDocNum = "",vDocNum, Session, AuthType;
        private decimal GrossWeight, PurchaseQty, InventoryQty, PurchasePrice, Density, STDensity, STLitres, Discount;
        private decimal TareWeight, PostedWeight,ReceivedQty;
        private decimal NetWeight, ExpectedSecondWt, perTon, TotalLog, WheatLoadedTon, CustomFee, TestFee, Deduction;
        private GoodsReceiptPOController objGRPOController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsUomCodes objUomCode;
        private clsLabResults objLabResults;
        private DataTable dtGRPOCon,dt, distinctValues;
        private int TotalSelected = 0;

        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateUnpostedData(this.strForm, this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPONO_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateUnpostedData(this.strForm, this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtVendorName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateUnpostedData(this.strForm, this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBarge_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateUnpostedData(this.strForm, this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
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
                PopulateUnpostedData(this.strForm, this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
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
                PopulateUnpostedData(this.strForm, this.txtSearch.Text.Trim(), this.cmbSearchBy.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSNo_Click(object sender, EventArgs e)
        {
            string s = Clipboard.GetText();
            string[] lines = s.Replace("\n", "").Split('\r');
            int row = 0;
            int col = 2;
            foreach (string item in lines)
            {
                if (row < this.dgvGrpo.Rows.Count)
                {
                    dgvGrpo[col, row].Value = item;
                    row++;
                }
                else
                    break;
            }
        }       
        private void dgvGrpo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    if (Convert.ToBoolean(dgvGrpo.CurrentCell.EditedFormattedValue) == true)
                        this.TotalSelected = this.TotalSelected + 1;
                    else
                        this.TotalSelected = this.TotalSelected - 1;
                    this.lblSelected.Text = TotalSelected + " Record Selected Out Of " + dt.Rows.Count;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private System.Data.DataRow[] draf; 
        private System.Data.DataView view;


        private DataTable dtGRPO;
        public frmReceiptPost2SAP()
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
            objGeneralController = new GeneralController();
            objAController = new AuthenticationController();
            objUomCode = new clsUomCodes();
        }
        public frmReceiptPost2SAP(string strform)
        {
            InitializeComponent();
            this.strForm = strform;
            objGRPOController = new GoodsReceiptPOController();
            objGeneralController = new GeneralController();
            objAController = new AuthenticationController();
            objUomCode = new clsUomCodes();
            if (strform == "GRPO")
            {
                this.Text = "Raw Material Post";
                this.AuthType = objAController.GetAuthenticationType("Post GRPO 2 SAP");
            }
            else
            {
                this.Text = "Post Goods Return Data To SAP";
                this.AuthType = objAController.GetAuthenticationType("Post Return 2 SAP");
            }
        }

        private void frmReceiptPost2SAP_Load(object sender, EventArgs e)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                this.colSelect.HeaderText = Resource.Select;
                this.colDocNo.HeaderText = Resource.DocNo;
                this.colDocDate.HeaderText = Resource.DocDate;
                this.colScale.HeaderText = Resource.Scale;
                this.colStatus.HeaderText = Resource.Status;
                if (this.strForm == "GRPO")
                {
                    this.colPONo.HeaderText = Resource.PONo;
                    this.colPODate.HeaderText = Resource.PODate;
                    this.colPOQty.HeaderText = Resource.POQty;
                }
                else
                {
                    this.colPONo.HeaderText = Resource.GRPONo;
                    this.colPODate.HeaderText = Resource.GRPODate;
                    this.colPOQty.HeaderText = Resource.GRPOQty;
                }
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
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.btnSelectAll.Text = Resource.SelectAll;
                this.btnClearAll.Text = Resource.ClearAll;
                this.cmbSearchBy.SelectedIndex = 0;
                this.rdbConsolidated.Checked = true;
                PopulateUnpostedData(strForm,this.txtSearch.Text,this.cmbSearchBy.Text);
                this.btnSelectAll.Enabled = this.AuthType == "FA";
                this.btnClearAll.Enabled = this.AuthType == "FA";
                this.btnPost2SAP.Enabled = this.AuthType == "FA";
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void SendRequest(string url, string method, string body, string docno,string PONo)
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
                    else if (!string.IsNullOrEmpty(result) && url == "PurchaseDeliveryNotes" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objGRPOController.UpdateGRPOPostStatus(docno, "OK-" + SAPDocNum, SAPDocNum,PONo);
                    }
                    else if (!string.IsNullOrEmpty(result) && url == "PurchaseReturns" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objGRPOController.UpdateGoodsReturnPostStatus(docno, "OK-" + SAPDocNum);
                    }

                }
            }
            catch (WebException ex)
            {
                try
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
                        if (url == "PurchaseDeliveryNotes")
                        {
                            objGRPOController.UpdateGRPOPostStatus(docno, result,"0");
                            MessageBox.Show(result);
                        }
                        else if (url == "PurchaseReturns")
                        {
                            objGRPOController.UpdateGoodsReturnPostStatus(docno, result);
                            MessageBox.Show(result);
                        }
                    }
                }
                catch (Exception ex1)
                {

                }
            }
        }

        private string PrepareRequestBody(string CardCode,int PONO,DateTime VehicleDispatchDate,string lDocNo)
        {
            try
            {
                string BaseType = "";
                string itemdetail = "";
                BaseType = "22";
                DataRow[] dra = null;
                string disdate = VehicleDispatchDate.Year.ToString() + VehicleDispatchDate.Month.ToString().PadLeft(2, '0') + VehicleDispatchDate.Day.ToString().PadLeft(2, '0');
                
                if (string.IsNullOrEmpty(lDocNo))
                    dra = dtGRPOCon.Select("CardCode = '" + CardCode + "' AND PONO = " + PONO + " AND VEHICLEDISCHDATE = '" + VehicleDispatchDate + "'");
                else
                    dra = dtGRPOCon.Select("DocNo = " + lDocNo);
                foreach (DataRow d in dra)
                {
                    vDocNum = vDocNum + Convert.ToString(d["DOCNO"]) + ",";
                }
                string vvDocNum = "";
                if (vDocNum.Length > 1)
                    vvDocNum = vDocNum.Substring(0, vDocNum.Length - 1);
                string body = "{\"Series\":\"107\",\"CardCode\":\"" + CardCode + "\",\"U_ConRef\":\"" + vvDocNum + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"DocumentLines\": [";
                view = new System.Data.DataView(this.dtGRPOCon);
                distinctValues = view.ToTable(true, "PONO", "ITEMCODE", "LINENUM");
                distinctValues.DefaultView.Sort = "PONO,ITEMCODE,LINENUM";
                distinctValues = distinctValues.DefaultView.ToTable();
                foreach (System.Data.DataRow dd in distinctValues.Rows)
                {
                    if (string.IsNullOrEmpty(lDocNo))
                        draf = dtGRPOCon.Select("CardCode = '" + CardCode + "' AND PONO = " + Convert.ToString(dd["PONO"]) + " AND VEHICLEDISCHDATE = '" + VehicleDispatchDate + "' AND ITEMCODE = '" + Convert.ToString(dd["ItemCode"]) + "' AND LINENUM = " + Convert.ToInt16(dd["LINENUM"]) + "");
                    else
                        draf = dtGRPOCon.Select("DocNo = " + lDocNo);
                    if (draf != null && draf.Length > 0)
                    {
                        this.GrossWeight = 0; this.TareWeight = 0; this.NetWeight = 0; this.ReceivedQty = 0;
                        foreach (System.Data.DataRow d in dra)
                        {
                            if (Convert.ToString(d["PONO"]) == Convert.ToString(dd["PONO"]) &&
                               Convert.ToString(d["ItemCode"]) == Convert.ToString(dd["ItemCode"])
                               && Convert.ToInt16(d["LineNum"]) == Convert.ToInt16(dd["LineNum"]))
                            {
                                this.GrossWeight += Convert.ToDecimal(d["GROSSWEIGHT"]);
                                this.TareWeight += Convert.ToDecimal(d["TAREWEIGHT"]);
                                this.NetWeight += Convert.ToDecimal(d["NETWEIGHT"]);
                                this.ReceivedQty += Convert.ToDecimal(d["RECEIVEDQTY"]);
                            }
                        }
                        if (this.NetWeight > 0)
                        {
                            itemdetail = itemdetail + "{\"ItemCode\":\"" + Convert.ToString(draf[0]["ItemCode"]) + "\",\"WarehouseCode\":\"" + Convert.ToString(draf[0]["WhsCode"]) + "\",\"Quantity\":\"" + Convert.ToDouble(this.ReceivedQty) + "\"," +
                                               "\"BaseEntry\":\"" + Convert.ToInt32(draf[0]["PODocEntry"]) + "\",\"BaseLine\":\"" + Convert.ToInt32(draf[0]["LineNum"]) + "\",\"BaseType\":\"" + BaseType + "\"," +
                                               "\"U_Yard\":\"" + Convert.ToString(draf[0]["YARDTYPEID"]) + "\",\"U_Trnstyp\":\"" + Convert.ToString(draf[0]["BARGEDESC"]) + "\",\"U_Trnsprtr\":\"" + Convert.ToString(draf[0]["TRANSCODE"]) + "\"," +
                                                "\"U_WeghRef\":\"" + Convert.ToString(draf[0]["DOCNO"]) + "\",\"U_WBASNo\":\"" + Convert.ToString(draf[0]["SNO"]) + "\",\"U_VehcleNo\":\"" + Convert.ToString(draf[0]["VEHICLENO"]) + "\"," +
                                                "\"U_Driver\":\"" + Convert.ToString(draf[0]["DRIVERNAME"]) + "\",\"U_Dcnic\":\"" + Convert.ToString(draf[0]["DRIVERCNIC"]) + "\"," +
                                                "\"U_FrstWght\":\"" + Convert.ToDouble(this.GrossWeight) + "\",\"U_ScndWght\":\"" + Convert.ToDouble(this.TareWeight) + "\"},";
                        }

                    }
                }                
                itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
                body = body + itemdetail;
                vDocNum = vDocNum + "0";
                return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string PrepareRequestBodyGRPO(int index)
        {
            try
            {
                dtGRPO = objGRPOController.GetGRPODATAByDocNo(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                string BaseType = "";                
                    BaseType = "22";                
                string status = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatus"].Value) == "Pending" ? "1" : "4";
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightKG"].Value), out NetWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPostedWeight"].Value), out PostedWeight);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["EXP2WEIGHT"]), out ExpectedSecondWt);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["PERTONLOG"]), out perTon);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["TOTALLOG"]), out TotalLog);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["WHEATLOADEDTON"]), out WheatLoadedTon);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["CUSTOMFEE"]), out CustomFee);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["TESTFEE"]), out TestFee);
                Decimal.TryParse(Convert.ToString(dtGRPO.Rows[0]["DEDUCTION"]), out Deduction);
                string DeductionBasedOn = objGRPOController.GetDeductionBasedOn(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPONO"].Value));
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightKG"].Value), out GrossWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightKG"].Value), out TareWeight);
                DateTime vdate = DateTime.MinValue;
                DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleDisDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                string disdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
                vdate = DateTime.MinValue;
                DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                string arrdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
                vdate = DateTime.MinValue;
                if (DeductionBasedOn == "V")
                    this.Discount = this.Deduction;
                else
                    this.Discount = 0;
                this.Qty = Math.Round(Qty / factor, 2);
                string body = "{\"Series\":\"" + objUomCode.Series + "\",\"BPL_IDAssignedToInvoice\":\"" + objUomCode.Branch + "\",\"CardCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colCardCode"].Value) + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"U_AppDoc\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\",\"U_Calculation\":\"1\"," + "\"U_FarmerIsDriver\":\"" + Convert.ToString(dtGRPO.Rows[0]["FARMERISDRIVER"]) + "\"," +
                               "\"U_VehicleNo\":\"" + Convert.ToString(dtGRPO.Rows[0]["VEHICLENO"]) + "\",\"U_DriverName\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERNAME"]) + "\"," + "\"U_DriverCNIC\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERCNIC"]) + "\",\"U_DriverTel\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERTEL"]) + "\"," +
                               "\"U_DriverAddress\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERAdd"]) + "\",\"U_NetWeight\":\"" + Convert.ToDouble(this.NetWeight) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\",\"U_Exp2ndWeight\":\"" + Convert.ToDouble(this.ExpectedSecondWt) + "\"," +
                               "\"U_ManifestNo\":\"" + Convert.ToString(dtGRPO.Rows[0]["MANIFESTNO"]) + "\",\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LoadedTon\":\"" + Convert.ToDouble(this.WheatLoadedTon) + "\"," +
                               "\"U_CustomFee\":\"" + Convert.ToDouble(this.CustomFee) + "\",\"U_TestFee\":\"" + Convert.ToDouble(this.TestFee) + "\"," +
                               "\"U_ExemptionNo\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colExemptionNo"].Value) + "\",\"U_DedBaseOn\":\"" + DeductionBasedOn + "\",\"U_TestInvNo\":\"" + Convert.ToString(dtGRPO.Rows[0]["TESTINVNO"]) + "\",\"U_LoadedTon\":\"" + Convert.ToDouble(this.WheatLoadedTon) + "\"," +
                    "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value) + "\",\"WarehouseCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.PostedWeight) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colPoDocEntry"].Value) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value) + "\",\"BaseType\":\"" + BaseType + "\"," +
                    "\"DiscountPercent\":\"" + Discount + "\",\"U_Deduction\":\"" + Deduction + "\",\"U_WBAQCNo\":\"" + Convert.ToString(dtGRPO.Rows[0]["SAPQCNUM"]) + "\"}]}";
                return body;                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string PrepareRequestBody(int index)
        {
            try
            {
                dtGRPO = objGRPOController.GetGoodsReturnDATAByDocNo(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                int series = 0;
                string BaseType = "";
                BaseType = "20";
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightKG"].Value), out NetWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPostedWeight"].Value), out PostedWeight);               
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightKG"].Value), out GrossWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightKG"].Value), out TareWeight);
                DateTime vdate = DateTime.MinValue;
                DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleDisDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                string disdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
                vdate = DateTime.MinValue;
                DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                string arrdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
                
                string body = "{\"Series\":\"" + series + "\",\"BPL_IDAssignedToInvoice\":\"" + objUomCode.Branch + "\",\"CardCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colCardCode"].Value) + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"U_AppDoc\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\"," +
                               "\"U_VehicleNo\":\"" + Convert.ToString(dtGRPO.Rows[0]["VEHICLENO"]) + "\",\"U_DriverName\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERNAME"]) + "\"," + "\"U_DriverCNIC\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERCNIC"]) + "\",\"U_DriverTel\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERTEL"]) + "\"," +
                               "\"U_DriverAddress\":\"" + Convert.ToString(dtGRPO.Rows[0]["DRIVERAdd"]) + "\",\"U_NetWeight\":\"" + Convert.ToDouble(this.NetWeight) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\"," + 
                    "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value) + "\",\"WhsCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.PostedWeight) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colPoDocEntry"].Value) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value) + "\",\"BaseType\":\"" + BaseType + "\"}]}";
                return body;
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
                DataRow dr = null;
                this.btnPost2SAP.Enabled = false;
                string FormType = "PurchaseDeliveryNotes";
                if (this.strForm == "GRPO")
                    FormType = "PurchaseDeliveryNotes";
                else
                    FormType = "PurchaseReturns";
                string Type = UserAuthorization.PostMethod;
                this.dtGRPOCon = dt.Clone();
                foreach (DataGridViewRow row in this.dgvGrpo.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["colSelect"].Value) == true)
                    {
                        dr = this.dtGRPOCon.NewRow();
                        dr["DOCNO"] = row.Cells["colDocNo"].Value;
                        dr["DOCDATE"] = row.Cells["colDocDate"].Value;
                        dr["VEHICLEARRDATE"] = row.Cells["colVehicleArrDate"].Value;
                        dr["VEHICLEDISCHDATE"] = row.Cells["colVehicleDisDate"].Value;
                        dr["CARDCODE"] = row.Cells["colCardCode"].Value;
                        dr["CARDNAME"] = row.Cells["colCardName"].Value;
                        dr["VEHICLENO"] = row.Cells["colVehicleNo"].Value;
                        dr["DRIVERNAME"] = row.Cells["colDriverName"].Value;
                        dr["DRIVERCNIC"] = row.Cells["colDriverCNIC"].Value;
                        dr["DRIVERTEL"] = row.Cells["colDriverTEL"].Value;
                        dr["DRIVERADD"] = row.Cells["colDriverAdd"].Value;
                        dr["PONO"] = row.Cells["colPONO"].Value;
                        dr["PODOCENTRY"] = row.Cells["colPoDocEntry"].Value;
                        dr["LINENUM"] = row.Cells["colLineNum"].Value;
                        dr["ItemCode"] = row.Cells["colItemCode"].Value;
                        dr["ItemName"] = row.Cells["colItemName"].Value;
                        dr["WHSCODE"] = row.Cells["colWhsCode"].Value;
                        dr["WHSNAME"] = row.Cells["colWhsName"].Value;
                        dr["YARDTYPEID"] = row.Cells["colYardTypeId"].Value;
                        dr["BARGEDESC"] = row.Cells["colBargeDesc"].Value;
                        dr["TRANSCODE"] = row.Cells["colTransCode"].Value;
                        if (Convert.ToString(row.Cells["colItemGroup"].Value).ToUpper().Contains("OIL"))
                        {
                            dr["GROSSWEIGHT"] = row.Cells["colGrossWeightKG"].Value;
                            dr["TAREWEIGHT"] = row.Cells["colTareWeightKG"].Value;
                            dr["NETWEIGHT"] = row.Cells["colNetWeightKG"].Value;
                            dr["RECEIVEDQTY"] = row.Cells["colReceivedQty"].Value;
                        }
                        else
                        {
                            dr["GROSSWEIGHT"] = row.Cells["colGrossWeightTons"].Value;
                            dr["TAREWEIGHT"] = row.Cells["colTareWeightTons"].Value;
                            dr["NETWEIGHT"] = row.Cells["colNetWeightTons"].Value;
                            dr["RECEIVEDQTY"] = row.Cells["colReceivedQty"].Value;
                        }
                        dr["SNO"] = Convert.ToString(row.Cells["colSNO"].Value);
                        this.dtGRPOCon.Rows.Add(dr);
                    }
                }
                objGRPOController.UpdateGRPOSONO(this.dtGRPOCon);
                string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                SendRequest("Login", "POST", body, "","");
                if (this.rdbSingle.Checked == true)
                {
                    foreach (DataRow d in dtGRPOCon.Rows)
                    {
                        if (this.strForm == "GRPO")
                        {
                            vDocNum = "";
                            body = PrepareRequestBody(Convert.ToString(d["CardCode"]), Convert.ToInt32(d["PONO"]), Convert.ToDateTime(d["VEHICLEDISCHDATE"]), Convert.ToString(d["DocNo"]));
                            SendRequest(FormType, "POST", body, vDocNum, Convert.ToString(d["PONO"]));
                        }
                    }
                }
                else
                {
                    var FinalData = from row in this.dtGRPOCon.AsEnumerable()
                                    group row by new
                                    {
                                        CardCode = row.Field<string>("CardCode"),
                                        PONo = row.Field<int>("PONO"),
                                        VEHICLEDISCHDATE = row.Field<DateTime>("VEHICLEDISCHDATE")
                                    } into grp
                                    select new
                                    {
                                        CardCode = grp.Key.CardCode,
                                        PONO = grp.Key.PONo,
                                        VEHICLEDISCHDATE = grp.Key.VEHICLEDISCHDATE,
                                    };
                    foreach (var k in FinalData)
                    {
                        vDocNum = "";
                        body = PrepareRequestBody(k.CardCode, k.PONO, k.VEHICLEDISCHDATE, "");
                        SendRequest(FormType, "POST", body, vDocNum, Convert.ToString(k.PONO));
                    }
                }
                SendRequest("Logout", "POST", "", "","");
                MessageBox.Show("Operation Complated Successfully");              
                this.btnPost2SAP.Enabled = true;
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
                else if (this.cmbSearchBy.Text == Resource.PONo && strForm == "GRPO")
                    SearchBy = "PONO";
                else if (this.cmbSearchBy.Text == Resource.GRPONo && strForm == "GoodsReturn")
                    SearchBy = "GRPONO";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ITEMNAME";
                else if (this.cmbSearchBy.Text == Resource.VendorName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                else if (this.cmbSearchBy.Text == "SNO")
                    SearchBy = "SNO";
                else if (this.cmbSearchBy.Text == "Barge")
                    SearchBy = "BargeDesc";
                else if (this.cmbSearchBy.Text == "2ndWeight Date")
                    SearchBy = "SecWeightDate";
                dt = objGRPOController.GetUnpostedData(strForm, Search, SearchBy, this.dtpDateFrom.Value, this.dtpDateTo.Value, this.txtVendorName.Text, this.txtPONO.Text, this.txtItemCode.Text, this.txtBarge.Text);
                dgvGrpo.Rows.Clear();
                TotalSelected = 0;
                this.lblSelected.Text = TotalSelected + " Record Selected Out Of " + dt.Rows.Count;
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvGrpo.Rows.Add();
                        var row = dgvGrpo.Rows[rowIndex];
                        row.Cells["colSelect"].Value = false;
                        row.Cells["colReason"].Value = dr["POSTSTATUS"];
                        row.Cells["colDocNo"].Value = dr["DOCNO"];
                        try
                        {
                            row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                            row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                            row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToString("dd/MM/yyyy");
                            if (this.strForm == "GRPO")
                            {
                                row.Cells["colVendorDate"].Value = Convert.ToDateTime(dr["VENDORDATE"]).ToString("dd/MM/yyyy");
                                row.Cells["colPODate"].Value = Convert.ToDateTime(dr["PODATE"]).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                row.Cells["colPODate"].Value = Convert.ToDateTime(dr["GRPODATE"]).ToString("dd/MM/yyyy");
                            }

                        }
                        catch (Exception ex)
                        {
                            row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToShortDateString();
                            row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToShortDateString();
                            row.Cells["colVehicleDisDate"].Value = Convert.ToDateTime(dr["VEHICLEDISCHDATE"]).ToShortDateString();
                            if (this.strForm == "GRPO")
                            {
                                row.Cells["colPODate"].Value = Convert.ToDateTime(dr["PODATE"]).ToShortDateString();
                            }
                            else
                            {
                                row.Cells["colPODate"].Value = Convert.ToDateTime(dr["GRPODATE"]).ToShortDateString();
                            }
                        }
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"];
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"];
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"];
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];
                        row.Cells["colDriverTel"].Value = dr["DRIVERTEL"];
                        row.Cells["colDriverAdd"].Value = dr["DRIVERADD"];
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];                        
                        row.Cells["colVehicleDisTime"].Value = dr["VEHICLEDISCHTIME"];
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        if (this.strForm == "GRPO")
                        {
                            row.Cells["colPONO"].Value = dr["PONO"];
                            row.Cells["colPoDocEntry"].Value = dr["PODOCENTRY"];
                            
                            row.Cells["colVendorQty"].Value = Convert.ToDecimal(dr["VENDORQty"]).ToString("###0.##");
                            row.Cells["colPOQty"].Value = Convert.ToDecimal(dr["POQty"]).ToString("###0.##");
                            row.Cells["colPOBALQty"].Value = Convert.ToDecimal(dr["POBALQty"]).ToString("###0.##");
                            
                        }
                        else
                        {
                            row.Cells["colPONO"].Value = dr["GRPONO"];
                            row.Cells["colPoDocEntry"].Value = dr["GRPODOCENTRY"];
                            row.Cells["colVendorDate"].Value = DateTime.Now.Date;
                            row.Cells["colVendorQty"].Value = 0;
                            row.Cells["colPOQty"].Value = Convert.ToDecimal(dr["GRPOQty"]).ToString("###0.##");
                            row.Cells["colPOBALQty"].Value = Convert.ToDecimal(dr["GRPOBALQty"]).ToString("###0.##");                            
                        }
                        row.Cells["colLineNum"].Value = dr["LINENUM"];                       
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];                                                
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                        row.Cells["colReceivedQty"].Value = Convert.ToDecimal(dr["RECEIVEDQTY"]).ToString("###0.##");
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colYardTypeId"].Value = Convert.ToInt16(dr["YardTypeId"]) == -1 ? "" : dr["YardTypeId"];
                        row.Cells["colYardTypeDesc"].Value = dr["YARDTYPEDESC"];
                        row.Cells["colBargeId"].Value = Convert.ToInt16(dr["BargeId"]) == -1 ? "" : dr["BargeId"];
                        row.Cells["colBargeDesc"].Value = dr["BARGEDESC"];
                        row.Cells["colTransCode"].Value = dr["TransCode"];
                        row.Cells["colTransName"].Value = dr["TRANSNAME"];
                    }
                    this.btnSelectAll.Enabled = true;
                    this.btnClearAll.Enabled = true;
                    this.btnPost2SAP.Enabled = true;
                }
                else
                {
                    this.btnSelectAll.Enabled = false;
                    this.btnClearAll.Enabled = false;
                    this.btnPost2SAP.Enabled = false;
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

        private void CalculateSTLitres(int index)
        {
            try
            {
                objLabResults = objGeneralController.GetLabResults(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value), Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleDisDate"].Value));
                this.STDensity = objLabResults.STDensity;
                if (this.STDensity != 0)
                {
                    decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightKG"].Value), out this.NetWeight);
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

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in this.dgvGrpo.Rows)
                {
                    row.Cells[0].Value = true;
                }
                TotalSelected = dt.Rows.Count;
                this.lblSelected.Text = TotalSelected + " Record Selected Out Of " + dt.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in this.dgvGrpo.Rows)
                {
                    row.Cells[0].Value = false;
                }
                TotalSelected = 0;
                this.lblSelected.Text = TotalSelected + " Record Selected Out Of " + dt.Rows.Count;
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
