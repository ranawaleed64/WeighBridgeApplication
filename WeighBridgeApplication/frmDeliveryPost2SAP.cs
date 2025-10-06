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
using WBA;
using WBA.BEntities;
using WBA.Controller;
using Newtonsoft.Json;
using System.Reflection;

namespace WeighBridgeApplication
{
    public partial class frmDeliveryPost2SAP : Form
    {
        string strForm,strUomCode;
        private decimal factor = 1000m;
        private DeliveryController objDeliveryController;
        private GeneralController objGeneralController;
        private AuthenticationController objAController;
        private clsUomCodes objUomCode;
        private clsLabResults objLabResults;
        string SAPDocNum = "", Session,AuthType;
        private decimal GrossWeight;
        private decimal TareWeight, PostedWeight, perTon, TotalLog, StdNetWeight;
        private decimal NetWeight, SalesPrice, Density, STDensity, STLitres;
        private decimal SaleQty, InventoryQty;
        private DataTable dtSODetail;
        DataTable dt;
        private DataRow[] dra;
        private int SuccessfulRecord, UnSuccessfulRecord, TotalSelected;

        public frmDeliveryPost2SAP()
        {
            InitializeComponent();
            objDeliveryController = new DeliveryController();
            objGeneralController = new GeneralController();
            objAController = new AuthenticationController();
            objUomCode = new clsUomCodes();
        }
        public frmDeliveryPost2SAP(string strform)
        {
            InitializeComponent();
            this.strForm = strform;
            objDeliveryController = new DeliveryController();
            objGeneralController = new GeneralController();
            objAController = new AuthenticationController();
            objUomCode = new clsUomCodes();
            if (strform == "Delivery")
            {
                this.Text = "Post Delivery Data To SAP";
                this.AuthType = objAController.GetAuthenticationType("Post Delivery 2 SAP");
            }
            else
            {
                this.Text = "Post Return Data To SAP";
                this.AuthType = objAController.GetAuthenticationType("Post Return 2 SAP");
            }
        }

