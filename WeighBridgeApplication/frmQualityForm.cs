using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
    public partial class frmQualityForm : Form
    {
        private GoodsReceiptPOController objGRPOController;
        private AuthenticationController objAController;
        private DataTable dtAllParameters,dt;
        private string mode, path, Session,Result,Action;
        private decimal FirstWeight, Exp2ndWeight, SampleQty, NetWeight,Deduction;
        private decimal Qty, ExpectedSecondWt, perTon, TotalLog, WheatLoadedTon, CustomFee, TestFee;
        private decimal TareWeight,GrossWeight;
        private string allowedCharacterSet = "1234567890.\b", AuthType, SAPDocNum;
        private Int32 Id_Col;
        public frmQualityForm()
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
            objAController = new AuthenticationController();
        }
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
        private void ClearFields()
        {
            try
            {
                this.txtDocNo.Text = "";
                this.txtDocNo.Tag = "";
                this.dtpDocDate.Value = DateTime.Today;
                this.txtPOEntry.Tag = "";
                this.txtPOEntry.Text = "";
                this.txtPONo.Text = "";
                this.txtPONo.Tag = "";
                this.txtItemCode.Text = "";
                this.txtItemName.Text = "";
                this.txtWhsCode.Text = "";
                this.txtWhsName.Text = "";
                this.txtSampleQty.Text = "";
                this.txtFirstWeight.Text = "";
                this.txtExp2ndWeight.Text = "";
                this.txtNetWeight.Text = "";
                this.lblStatus.Text = "";
                this.txtSAPNo.Text = "";
                this.txtSAPNo.Tag = "";
                this.txtBranch.Text = "";
                this.txtVehicleNo.Text = "";
                this.txtDeduction.Text = "";
                this.txtSAPGRPONo.Text = "";
                this.Action = "";
                this.Result = "";
                dt = null;
                this.dgvParameter.Rows.Clear();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void LockFields()
        {
            try
            {
                this.txtDocNo.Enabled = false;
                this.btnGRPOList.Enabled = (this.mode == "New" || this.mode == "Save");
                this.dtpDocDate.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.txtSampleQty.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.txtRemarks.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.txtExp2ndWeight.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.txtDeduction.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.btnNew.Enabled = (mode == "Save") && this.AuthType == "FA";
                this.btnEdit.Enabled = (mode == "Save" && (string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag)) || UserAuthorization.ChangeQC== "Yes"));
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.btnCancel.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.btnPrint.Enabled = mode == "Save";
                this.btnPrintPre.Enabled = mode == "Save";
                this.btnChangeLog.Enabled = mode == "Save";
                this.btnPost2SAP.Enabled = (mode == "Save" && !string.IsNullOrEmpty(Convert.ToString(this.lblStatus.Text))) && 
                    string.IsNullOrEmpty(Convert.ToString(this.txtSAPNo.Text)) && this.AuthType == "FA";
                this.btnAccepted.Enabled = (mode == "Save" && string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag))) && this.AuthType == "FA";
                this.btnRejectd.Enabled = (mode == "Save" && string.IsNullOrEmpty(Convert.ToString(this.txtDocNo.Tag))) && this.AuthType == "FA";
                this.dgvParameter.Enabled = (this.mode == "New" || this.mode == "Edit") && this.AuthType == "FA";
                this.btnUpdateWhsCode.Enabled = mode == "Save" && (string.IsNullOrEmpty(Convert.ToString(this.txtSAPGRPONo.Text)) || Convert.ToString(this.txtSAPGRPONo.Text) == "0") 
                    && this.AuthType == "FA" && Convert.ToString(this.txtSAPNo.Text) != "0" && Convert.ToString(this.txtSAPNo.Text) != "";
                this.btnWhsList.Enabled = (this.mode == "New" || this.mode == "Edit" || 
                    (this.mode == "Save" && !string.IsNullOrEmpty(Convert.ToString(this.txtSAPNo.Text)) && Convert.ToString(this.txtSAPNo.Text)  != "0" 
                    && (string.IsNullOrEmpty(Convert.ToString(this.txtSAPGRPONo.Text)) || Convert.ToString(this.txtSAPGRPONo.Text) == "0")))  
                    && this.AuthType == "FA";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateAllParameters()
        {
            try
            {
                this.dtAllParameters = objGRPOController.GetActiveParameters();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateGridViewParameters(int RowIndex)
        {
            try
            {
                if (this.dtAllParameters != null && this.dtAllParameters.Rows.Count > 0)
                {
                    DataGridViewComboBoxCell cmbParam = (DataGridViewComboBoxCell)dgvParameter.Rows[RowIndex].Cells["colParamName"];
                    cmbParam.DisplayMember = "PARAMNAME";
                    cmbParam.ValueMember = "PARAMCODE";
                    cmbParam.DataSource = dtAllParameters;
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
                bool detailex = false;
                if (string.IsNullOrEmpty(this.txtDocNo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Doc No can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtPONo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " PO No can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtItemCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Item Code can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtItemName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Item Name can''t be blank \n";
                    Counter++;
                }
                foreach (DataGridViewRow row in this.dgvParameter.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["colParamName"].Value)))
                    {
                        detailex = true;
                        break;
                    }
                }
                if (detailex == false)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Detail is missing \n";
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
        private void frmQualityForm_Load(object sender, EventArgs e)
        {
            try
            {
                path = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                PopulateAllParameters();
                PopulateGridViewParameters(0);
                this.AuthType = objAController.GetAuthenticationType("Quality Form");
                this.mode = "New";
                LockFields();
                this.btnGRPOList.Focus();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private clsParameterMasterM PopulateObject()
        {
            try
            {
                clsParameterMasterM objParamMasterM = new clsParameterMasterM();
                clsParameterMasterD objParamMasterD = null;
                objParamMasterM.DocNO = this.txtDocNo.Text;
                objParamMasterM.DocDate = this.dtpDocDate.Value.Date;
                objParamMasterM.ItemCode = this.txtItemCode.Text;
                objParamMasterM.WhsCode = this.txtWhsCode.Text;
                objParamMasterM.Remarks = this.txtRemarks.Text;
                decimal.TryParse(this.txtSampleQty.Text, out this.SampleQty);
                decimal.TryParse(this.txtFirstWeight.Text, out this.FirstWeight);
                decimal.TryParse(this.txtExp2ndWeight.Text, out this.Exp2ndWeight);
                decimal.TryParse(this.txtNetWeight.Text, out this.NetWeight);
                decimal.TryParse(this.txtDeduction.Text, out this.Deduction);
                objParamMasterM.SampleQty = this.SampleQty;
                objParamMasterM.FirstWeight = this.FirstWeight;
                objParamMasterM.Exp2ndWeight = this.Exp2ndWeight;
                objParamMasterM.NetWeight = this.NetWeight;
                objParamMasterM.QCDeduction = this.Deduction;
                List<clsParameterMasterD> lstParamMasterD = new List<clsParameterMasterD>();
                foreach (DataGridViewRow row in this.dgvParameter.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["colParamName"].Value)))
                    {
                        objParamMasterD = new clsParameterMasterD();
                        objParamMasterD.ParamCode = Convert.ToString(row.Cells["colParamName"].Value);
                        objParamMasterD.MinValue = Convert.ToString(row.Cells["colMinValue"].Value);
                        objParamMasterD.MaxValue = Convert.ToString(row.Cells["colMaxValue"].Value);
                        objParamMasterD.StdValue = Convert.ToString(row.Cells["colStdValue"].Value);
                        objParamMasterD.Result = Convert.ToString(row.Cells["colResult"].Value);
                        objParamMasterD.Remarks = Convert.ToString(row.Cells["colRemarks"].Value);
                        Int32.TryParse(Convert.ToString(row.Cells["colId_Col"].Value), out Id_Col);
                        objParamMasterD.Id_Col = Id_Col;
                        lstParamMasterD.Add(objParamMasterD);
                    }
                }
                objParamMasterM.Lst = lstParamMasterD;
                return objParamMasterM;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void dgvParameter_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                PopulateGridViewParameters(e.RowIndex);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintPre_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.QCLayout;
                objWBAReports.DocNo = Convert.ToInt32(this.txtDocNo.Text);
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnUpdateWhsCode_Click(object sender, EventArgs e)
        {
            try
            {
                objGRPOController.UpdateWarehouse(this.txtDocNo.Text, this.txtWhsCode.Text);
                this.btnWhsList.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnWhsList_Click(object sender, EventArgs e)
        {
            try
            {
                frmWhsList frmWhsList = new frmWhsList(Convert.ToString(this.txtPOEntry.Tag));
                frmWhsList.ShowDialog(this);
                if (!string.IsNullOrEmpty(frmWhsList.vWhsCode))
                {
                    this.txtWhsCode.Text = frmWhsList.vWhsCode;
                    this.txtWhsName.Text = frmWhsList.vWhsName;
                    this.txtSampleQty.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void SendRequest(string url, string method, string body,string status)
        {
            try
            {
                this.SAPDocNum = "";
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://" + UserAuthorization.IP + ":50000/b1s/v1/" + url);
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
                    //else if (url.Contains("PurchaseOrders") && string.IsNullOrEmpty(result))
                    //{                        
                    //    if(!string.IsNullOrEmpty(status))
                    //    {
                            
                    //    }
                    //}
                    else if (!string.IsNullOrEmpty(result) && url == "OWBAQCF" && result.Contains("DocNum"))
                    {
                        Newtonsoft.Json.Linq.JObject obj = Newtonsoft.Json.Linq.JObject.Parse(result);
                        SAPDocNum = (string)obj["DocNum"];
                        this.txtSAPNo.Tag = (string)obj["DocEntry"];
                        this.txtSAPNo.Text = SAPDocNum;
                        objGRPOController.UpdateQualityStatus(this.txtDocNo.Text, Action);
                        this.lblStatus.Text = Action;
                        if (Action == "Approve")
                            this.lblStatus.ForeColor = Color.Green;
                        else
                            this.lblStatus.ForeColor = Color.Red;
                        this.txtDocNo.Tag = Action;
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
            }
        }

        private void btnChangeLog_Click(object sender, EventArgs e)
        {
            try
            {
                frmChangeLog frmChangeLog = new frmChangeLog("QualityForm", this.txtDocNo.Text);
                frmChangeLog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPost2SAP_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Sure you want to Post Data", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Post2SAP("");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGRPOList_Click(object sender, EventArgs e)
        {
            try
            {
                frmGRPOList frmGRPOList = new frmGRPOList("QualityForm");
                frmGRPOList.ShowDialog(this);
                if (frmGRPOList.vDocNo != 0)
                {
                    ClearFields();
                    this.txtDocNo.Text = frmGRPOList.vDocNo.ToString();
                    //this.txtDocNo.Tag = this.txtDocNo.Text;
                    PopulateFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFields()
        {
            try
            {
                dt = objGRPOController.GetGRPODATAByDocNo(this.txtDocNo.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    this.txtSAPNo.Tag = Convert.ToString(dt.Rows[0]["SAPQCENTRY"]);
                    this.txtSAPNo.Text = Convert.ToString(dt.Rows[0]["SAPQCNUM"]);
                    this.dtpDocDate.Value = Convert.ToDateTime(dt.Rows[0]["DOCDATE"]);
                    this.txtPONo.Text = Convert.ToString(dt.Rows[0]["PONO"]);
                    this.txtPONo.Tag = Convert.ToString(dt.Rows[0]["LINENUM"]);
                    this.txtPOEntry.Text = Convert.ToString(dt.Rows[0]["PODOCENTRY"]);
                    this.txtPOEntry.Tag = Convert.ToString(dt.Rows[0]["BPLID"]);
                    this.txtItemCode.Text = Convert.ToString(dt.Rows[0]["ITEMCODE"]);
                    this.txtItemName.Text = Convert.ToString(dt.Rows[0]["ITEMNAME"]);
                    this.txtWhsCode.Text = Convert.ToString(dt.Rows[0]["WHSCODE"]);
                    this.txtWhsName.Text = Convert.ToString(dt.Rows[0]["WHSNAME"]);
                    this.txtVehicleNo.Text = Convert.ToString(dt.Rows[0]["VEHICLENO"]);
                    if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["SAPNO"])) || Convert.ToString(dt.Rows[0]["SAPNO"]) == "0")
                        this.txtSAPGRPONo.Text = "";
                    else
                        this.txtSAPGRPONo.Text = Convert.ToString(dt.Rows[0]["SAPNO"]);
                    this.txtBranch.Text = Convert.ToString(dt.Rows[0]["BPLNAME"]);
                    this.txtFirstWeight.Text = Convert.ToDecimal(dt.Rows[0]["GROSSWEIGHT"]).ToString("###0.##");
                    clsParameterMasterM objPM = objGRPOController.GetQualityData(this.txtDocNo.Text);
                    if (objPM != null)
                    {
                        this.txtDocNo.Tag = objPM.Status;
                        this.lblStatus.Text = objPM.Status;
                        if (objPM.Status == "Approve")
                            lblStatus.ForeColor = Color.Green;
                        else
                            lblStatus.ForeColor = Color.Red;
                        this.dtpDocDate.Value = objPM.DocDate;
                        this.txtRemarks.Text = objPM.Remarks;
                        this.txtSampleQty.Text = objPM.SampleQty.ToString("#,##0.##");
                        this.txtFirstWeight.Text = objPM.FirstWeight.ToString("#,##0.##");
                        this.txtExp2ndWeight.Text = objPM.Exp2ndWeight.ToString("#,##0.##");
                        this.txtNetWeight.Text = objPM.NetWeight.ToString("#,##0.##");
                        this.txtDeduction.Text = objPM.QCDeduction.ToString("#,##0.##");
                        int i = 0;
                        if (objPM.Lst != null && objPM.Lst.Count > 0)
                        {
                            this.dgvParameter.Rows.Clear();
                            this.dgvParameter.Rows.Add(objPM.Lst.Count);
                            foreach (clsParameterMasterD d in objPM.Lst)
                            {
                                PopulateGridViewParameters(i);
                                this.dgvParameter["colLineNum", i].Value = d.LineNum;
                                this.dgvParameter["colParamName", i].Value = d.ParamCode;
                                this.dgvParameter["colMinValue", i].Value = d.MinValue;
                                this.dgvParameter["colMaxValue", i].Value = d.MaxValue;
                                this.dgvParameter["colStdValue", i].Value = d.StdValue;
                                this.dgvParameter["colResult", i].Value = d.Result;
                                this.dgvParameter["colRemarks", i].Value = d.Remarks;
                                this.dgvParameter["colId_Col", i].Value = d.Id_Col;
                                i = i + 1;
                            }
                        }
                        this.mode = "Save";
                        LockFields();
                    }
                    else
                    {
                        clsParameterMasterM objParammasterM = objGRPOController.GetParameterMasterData(this.txtItemCode.Text);
                        if (objParammasterM != null)
                        {
                            int i = 0;
                            if (objParammasterM.Lst != null && objParammasterM.Lst.Count > 0)
                            {
                                this.dgvParameter.Rows.Clear();
                                this.dgvParameter.Rows.Add(objParammasterM.Lst.Count);
                                foreach (clsParameterMasterD d in objParammasterM.Lst)
                                {
                                    PopulateGridViewParameters(i);
                                    this.dgvParameter["colParamName", i].Value = d.ParamCode;
                                    this.dgvParameter["colMinValue", i].Value = d.MinValue;
                                    this.dgvParameter["colMaxValue", i].Value = d.MaxValue;
                                    this.dgvParameter["colStdValue", i].Value = d.StdValue;
                                    this.dgvParameter["colResult", i].Value = d.Result;
                                    i = i + 1;
                                }
                            }
                        }
                        this.mode = "New";
                        LockFields();
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        private void txtSampleQty_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtExp2ndWeight_KeyPress(object sender, KeyPressEventArgs e)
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

        private string PrepareRequestBody(string status)
        {
            try
            {
                string body = "";
                string itemdetail = "";
                if (!string.IsNullOrEmpty(status))
                {
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["GROSSWEIGHT"]), out GrossWeight);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["TAREWEIGHT"]), out TareWeight);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["NETWEIGHT"]), out NetWeight);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["EXP2WEIGHT"]), out ExpectedSecondWt);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["PERTONLOG"]), out perTon);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["TOTALLOG"]), out TotalLog);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["WHEATLOADEDTON"]), out WheatLoadedTon);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["CUSTOMFEE"]), out CustomFee);
                    Decimal.TryParse(Convert.ToString(dt.Rows[0]["TESTFEE"]), out TestFee);
                    decimal.TryParse(this.txtDeduction.Text, out Deduction);
                    int QCNo = 0;
                    int.TryParse(Convert.ToString(txtSAPNo.Tag), out QCNo);

                    body = "{\"U_AppDoc\":\"" + this.txtDocNo.Text + "\",\"U_VehicleNo\":\"" + Convert.ToString(dt.Rows[0]["VEHICLENO"]) + "\",\"U_DriverName\":\"" + Convert.ToString(dt.Rows[0]["DRIVERNAME"]) + "\"," + "\"U_DriverCNIC\":\"" + Convert.ToString(dt.Rows[0]["DRIVERCNIC"]) + "\",\"U_DriverTel\":\"" + Convert.ToString(dt.Rows[0]["DRIVERTEL"]) + "\"," +
                                   "\"U_DriverAddress\":\"" + Convert.ToString(dt.Rows[0]["DRIVERADD"]) + "\",\"U_1stWeight\":\"" + Convert.ToDouble(this.GrossWeight) + "\"," + "\"U_2ndWeight\":\"" + Convert.ToDouble(this.TareWeight) + "\",\"U_Exp2ndWeight\":\"" + Convert.ToDouble(this.ExpectedSecondWt) + "\"," +
                                   "\"U_ManifestNo\":\"" + Convert.ToString(dt.Rows[0]["MANIFESTNO"]) + "\",\"U_PerTon\":\"" + Convert.ToDouble(this.perTon) + "\"," + "\"U_TotalLog\":\"" + Convert.ToDouble(this.TotalLog) + "\",\"U_LoadedTon\":\"" + Convert.ToDouble(this.WheatLoadedTon) + "\",\"U_FarmerIsDriver\":\"" + Convert.ToString(dt.Rows[0]["FARMERISDRIVER"]) + "\"," +
                                   "\"U_CustomFee\":\"" + Convert.ToDouble(this.CustomFee) + "\",\"U_TestFee\":\"" + Convert.ToDouble(this.TestFee) + "\"," + "\"U_TestInvNo\":\"" + Convert.ToString(dt.Rows[0]["TESTINVNO"]) + "\","+
                                   "\"DocumentLines\": " +
                                   "[ {\"ItemCode\":\"" + this.txtItemCode.Text + "\",\"LineNum\":\"" + Convert.ToInt32(this.txtPONo.Tag) + "\",\"U_Deduction\":\"" + Deduction + "\",\"U_WBAQCNo\":\"" + QCNo + "\"}]}";
                }
                else
                {
                    string date = this.dtpDocDate.Value.Date.Year.ToString() + this.dtpDocDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpDocDate.Value.Date.Day.ToString().PadLeft(2, '0');
                    Decimal.TryParse(this.txtSampleQty.Text, out SampleQty);
                    Decimal.TryParse(this.txtFirstWeight.Text, out FirstWeight);
                    Decimal.TryParse(this.txtExp2ndWeight.Text, out ExpectedSecondWt);
                    Decimal.TryParse(this.txtNetWeight.Text, out NetWeight);
                    Decimal.TryParse(this.txtDeduction.Text, out Deduction);

                    foreach (DataGridViewRow dr in this.dgvParameter.Rows)
                    {                        
                        string arstatus = string.IsNullOrEmpty(Convert.ToString(dr.Cells["colResult"].Value)) ? "Pass" : Convert.ToString(dr.Cells["colResult"].Value);
                        if (!string.IsNullOrEmpty(Convert.ToString(dr.Cells["colParamName"].Value)))
                        {
                            if (string.IsNullOrEmpty(Convert.ToString(dr.Cells["colLineNum"].Value)))
                            {
                                itemdetail = itemdetail + "{\"U_ParamCode\":\"" + Convert.ToString(dr.Cells["colParamName"].Value) + "\",\"U_ParamName\":\"" + Convert.ToString(dr.Cells["colParamName"].FormattedValue) + "\"," +
                                "\"U_MinValue\":\"" + Convert.ToString(dr.Cells["colMinValue"].Value) + "\",\"U_MaxValue\":\"" + Convert.ToString(dr.Cells["colMaxValue"].Value) + "\",\"U_StdValue\":\"" + Convert.ToString(dr.Cells["colStdValue"].Value) + "\",\"U_Result\":\"" + Convert.ToString(dr.Cells["colResult"].Value) + "\",\"U_Remarks\":\"" + Convert.ToString(dr.Cells["colRemarks"].Value) + "\"},";
                            }
                            else
                            {
                                itemdetail = itemdetail + "{\"LineId\":\"" + Convert.ToString(dr.Cells["colLineNum"].Value) + "\",\"U_ParamCode\":\"" + Convert.ToString(dr.Cells["colParamName"].Value) + "\",\"U_ParamName\":\"" + Convert.ToString(dr.Cells["colParamName"].FormattedValue) + "\"," +
                                "\"U_MinValue\":\"" + Convert.ToString(dr.Cells["colMinValue"].Value) + "\",\"U_MaxValue\":\"" + Convert.ToString(dr.Cells["colMaxValue"].Value) + "\",\"U_StdValue\":\"" + Convert.ToString(dr.Cells["colStdValue"].Value) + "\",\"U_Result\":\"" + Convert.ToString(dr.Cells["colResult"].Value) + "\",\"U_Remarks\":\"" + Convert.ToString(dr.Cells["colRemarks"].Value) + "\"},";
                            }
                        }
                    }
                    body = "{\"U_GRPONo\":\"" + this.txtDocNo.Text + "\",\"U_DocDate\":\"" + date + "\",\"U_POEntry\":\"" + this.txtPOEntry.Text + "\"," +
                             "\"U_PONo\":\"" + this.txtPONo.Text + "\",\"U_ItemCode\":\"" + this.txtItemCode.Text + "\",\"U_ItemName\":\"" + this.txtItemName.Text + "\"," +
                             "\"U_SampleQty\":\"" + this.SampleQty + "\",\"U_1stWeight\":\"" + this.FirstWeight + "\",\"U_Exp2ndWeight\":\"" + ExpectedSecondWt + "\"," +
                             "\"U_Deduction\":\"" + Deduction + "\",\"U_NetWeight\":\"" + NetWeight + "\",\"Remark\":\"" + this.txtRemarks.Text + "\",\"U_Status\":\"" + this.Action + "\",\"WBAQCF1Collection\": [";
                    itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
                    body = body + itemdetail;
                }
                return body;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string PrepareRequestBodyForQC()
        {
            try
            {
                string body = "";
                string itemdetail = "";
                Decimal.TryParse(this.txtSampleQty.Text, out SampleQty);
                Decimal.TryParse(this.txtFirstWeight.Text, out FirstWeight);
                Decimal.TryParse(this.txtExp2ndWeight.Text, out ExpectedSecondWt);
                Decimal.TryParse(this.txtNetWeight.Text, out NetWeight);
                Decimal.TryParse(this.txtDeduction.Text, out Deduction);
                string date = this.dtpDocDate.Value.Date.Year.ToString() + this.dtpDocDate.Value.Date.Month.ToString().PadLeft(2, '0') + this.dtpDocDate.Value.Date.Day.ToString().PadLeft(2, '0');
                foreach (DataGridViewRow dr in this.dgvParameter.Rows)
                {
                    string arstatus = string.IsNullOrEmpty(Convert.ToString(dr.Cells["colResult"].Value)) ? "Pass" : Convert.ToString(dr.Cells["colResult"].Value);
                    if (!string.IsNullOrEmpty(Convert.ToString(dr.Cells["colParamName"].Value)))
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(dr.Cells["colLineNum"].Value)))
                        {
                            itemdetail = itemdetail + "{\"U_ParamCode\":\"" + Convert.ToString(dr.Cells["colParamName"].Value) + "\",\"U_ParamName\":\"" + Convert.ToString(dr.Cells["colParamName"].FormattedValue) + "\"," +
                            "\"U_MinValue\":\"" + Convert.ToString(dr.Cells["colMinValue"].Value) + "\",\"U_MaxValue\":\"" + Convert.ToString(dr.Cells["colMaxValue"].Value) + "\",\"U_StdValue\":\"" + Convert.ToString(dr.Cells["colStdValue"].Value) + "\",\"U_Result\":\"" + Convert.ToString(dr.Cells["colResult"].Value) + "\",\"U_Remarks\":\"" + Convert.ToString(dr.Cells["colRemarks"].Value) + "\"},";
                        }
                        else
                        {
                            itemdetail = itemdetail + "{\"LineId\":\"" + Convert.ToString(dr.Cells["colLineNum"].Value) + "\",\"U_ParamCode\":\"" + Convert.ToString(dr.Cells["colParamName"].Value) + "\",\"U_ParamName\":\"" + Convert.ToString(dr.Cells["colParamName"].FormattedValue) + "\"," +
                            "\"U_MinValue\":\"" + Convert.ToString(dr.Cells["colMinValue"].Value) + "\",\"U_MaxValue\":\"" + Convert.ToString(dr.Cells["colMaxValue"].Value) + "\",\"U_StdValue\":\"" + Convert.ToString(dr.Cells["colStdValue"].Value) + "\",\"U_Result\":\"" + Convert.ToString(dr.Cells["colResult"].Value) + "\",\"U_Remarks\":\"" + Convert.ToString(dr.Cells["colRemarks"].Value) + "\"},";
                        }
                    }
                }
                body = "{\"U_GRPONo\":\"" + this.txtDocNo.Text + "\",\"U_DocDate\":\"" + date + "\",\"U_POEntry\":\"" + this.txtPOEntry.Text + "\"," +
                         "\"U_PONo\":\"" + this.txtPONo.Text + "\",\"U_ItemCode\":\"" + this.txtItemCode.Text + "\",\"U_ItemName\":\"" + this.txtItemName.Text + "\"," +
                         "\"U_SampleQty\":\"" + this.SampleQty + "\",\"U_1stWeight\":\"" + this.FirstWeight + "\",\"U_Exp2ndWeight\":\"" + ExpectedSecondWt + "\"," +
                         "\"U_Deduction\":\"" + Deduction + "\",\"U_NetWeight\":\"" + NetWeight + "\",\"Remark\":\"" + this.txtRemarks.Text + "\",\"WBAQCF1Collection\": [";
                itemdetail = itemdetail.Substring(0, itemdetail.Length - 1) + "]}";
                body = body + itemdetail;            
                return body;
        }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void Post2SAP(string status)
        {
            try
            {
                string Type = UserAuthorization.PostMethod;
                if (Type == "ServiceLayer")
                {
                    string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                    SendRequest("Login", "POST", body,"");                    
                    if (!string.IsNullOrEmpty(status))
                    {
                        body = PrepareRequestBody(status);
                        SendRequest("PurchaseOrders(" + this.txtPOEntry.Text + ")", "PATCH", body,status);
                        if (status == "Reject" && Result == "Yes" && this.Action == "Reject")
                        {
                            body = "";
                            SendRequest("PurchaseOrders(" + this.txtPOEntry.Text + ")/Close", "POST", "","");
                        }
                    }
                    else
                    {
                        body = PrepareRequestBody(status);
                        if (string.IsNullOrEmpty(this.txtSAPNo.Text))
                        {
                            SendRequest("OWBAQCF", "POST", body,"");
                        }
                        else
                        {
                            SendRequest("OWBAQCF("+this.txtSAPNo.Tag+")", "PATCH", body,"");
                        }
                    }
                    SendRequest("Logout", "POST", "","");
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
                        SAPbobsCOM.Documents po = companyObject.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseOrders);
                        po.GetByKey(Convert.ToInt32(this.txtPOEntry.Text));
                        po.Close();
                        string e = companyObject.GetLastErrorDescription();
                        if(string.IsNullOrEmpty(e))
                        {
                            objGRPOController.UpdateQualityStatus(this.txtDocNo.Text, "Reject");
                            this.lblStatus.Text = "Approve";
                            this.lblStatus.ForeColor = Color.Red;
                            this.txtDocNo.Tag = "Reject";
                            this.mode = "Save";
                            LockFields();
                        }
                        else
                        {
                            MessageBox.Show(e);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PostQC2SAP()
        {
            try
            {
                string Type = UserAuthorization.PostMethod;
                if (Type == "ServiceLayer")
                {
                    string body = "{\"CompanyDB\":\"" + UserAuthorization.CompanyDB + "\",\"UserName\":\"" + UserAuthorization.SAPUserName + "\",\"Password\":\"" + UserAuthorization.SAPPassword + "\"}";
                    SendRequest("Login", "POST", body, "");
                    body = PrepareRequestBodyForQC();
                    SendRequest("OWBAQCF(" + this.txtSAPNo.Tag + ")", "PATCH", body, "");
                    SendRequest("Logout", "POST", "", "");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "New";
                LockFields();
                ClearFields();
                this.btnGRPOList.Focus();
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
                    objGRPOController.InsertQualityData(PopulateObject());
                    decimal.TryParse(this.txtDeduction.Text, out Deduction);
                    if(Deduction == 0)
                    {
                        DataTable QCResults = objGRPOController.GetQualityResults(this.txtDocNo.Text);
                        DataTable AllParameters = objGRPOController.GetAllParameters();
                        Decimal.TryParse(this.txtFirstWeight.Text, out GrossWeight);
                        Decimal.TryParse(this.txtExp2ndWeight.Text, out TareWeight);
                        if (QCResults != null && AllParameters != null && QCResults.Rows.Count > 0 && AllParameters.Rows.Count > 0)
                        {
                            decimal[] result = objGRPOController.getParameterResults(this.txtDocNo.Text, this.txtItemCode.Text, GrossWeight, TareWeight, QCResults, AllParameters);
                            txtDeduction.Text = result[0].ToString("#,##0.##");
                            decimal.TryParse(this.txtDeduction.Text, out this.Deduction);
                            objGRPOController.UpdateQualityDeduction(this.txtDocNo.Text,Deduction);
                        }
                        else
                            txtDeduction.Text = "";

                    }
                    dt = objGRPOController.GetGRPODATAByDocNo(this.txtDocNo.Text);
                    if(!string.IsNullOrEmpty(Convert.ToString(this.txtSAPNo.Tag)))
                    {
                        PostQC2SAP();
                    }                
                    this.mode = "Save";
                    LockFields();
                    PopulateFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "Edit";
                LockFields();
                this.dtpDocDate.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAccepted_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Sure you want to Approve", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (ValidateData())
                    {
                        this.Action = "Approve";
                        if (string.IsNullOrEmpty(this.lblStatus.Text) && string.IsNullOrEmpty(this.txtSAPNo.Text))
                            Post2SAP("");
                        if (!string.IsNullOrEmpty(this.lblStatus.Text) && !string.IsNullOrEmpty(this.txtSAPNo.Text))
                            Post2SAP("Approve");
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

        private void btnRejectd_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Sure you want to Reject", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (ValidateData())
                    {
                        DialogResult YesNoDec = MessageBox.Show("Sure you want to Close PO?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (YesNoDec == DialogResult.Yes)
                            Result = "Yes";
                        else
                            Result = "No";
                        this.Action = "Reject";
                        if (string.IsNullOrEmpty(this.lblStatus.Text) && string.IsNullOrEmpty(this.txtSAPNo.Text))
                            Post2SAP("");
                        if (!string.IsNullOrEmpty(this.lblStatus.Text) && !string.IsNullOrEmpty(this.txtSAPNo.Text))
                            Post2SAP("Reject");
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "New";
                ClearFields();
                LockFields();
                this.btnGRPOList.Focus();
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
                ReportDocument report = new ReportDocument();
                report.Load(path + "QCLayout.rpt");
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
        private void txtExp2ndWeight_Leave(object sender, EventArgs e)
        {
            try
            {
                decimal.TryParse(this.txtFirstWeight.Text, out this.FirstWeight);
                decimal.TryParse(this.txtExp2ndWeight.Text, out this.Exp2ndWeight);
                this.txtNetWeight.Text = (this.FirstWeight-this.Exp2ndWeight).ToString("#,##0.00"); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