        private void frmDeliveryPost2SAP_Load(object sender, EventArgs e)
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
                this.colVehicleLoadDate.HeaderText = Resource.Vehicle + " " + Resource.DisDate;
                this.colVehicleLoadTime.HeaderText = Resource.Vehicle + " " + Resource.DisTime;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.btnSelectAll.Text = Resource.SelectAll;
                this.btnClearAll.Text = Resource.ClearAll;
                this.cmbSearchBy.SelectedIndex = 0;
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
        void SendRequest(string url, string method, string body,string docno)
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
                    if (!string.IsNullOrEmpty(result) && url == "Login" )
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        Session = (string)obj["SessionId"];
                    }
                    else if (!string.IsNullOrEmpty(result)  && (url == "DeliveryNotes" || url == "Invoices") && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objDeliveryController.UpdateDeliveryPostStatus(docno, "OK-" + SAPDocNum, SAPDocNum);
                        this.SuccessfulRecord += 1;
                    }
                    else if (!string.IsNullOrEmpty(result)  && url == "Returns" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        objDeliveryController.UpdateReturnPostStatus(docno, "OK-" + SAPDocNum);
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
                        //MessageBox.Show(result);
                        if (url == "DeliveryNotes" || url == "Invoices")
                        {
                            objDeliveryController.UpdateDeliveryPostStatus(docno, result,"0");
                            this.UnSuccessfulRecord += 1;
                            //MessageBox.Show(result);
                        }
                        else if (url == "Returns")
                        {
                            objDeliveryController.UpdateReturnPostStatus(docno, result);
                            MessageBox.Show(result);
                        }
                        /*
                        if (!string.IsNullOrEmpty(result) && !result.Contains("DocNum"))
                        {
                            Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                            string error = (string)obj["error"]["messgae"];
                            obj = Newtonsoft.Json.Linq.JObject.Parse(error);
                            string message = (string)obj["message"];
                            obj = Newtonsoft.Json.Linq.JObject.Parse(message);
                            string value = (string)obj["value"];
                            MessageBox.Show(result);
                            if (url == "DeliveryNotes")
                            {
                                objDeliveryController.UpdateDeliveryPostStatus(docno, result);
                                MessageBox.Show(result);
                            }
                            else if (url == "Returns")
                            {
                                objDeliveryController.UpdateReturnPostStatus(docno, result);
                                MessageBox.Show(result);
                            }
                        }*/

                    }
                }
                catch(Exception ex1)
                {

                }          
            }
        }        

        private void dgvGrpo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //if (e.ColumnIndex == 0)
                //{
                //    if (Convert.ToBoolean(dgvGrpo.CurrentCell.EditedFormattedValue) == true)
                //        this.TotalSelected = this.TotalSelected + 1;
                //    else
                //        this.TotalSelected = this.TotalSelected - 1;
                //    this.lblSelected.Text = TotalSelected + " Record Selected Out Of " + dt.Rows.Count;
                //}
                // Make sure it's the checkbox column
                if (e.ColumnIndex == 0 && e.RowIndex >= 0)
                {
                    
                    dgvGrpo.CommitEdit(DataGridViewDataErrorContexts.Commit);

                    
                    var currentDocNo = dgvGrpo.Rows[e.RowIndex].Cells["colDocNo"].Value?.ToString();

                    // Get the new checked state
                    bool isChecked = Convert.ToBoolean(dgvGrpo.Rows[e.RowIndex].Cells[0].Value);

                    // Apply the same check state to all rows with same DocNo
                    foreach (DataGridViewRow row in dgvGrpo.Rows)
                    {
                        if (row.IsNewRow) continue;

                        var rowDocNo = row.Cells["colDocNo"].Value?.ToString();
                        if (rowDocNo == currentDocNo)
                        {
                            row.Cells[0].Value = isChecked;
                        }
                    }

                    // Update count of selected rows
                    int selectedCount = dgvGrpo.Rows
                        .Cast<DataGridViewRow>()
                        .Count(r => !r.IsNewRow && Convert.ToBoolean(r.Cells[0].Value) == true);

                    this.TotalSelected = selectedCount;
                    this.lblSelected.Text = $"{TotalSelected} Record(s) Selected Out Of {dgvGrpo.Rows.Count}";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PrepareRequestBodyOrder(int index)
        {
            try
            {
                string body = "";
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightKG"].Value), out GrossWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightKG"].Value), out TareWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightKG"].Value), out NetWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStdNetWeight"].Value), out StdNetWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPerTon"].Value), out perTon);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTotalLog"].Value), out TotalLog);
                body = "{\"U_VehicleNo\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value) + "\",\"U_DriverName\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value) + "\"," + "\"U_DriverCNIC\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverCNIC"].Value) + "\",\"U_DriverTel\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverTel"].Value) + "\"," +
                         "\"U_DriverAddress\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverAdd"].Value) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\",\"U_StdNetWeight\":\"" + Convert.ToDouble(this.StdNetWeight) + "\"," +
                              "\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LogSupp\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLogSupp"].Value) + "\"," +
                              "\"U_LoadSupp\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLoadSupp"].Value) + "\",\"U_AppDoc\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\"}";

                return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string PrepareRequestBodyDelivery(int index)
        {
            try
            {
                string body = "";
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightKG"].Value), out GrossWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightKG"].Value), out TareWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightKG"].Value), out NetWeight);
                DateTime vdate = DateTime.MinValue;
                DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                string disdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
                dra = dtSODetail.Select("DocNo = " + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                string itemdetail = "";
                foreach (DataRow dr in dra)
                {
                    decimal.TryParse(Convert.ToString(dr["DISPATCHQty"]), out PostedWeight);
                    if (!string.IsNullOrEmpty(Convert.ToString(dr["ItemCode"])) && this.PostedWeight > 0)
                    {
                        itemdetail = itemdetail + "{\"ItemCode\":\"" + Convert.ToString(dr["ItemCode"]) + "\",\"WarehouseCode\":\"" + Convert.ToString(dr["WhsCode"]) + "\",\"Quantity\":\"" + PostedWeight + "\"," +
                        "\"BaseEntry\":\"" + Convert.ToInt32(dr["SODocEntry"]) + "\",\"BaseLine\":\"" + Convert.ToInt32(dr["LineNum"]) + "\",\"BaseType\":\"17\"," +
                        "\"U_Packer\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPackerId"].Value) + "\",\"U_Trnstyp\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colBargeDesc"].Value) + "\",\"U_Trnsprtr\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTransCode"].Value) + "\"," +
                         "\"U_WeghRef\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\",\"U_VehcleNo\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value) + "\"," +
                         "\"U_Driver\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value) + "\",\"U_Dcnic\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverCNIC"].Value) + "\"," +
                        "\"U_FrstWght\":\"" + Convert.ToDouble(TareWeight) + "\",\"U_ScndWght\":\"" + Convert.ToDouble(GrossWeight) + "\"},";
                    }
                }
                body = "{\"Series\":\"101\",\"CardCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colCardCode"].Value) + "\",\"DocDate\":\"" + disdate + "\"," +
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
        private string PrepareRequestBody(int index)
        {
            try
            {
                string body = "";
            Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightKG"].Value), out GrossWeight);
            Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightKG"].Value), out TareWeight);
            Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightKG"].Value), out NetWeight);
            Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStdNetWeight"].Value), out StdNetWeight);
            Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPerTon"].Value), out perTon);
            Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTotalLog"].Value), out TotalLog);
            string itemdetail = "";
            clsUomCodes objD = null;
            DataTable dtDetail = objDeliveryController.GetReturnDetailData(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
            foreach (DataRow dr in dtDetail.Rows)
            {
                decimal.TryParse(Convert.ToString(dr["POSTEDWEIGHT"]), out PostedWeight);
                if (!string.IsNullOrEmpty(Convert.ToString(dr["ItemCode"])) && this.PostedWeight > 0)
                {
                    if (objD == null)
                        objD = objDeliveryController.GetDeliveryUomDetail(Convert.ToString(dr["DELNO"]), Convert.ToString(dr["LineNum"]), Convert.ToString(dr["ItemCode"]));
                    itemdetail = itemdetail + " {\"ItemCode\":\"" + Convert.ToString(dr["ItemCode"]) + "\",\"WarehouseCode\":\"" + Convert.ToString(dr["WhsCode"]) + "\",\"Quantity\":\"" + Convert.ToDouble(this.PostedWeight) + "\"," +
                    "\"U_SubArea\":\"" + Convert.ToString(dr["SubArea"]) + "\",\"BaseEntry\":\"" + Convert.ToInt32(dr["DELDocEntry"]) + "\",\"BaseLine\":\"" + Convert.ToInt32(dr["LineNum"]) + "\",\"BaseType\":\"15\"},";
                }
            }
            DateTime vdate = DateTime.MinValue;
            DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
            string disdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
            vdate = DateTime.MinValue;
            DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
            string arrdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
            body = "{\"Series\":\"" + objD.Series + "\",\"BPL_IDAssignedToInvoice\":\"" + objD.Branch + "\",\"DocCurrency\":\"" + objD.DocCurr + "\",\"CardCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colCardCode"].Value) + "\",\"DocDate\":\"" + disdate + "\"," +
                          "\"U_VehicleNo\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value) + "\",\"U_DriverName\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value) + "\"," + "\"U_DriverCNIC\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverCNIC"].Value) + "\",\"U_DriverTel\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverTel"].Value) + "\"," +
                          "\"U_DriverAddress\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverAdd"].Value) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\",\"U_StdNetWeight\":\"" + Convert.ToDouble(this.StdNetWeight) + "\"," +
                          "\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LogSupp\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLogSupp"].Value) + "\"," +
                          "\"U_LoadSupp\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLoadSupp"].Value) + "\",\"U_AppDoc\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\"," +
               "\"DocumentLines\": [";

            itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
            body = body + itemdetail;

            return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            /*
            try
            {
                int series = 0;
                string BaseType = "";
                if (strForm == "Delivery")
                {
                    series = UserAuthorization.DeliverySeries;
                    BaseType = "17";
                }
                else
                {
                    series = UserAuthorization.ReturnSeries;
                    BaseType = "15";
                }
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightTons"].Value), out NetWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPostedWeight"].Value), out PostedWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDensity"].Value), out Density);
                this.SaleQty = this.PostedWeight;
                string strAddional = "";
                if (Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDENSITYCALCULATION"].Value) == "Y" && strUomCode == "Manual")
                {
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
                        decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colSalesPrice"].Value), out this.SalesPrice);
                        strAddional = "\"UnitPrice\":\"" + Convert.ToDouble(this.SalesPrice) + "\",\"UoMEntry\":\"-1\",\"MeasureUnit\":\"Manual\",\"UnitsOfMeasurment\":\"1\"," +
                        "\"InventoryQuantity\":\"" + Convert.ToDouble(this.InventoryQty) + "\",\"ChangeInventoryQuantityIndependently\":\"Y\",";
                    }
                }
                string status = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatus"].Value) == "Pending" ? "1" : "4";
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightTons"].Value), out GrossWeight);
                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightTons"].Value), out TareWeight);                
                string disdate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value).Year.ToString() + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value).Month.ToString().PadLeft(2, '0') + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value).Day.ToString().PadLeft(2, '0');
                string arrdate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value).Year.ToString() + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value).Month.ToString().PadLeft(2, '0') + Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value).Day.ToString().PadLeft(2, '0');
                string body = "{\"Series\":\""+series+"\",\"CardCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colCardCode"].Value) + "\",\"DocDate\":\"" + disdate + "\"," +
                               "\"U_AppDoc\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\",\"U_Calculation\":\"1\"," +
                    "\"DocumentLines\": " +
                    "[ {\"ItemCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value) + "\",\"WhsCode\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value) + "\",\"Quantity\":\"" + Convert.ToDouble(this.SaleQty) + "\"," +
                    "\"BaseEntry\":\"" + Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colSoDocEntry"].Value) + "\",\"BaseLine\":\"" + Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value) + "\",\"BaseType\":\""+BaseType+"\"," +
                    strAddional +
                    "\"U_VehicleNo\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value) + "\",\"U_DriverName\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value) + "\",\"U_ArrivalDate\":\"" + arrdate + "\"," +
                    "\"U_ArrivalTime\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrTime"].Value).Substring(0, 5) + "\",\"U_DispatchDate\":\"" + disdate + "\",\"U_DispatchTime\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadTime"].Value).Substring(0, 5) + "\"," +
                    "\"U_GrossWeight\":\"" + this.GrossWeight + "\"," +
                    "\"U_TareWeight\":\"" + TareWeight + "\",\"U_Status\":\"" + status + "\",\"U_Remarks1\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks1"].Value) + "\"," +
                    "\"U_Remarks2\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks2"].Value) + "\",\"U_StatusRemarks\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatusRemarks"].Value) + "\",\"U_WBNum\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + "\"," +
                    "\"U_SalesUom\":\"" + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colUomCode"].Value) + "\",\"U_Density\":\"" + Convert.ToDouble(this.Density) + "\"," +
                    "\"U_STDensity\":\"" + Convert.ToDouble(this.STDensity) + "\"," + "\"U_STLitres\":\"" + Convert.ToDouble(this.STLitres) + "\"," +
                    "\"U_Calculation\":\"1\"}]}";
                return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            */
        }
        private void Post2SAP()
        {
            try
            {
                int grpono;
                this.btnPost2SAP.Enabled = false;
                string FormType = "DeliveryNotes";
                if(this.strForm == "Delivery")
                    FormType = "DeliveryNotes";
                else
                    FormType = "Returns";
                string Type = UserAuthorization.PostMethod;
                if (Type == "ServiceLayer")
                {
                    string lDocNo = "";
                    for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                    {
                        if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                        {
                            lDocNo = lDocNo + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value) + ",";
                        }
                    }
                    lDocNo = lDocNo + "0";
                    dtSODetail = objDeliveryController.GetDeliveryDetailDataMultiple(lDocNo);
                    SuccessfulRecord = 0; UnSuccessfulRecord = 0;
                    string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                    SendRequest("Login", "POST", body,"");
                    Inventory_MODELS objIssueMod = new Inventory_MODELS();
                    List<DocumentlineGI> lisIssue = new List<DocumentlineGI>();
                    List<string> lisDoc = new List<string>();
                    DateTime vdate = DateTime.MinValue;
                    //for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                    //{
                    //    if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                    //    {


                    //        DateTime.TryParseExact(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);
                    //        string disdate = vdate.Year.ToString() + vdate.Month.ToString().PadLeft(2, '0') + vdate.Day.ToString().PadLeft(2, '0');
                    //        dra = dtSODetail.Select("DocNo = " + Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                    //        lisDoc.Add(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));


                    //        if (this.strForm == "Delivery")
                    //        {
                    //            body = PrepareRequestBodyDelivery(index);
                    //            //SendRequest("DeliveryNotes", "POST", body, Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));



                    //        }
                    //        else
                    //        {
                    //            //body = PrepareRequestBody(index);
                    //            //SendRequest(FormType, "POST", body, Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value));
                    //        }                               
                    //    }
                    //}


                    // make sure latest checkbox click is committed
                    dgvGrpo.EndEdit();
                    dgvGrpo.CommitEdit(DataGridViewDataErrorContexts.Commit);

                    var handledDocNos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    for (int i = 0; i < dgvGrpo.Rows.Count; i++)
                    {
                        var row = dgvGrpo.Rows[i];
                        if (row.IsNewRow) continue;

                        bool isChecked = Convert.ToBoolean(row.Cells["colSelect"].Value ?? false);
                        if (!isChecked) continue;

                        string docNo = Convert.ToString(row.Cells["colDocNo"].Value)?.Trim();
                        if (string.IsNullOrEmpty(docNo)) continue;

                        if (!handledDocNos.Add(docNo)) continue;

                        DateTime.TryParseExact(
                            Convert.ToString(row.Cells["colVehicleLoadDate"].Value),
                            "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out vdate);

                        string disdate = $"{vdate:yyyyMM/dd}".Replace("/", ""); 

                        
                        dra = dtSODetail.Select("DocNo = " + docNo);
                        lisDoc.Add(docNo);

                        if (this.strForm == "Delivery")
                        {
                            body = PrepareRequestBodyDelivery(i);
                             SendRequest("DeliveryNotes", "POST", body, docNo);

                            DataTable dtw = objDeliveryController.GetWeight(docNo);
                            string WhsCode = Convert.ToString(this.dgvGrpo.Rows[i].Cells["whsCode"].Value);

                            if (!string.IsNullOrEmpty(WhsCode) && dtw.Rows.Count > 0)
                            {

                                string result = string.Join(",", lisDoc.Select(v => $"'{v}'"));
                                //DataTable dt = objDeliveryController.GetDetailIssue(result);
                                objIssueMod.DocDate = vdate;
                                objIssueMod.TaxDate = vdate;
                                objIssueMod.U_AgainstReq = "No";
                                objIssueMod.JournalMemo = "System generated goods Issue against promition.";

                                foreach (DataRow dr in dtw.Rows)
                                {
                                    DocumentlineGI objDocLine = new DocumentlineGI();
                                    objDocLine.ItemCode = Convert.ToString(dr["ITEMCODE"]);
                                    objDocLine.U_EmpID = "120";
                                    objDocLine.Quantity = Convert.ToDouble(dr["PROMWEIGHT"]);
                                    objDocLine.CostingCode = "DPT-0022";
                                    objDocLine.WarehouseCode = WhsCode;
                                    objDocLine.AccountCode = "5020103003";
                                    lisIssue.Add(objDocLine);
                                }
                                objIssueMod.DocumentLines = lisIssue;
                                if (lisIssue.Count > 0)
                                {
                                    string json = JsonConvert.SerializeObject(objIssueMod);
                                    SendRequest("InventoryGenExits", "POST", json, "");
                                }

                            }
                        }
                        else
                        {
                            // body = PrepareRequestBody(i);
                            // SendRequest(FormType, "POST", body, docNo);
                        }
                    }



                    SendRequest("Logout", "POST", "","");
                    MessageBox.Show("Successfully Processed : " + SuccessfulRecord + " and Not Processed : " + this.UnSuccessfulRecord);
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
                        MessageBox.Show(Message);
                    }
                    else
                    {
                        SAPbobsCOM.Documents grpo;
                        if (this.strForm == "Delivery")
                        {
                            grpo = companyObject.GetBusinessObject(BoObjectTypes.oDeliveryNotes);
                            grpo.Series = UserAuthorization.DeliverySeries;
                        }
                        else
                        {
                            grpo = companyObject.GetBusinessObject(BoObjectTypes.oReturns);
                            grpo.Series = UserAuthorization.ReturnSeries;
                        }
                        for (int index = 0; index < dgvGrpo.Rows.Count; index++)
                        {
                            if (Convert.ToBoolean(this.dgvGrpo.Rows[index].Cells["colSelect"].Value) == true)
                            {
                                if (this.strForm == "Delivery")
                                {
                                    this.strUomCode = objDeliveryController.GetUomCode(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colSONo"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value));
                                    objUomCode = objDeliveryController.GetUomDetail(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colSONo"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value));
                                }
                                else
                                {
                                    this.strUomCode = objDeliveryController.GetDeliveryUomCode(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colSONo"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value));
                                    objUomCode = objDeliveryController.GetDeliveryUomDetail(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colSONo"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value), Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value));
                                }
                                grpo.DocDate = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value);
                                grpo.CardCode = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colCardCode"].Value);
                                grpo.UserFields.Fields.Item("U_AppDoc").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value);
                                grpo.UserFields.Fields.Item("U_Calculation").Value = "1";
                                grpo.Lines.ItemCode = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colItemCode"].Value);
                                grpo.Lines.WarehouseCode = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colWhsCode"].Value);
                                decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colPostedWeight"].Value), out PostedWeight);
                                Decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colNetWeightTons"].Value), out this.NetWeight);
                                this.SaleQty = this.PostedWeight;
                                grpo.Lines.BaseEntry = Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colSoDocEntry"].Value);
                                grpo.Lines.BaseLine = Convert.ToInt32(this.dgvGrpo.Rows[index].Cells["colLineNum"].Value);
                                if (this.strForm == "Delivery")
                                {
                                    grpo.Lines.BaseType = 17;
                                }
                                else
                                    grpo.Lines.BaseType = 15;

                                if (Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDENSITYCALCULATION"].Value) == "Y" && strUomCode == "Manual")
                                {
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
                                        grpo.Lines.UoMEntry = -1;
                                        grpo.Lines.MeasureUnit = "Manual";
                                        grpo.Lines.UnitsOfMeasurment = 1;
                                        grpo.Lines.ChangeInventoryQuantityIndependently = BoYesNoEnum.tYES;
                                        grpo.Lines.InventoryQuantity = Convert.ToDouble(this.InventoryQty);
                                        Decimal.TryParse(Convert.ToString(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colSalesPrice"].Value)), out this.SalesPrice);
                                        grpo.Lines.Price = Convert.ToDouble(this.SalesPrice);
                                    }
                                }
                                grpo.Lines.Quantity = Convert.ToDouble(this.SaleQty);
                                grpo.Lines.UserFields.Fields.Item("U_VehicleNo").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleNo"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_DriverName").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDriverName"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_ArrivalDate").Value = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleArrDate"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_ArrivalTime").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleArrTime"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_DispatchDate").Value = Convert.ToDateTime(this.dgvGrpo.Rows[index].Cells["colVehicleLoadDate"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_DispatchTime").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colVehicleLoadTime"].Value);
                                decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colGrossWeightTons"].Value), out GrossWeight);
                                grpo.Lines.UserFields.Fields.Item("U_GrossWeight").Value = Convert.ToDouble(GrossWeight);
                                decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colTareWeightTons"].Value), out TareWeight);
                                grpo.Lines.UserFields.Fields.Item("U_TareWeight").Value = Convert.ToDouble(TareWeight);
                                grpo.Lines.UserFields.Fields.Item("U_Status").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatus"].Value) == "Pending" ? "1" : "4";
                                grpo.Lines.UserFields.Fields.Item("U_Remarks1").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks1"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_Remarks2").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colRemarks2"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_StatusRemarks").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colStatusRemarks"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_WBNum").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value);
                                grpo.Lines.UserFields.Fields.Item("U_SalesUom").Value = Convert.ToString(this.dgvGrpo.Rows[index].Cells["colUomCode"].Value);
                                decimal.TryParse(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDensity"].Value), out this.Density);
                                grpo.Lines.UserFields.Fields.Item("U_Density").Value = Convert.ToDouble(this.Density);
                                grpo.Lines.UserFields.Fields.Item("U_STDensity").Value = Convert.ToDouble(this.STDensity);
                                grpo.Lines.UserFields.Fields.Item("U_STLitres").Value = Convert.ToDouble(this.STLitres);
                                grpo.Lines.UserFields.Fields.Item("U_Calculation").Value = "1";
                                grpono = grpo.Add();
                                if (grpono != 0)
                                {
                                    string Message = companyObject.GetLastErrorDescription();
                                    if (this.strForm == "Delivery")
                                        objDeliveryController.UpdateDeliveryPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message,"0");
                                    else
                                        objDeliveryController.UpdateReturnPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), Message);
                                }
                                else
                                {
                                    if (this.strForm == "Delivery")
                                        objDeliveryController.UpdateDeliveryPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), "OK","0");
                                    else
                                        objDeliveryController.UpdateReturnPostStatus(Convert.ToString(this.dgvGrpo.Rows[index].Cells["colDocNo"].Value), "OK");
                                }
                            }
                        }
                    }
                }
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
            int i = 0;
            try
            {
                if (this.cmbSearchBy.Text == Resource.DocNo)
                    SearchBy = "DOCNO";
                else if (this.cmbSearchBy.Text == Resource.SONo && strForm == "Delivery")
                    SearchBy = "SONO";
                else if (this.cmbSearchBy.Text == Resource.DeliveryNo && strForm == "Return")
                    SearchBy = "DELNO";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ITEMNAME";
                else if (this.cmbSearchBy.Text == Resource.CustName)
                    SearchBy = "CARDNAME";
                else if (this.cmbSearchBy.Text == Resource.VehicleNo)
                    SearchBy = "VEHICLENO";
                else if (this.cmbSearchBy.Text == Resource.DriverName)
                    SearchBy = "DRIVERNAME";
                else if (this.cmbSearchBy.Text == "DocDate")
                    SearchBy = "CONVERT(varchar(10), DocDate, 103)";
                else if (this.cmbSearchBy.Text == "2ndWeight Date")
                    SearchBy = "CONVERT(varchar(10), VEHICLELOADDATE, 103)";
                dt = objDeliveryController.GetUnpostedData(strForm, Search, SearchBy);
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
                        row.Cells["colSoNo"].Value = dr["SONO"];                        
                        row.Cells["colDocDate"].Value = Convert.ToDateTime(dr["DOCDATE"]).ToString("dd/MM/yyyy");
                            row.Cells["colVehicleArrDate"].Value = Convert.ToDateTime(dr["VEHICLEARRDATE"]).ToString("dd/MM/yyyy");
                        if (this.strForm == "Delivery")
                        {
                            row.Cells["colVehicleLoadDate"].Value = Convert.ToDateTime(dr["VEHICLELOADDATE"]).ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            row.Cells["colVehicleLoadDate"].Value = Convert.ToDateTime(dr["VEHICLEDISDATE"]).ToString("dd/MM/yyyy");
                        }
                        row.Cells["colScale"].Value = dr["SCALE"];
                        row.Cells["colStatus"].Value = dr["STATUS"];
                        row.Cells["colCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colCardName"].Value = dr["CARDNAME"]; 
                        row.Cells["colVehicleNo"].Value = dr["VEHICLENO"]; 
                        //row.Cells["whsCode"].Value = dr["DfltWhs"]; 
                        row.Cells["colDriverName"].Value = dr["DRIVERNAME"]; 
                        row.Cells["colDriverCNIC"].Value = dr["DRIVERCNIC"];   
                        row.Cells["colVehicleArrTime"].Value = dr["VEHICLEARRTIME"];                       
                        row.Cells["colRemarks1"].Value = dr["Remarks1"];
                        row.Cells["colRemarks2"].Value = dr["Remarks2"];
                        row.Cells["colStatusRemarks"].Value = dr["StatusRemarks"];
                        if (this.strForm == "Delivery")
                        {                                                       
                            row.Cells["colVehicleLoadTime"].Value = dr["VEHICLELOADTIME"];
                        }
                        else
                        {                                                     
                            row.Cells["colVehicleLoadTime"].Value = dr["VEHICLEDISTIME"];
                        }
                        //Change by waleed

                        //row.Cells["colLoadQty"].Value = Convert.ToDecimal(dr["LoadQty"]).ToString("###0.##");
                        row.Cells["colLoadQty"].Value = Convert.ToDecimal(dr["ChildLoad"]).ToString("###0.##");  
                        row.Cells["colPromWeight"].Value = Convert.ToDecimal(dr["rowPromWeigh"]).ToString("###0.##");
                        row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["GROSSWEIGHT"]).ToString("###0.##");
                        //row.Cells["colGrossWeightKG"].Value = Convert.ToDecimal(dr["ChildGrossWeight"]).ToString("###0.##");
                        row.Cells["colGrossWeightTons"].Value = (Convert.ToDecimal(dr["GROSSWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["TAREWEIGHT"]).ToString("###0.##");
                        //row.Cells["colTareWeightKG"].Value = Convert.ToDecimal(dr["childTareWeight"]).ToString("###0.##");
                        row.Cells["colTareWeightTons"].Value = (Convert.ToDecimal(dr["TAREWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["NETWEIGHT"]).ToString("###0.##");
                        //row.Cells["colNetWeightKG"].Value = Convert.ToDecimal(dr["ChildNetweight"]).ToString("###0.##");
                        row.Cells["colNetWeightTons"].Value = (Convert.ToDecimal(dr["NETWEIGHT"]) / this.factor).ToString("###0.##");
                        row.Cells["colItemCode"].Value = dr["ItemCode"];
                        row.Cells["colItemName"].Value = dr["ItemName"];
                        row.Cells["colPackerId"].Value = Convert.ToInt16(dr["PackerId"]) == -1 ? "" : dr["PackerId"];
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

                dgvGrpo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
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
                foreach (DataGridViewRow row in dgvGrpo.Rows)
                {
                    if (row.IsNewRow) continue;

                    // Get values safely
                    decimal promWeight = 0;
                    string whsCode = Convert.ToString(row.Cells["whsCode"]?.Value)?.Trim();

                    decimal.TryParse(Convert.ToString(row.Cells["colPromWeight"]?.Value), out promWeight);

                    if (promWeight > 0 && string.IsNullOrEmpty(whsCode) && Convert.ToBoolean(row.Cells["colSelect"]?.Value) == true)
                    {
                        int lineNo = row.Index + 1; 
                        MessageBox.Show(
                            $"Line {lineNo}: Kindly add Warehouse (WhsCode) before posting.",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        dgvGrpo.CurrentCell = row.Cells["whsCode"]; // focus the missing cell
                        dgvGrpo.BeginEdit(true);
                        return false; // stop further posting
                    }
                }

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
